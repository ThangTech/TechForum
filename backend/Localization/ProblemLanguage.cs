using Microsoft.AspNetCore.Mvc;

namespace TechForum.Api.Localization;

// Dịch tiêu đề, mô tả và lỗi từng trường của một ProblemDetails theo ngôn ngữ của request.
public static class ProblemLanguage
{
    public static ProblemDetails Localize(ProblemDetails problem, HttpContext? context)
    {
        if (!RequestLanguage.IsEnglish(context))
        {
            return problem;
        }

        problem.Title = problem.Title is null ? null : EnglishText.Translate(problem.Title);
        problem.Detail = problem.Detail is null ? null : EnglishText.Translate(problem.Detail);
        if (problem is ValidationProblemDetails validation)
        {
            foreach (var key in validation.Errors.Keys.ToList())
            {
                validation.Errors[key] = validation.Errors[key].Select(EnglishText.Translate).ToArray();
            }
        }
        return problem;
    }
}
