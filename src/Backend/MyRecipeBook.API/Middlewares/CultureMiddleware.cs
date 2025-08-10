using System.Globalization;

namespace MyRecipeBook.API.Middlewares;

public class CultureMiddleware
{
    private readonly RequestDelegate _next;

    public CultureMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var requestedCulture = context.Request.Headers.AcceptLanguage.FirstOrDefault();
        var supportedLanguages = CultureInfo.GetCultures(CultureTypes.AllCultures);

        var currentCultureUser = new CultureInfo("en");

        if (string.IsNullOrWhiteSpace(requestedCulture) == false && supportedLanguages.Any(lang => lang.Name.Equals(requestedCulture)))
            currentCultureUser = new CultureInfo(requestedCulture);

        CultureInfo.CurrentCulture = currentCultureUser;
        CultureInfo.CurrentUICulture = currentCultureUser;

        await _next(context);
    }
}
