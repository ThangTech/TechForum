using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using TechForum.Api.Dtos;
using TechForum.Api.Filters;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Filters;

public sealed class RequireNotMutedAttributeTests
{
    [Fact]
    public async Task MutedMember_IsRefusedWithTheReason()
    {
        var context = CreateContext(new MuteDto("Spam", null));

        await new RequireNotMutedAttribute().OnAuthorizationAsync(context);

        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        Assert.Contains("Spam", Assert.IsType<ProblemDetails>(result.Value).Detail);
    }

    [Fact]
    public async Task OtherMember_IsAllowed()
    {
        var context = CreateContext(mute: null);

        await new RequireNotMutedAttribute().OnAuthorizationAsync(context);

        Assert.Null(context.Result);
    }

    private static AuthorizationFilterContext CreateContext(MuteDto? mute)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPunishmentService>(new FakePunishmentService(mute));
        var httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "member")], "test"))
        };
        return new AuthorizationFilterContext(
            new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
            new List<IFilterMetadata>());
    }

    private sealed class FakePunishmentService(MuteDto? mute) : IPunishmentService
    {
        public Task<MuteDto?> GetActiveMuteAsync(string userId, CancellationToken cancellationToken) => Task.FromResult(mute);

        public Task<IReadOnlyList<PunishmentDto>> GetHistoryAsync(string userId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PunishmentDto>>([]);
    }
}
