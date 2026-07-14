using Application.Interfaces;
using Application.UseCases;
using Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<GeneticTranslator>();

builder.Services.AddScoped<ITranslateDnaUseCase, TranslateDnaUseCase>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dogma}/{action=Index}/{id?}");

app.Run();
