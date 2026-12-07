using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TechForum.Api.Configuration;
using TechForum.Api.Localization;

namespace TechForum.Api.Filters;

// Mọi lỗi trả về từ controller đi qua đây một lần:
// - lỗi validation nhận tiêu đề và mô tả tiếng Việt, để trang không bao giờ hiện "One or more validation errors occurred.";
// - request muốn tiếng Anh (Accept-Language: en) thì tiêu đề, mô tả và lỗi từng trường được dịch sang tiếng Anh.
public sealed class ProblemMessageFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { Value: ProblemDetails problem })
        {
            return;
        }
        if (problem is ValidationProblemDetails validation)
        {
            ApiErrorMessages.Apply(validation);
        }
        ProblemLanguage.Localize(problem, context.HttpContext);
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
