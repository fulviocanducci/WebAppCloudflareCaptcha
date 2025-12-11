using WebAppCloudflareCaptcha.Models;
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(sp =>
{
    IConfiguration config = sp.GetRequiredService<IConfiguration>();
    return new TurnstileModel
    {
        SiteKey = config["Turnstile:SiteKey"]!,
        SecretKey = config["Turnstile:SecretKey"]!,
        SiteAddress = config["Turnstile:SiteAddress"]!
    };
});
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<TurnstileValidator>();

WebApplication app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();
