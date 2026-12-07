using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using TechForum.Api.Localization;
using Xunit;

namespace TechForum.Api.Tests.Localization;

// Bảng dịch phải đi cùng code: câu tiếng Việt nào thành viên thấy cũng có bản tiếng Anh, và bảng không giữ câu
// đã bị sửa hay xóa khỏi code. Test đọc mã nguồn backend bằng Roslyn để lấy mọi chuỗi (kể cả chuỗi ghép bằng "+").
public sealed partial class EnglishCatalogTests
{
    // Không cần tiếng Anh: khu quản trị chỉ dùng tiếng Việt, seed/migration là dữ liệu, máy quét media chỉ ghi
    // lý do cho quản trị viên, còn tên "Người dùng đã xóa" và "[Ảnh]" được lưu vào cơ sở dữ liệu như dữ liệu.
    private static readonly string[] VietnameseOnlyPaths =
    [
        "Controllers/Admin/", "Services/Admin/", "DTOs/Admin/", "Data/Migrations/", "Data/Seed/",
        "Data/DevelopmentDataSeeder.cs", "Services/Banners/", "Services/Catalog/", "Services/Seo/",
        "Services/Moderation/BannedWord", "Services/Moderation/Gemini", "Services/Moderation/MediaVerdict.cs",
        "Services/Media/AutoMediaReviewer.cs", "Services/Media/CloudModeration.cs", "Services/Media/CloudinaryMediaClient.cs",
        "Data/Repositories/Auth/AccountClosureRepository.cs", "Services/Common/HtmlExcerpt.cs",
    ];

    private static readonly Lazy<IReadOnlyList<SourceText>> Texts = new(ReadSourceTexts);

    [Fact]
    public void EveryVietnameseTextAMemberSeesHasAnEnglishVersion()
    {
        var missing = Texts.Value
            .Where(text => IsVietnamese(text.Value) && !VietnameseOnlyPaths.Any(path => text.Path.StartsWith(path, StringComparison.Ordinal)))
            .Where(text => !EnglishText.HasKey(text.Value))
            .Select(text => $"{text.Path}: {text.Value}")
            .Distinct()
            .ToList();

        Assert.True(missing.Count == 0, "Thêm bản dịch vào EnglishCatalog:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void EveryCatalogEntryStillExistsInTheCode()
    {
        var inCode = Texts.Value.Select(text => text.Value).ToHashSet(StringComparer.Ordinal);

        var stale = EnglishCatalog.Entries().Select(entry => entry.Vietnamese).Where(key => !inCode.Contains(key)).ToList();

        Assert.True(stale.Count == 0, "Câu không còn trong code, hãy sửa hoặc xóa khỏi EnglishCatalog:\n" + string.Join("\n", stale));
    }

    [Fact]
    public void EveryEntryIsWrittenOnceAndUsesTheKeysPlaceholders()
    {
        var entries = EnglishCatalog.Entries().ToList();

        var duplicates = entries.GroupBy(entry => entry.Vietnamese).Where(group => group.Count() > 1).Select(group => group.Key);
        Assert.Empty(duplicates);
        foreach (var (vietnamese, english) in entries)
        {
            var keyIndexes = KeyPlaceholder().Matches(vietnamese).Select(match => match.Groups[1].Value).ToHashSet();
            var englishIndexes = EnglishPlaceholder().Matches(english).Select(match => match.Groups[1].Value).ToHashSet();
            Assert.True(keyIndexes.SetEquals(englishIndexes), $"Chỗ trống {{n}} của hai bản không khớp: {vietnamese}");
        }
    }

    private static bool IsVietnamese(string text)
    {
        return text.Any(character => character is >= 'À' and <= 'ỹ');
    }

    private static IReadOnlyList<SourceText> ReadSourceTexts()
    {
        var root = BackendRoot();
        var texts = new List<SourceText>();
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            var path = Path.GetRelativePath(root, file).Replace('\\', '/');
            if (path.StartsWith("bin/", StringComparison.Ordinal) || path.StartsWith("obj/", StringComparison.Ordinal))
            {
                continue;
            }

            var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(file));
            foreach (var node in tree.GetRoot().DescendantNodes().OfType<ExpressionSyntax>())
            {
                if (!IsStringText(node) || IsPartOfLargerText(node) || IsLogOrException(node))
                {
                    continue;
                }
                var builder = new StringBuilder();
                var holes = 0;
                Append(node, builder, ref holes);
                texts.Add(new SourceText(path, builder.ToString()));
            }
        }
        return texts;
    }

    // Chuỗi, chuỗi nội suy, hoặc phép "+" mà hai vế đều là chuỗi.
    private static bool IsStringText(ExpressionSyntax node)
    {
        return node switch
        {
            LiteralExpressionSyntax literal => literal.IsKind(SyntaxKind.StringLiteralExpression),
            InterpolatedStringExpressionSyntax => true,
            BinaryExpressionSyntax binary => binary.IsKind(SyntaxKind.AddExpression) && IsStringText(binary.Left) && IsStringText(binary.Right),
            ParenthesizedExpressionSyntax parenthesized => IsStringText(parenthesized.Expression),
            _ => false
        };
    }

    private static bool IsPartOfLargerText(ExpressionSyntax node)
    {
        return node.Parent is ExpressionSyntax parent and (BinaryExpressionSyntax or ParenthesizedExpressionSyntax) &&
            IsStringText(parent);
    }

    // Log và exception dành cho người vận hành, không tới tay thành viên.
    private static bool IsLogOrException(SyntaxNode node)
    {
        foreach (var ancestor in node.Ancestors())
        {
            switch (ancestor)
            {
                case InvocationExpressionSyntax invocation when MethodName(invocation).StartsWith("Log", StringComparison.Ordinal):
                case ObjectCreationExpressionSyntax creation when creation.Type.ToString().EndsWith("Exception", StringComparison.Ordinal):
                case PrimaryConstructorBaseTypeSyntax baseType when baseType.Type.ToString().EndsWith("Exception", StringComparison.Ordinal):
                case ThrowStatementSyntax:
                case ThrowExpressionSyntax:
                    return true;
                case MemberDeclarationSyntax:
                    return false;
            }
        }
        return false;
    }

    private static string MethodName(InvocationExpressionSyntax invocation)
    {
        return invocation.Expression switch
        {
            MemberAccessExpressionSyntax member => member.Name.Identifier.ValueText,
            IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
            _ => string.Empty
        };
    }

    // Phần giữ chỗ của chuỗi nội suy thành {0}, {1}... theo thứ tự, như khóa trong EnglishCatalog.
    private static void Append(ExpressionSyntax node, StringBuilder builder, ref int holes)
    {
        switch (node)
        {
            case LiteralExpressionSyntax literal:
                builder.Append(literal.Token.ValueText);
                break;
            case InterpolatedStringExpressionSyntax interpolated:
                foreach (var content in interpolated.Contents)
                {
                    if (content is InterpolatedStringTextSyntax text)
                    {
                        builder.Append(text.TextToken.ValueText);
                    }
                    else
                    {
                        builder.Append('{').Append(holes++).Append('}');
                    }
                }
                break;
            case BinaryExpressionSyntax binary:
                Append(binary.Left, builder, ref holes);
                Append(binary.Right, builder, ref holes);
                break;
            case ParenthesizedExpressionSyntax parenthesized:
                Append(parenthesized.Expression, builder, ref holes);
                break;
        }
    }

    private static string BackendRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var backend = Path.Combine(directory.FullName, "backend");
            if (File.Exists(Path.Combine(backend, "TechForum.Api.csproj")))
            {
                return backend;
            }
        }
        throw new DirectoryNotFoundException("Không tìm thấy thư mục backend.");
    }

    [GeneratedRegex(@"\{(\d+)\}")]
    private static partial Regex KeyPlaceholder();

    [GeneratedRegex(@"\{(\d+)(?::tl?|\|[^|}]*\|[^}]*)?\}")]
    private static partial Regex EnglishPlaceholder();

    private sealed record SourceText(string Path, string Value);
}
