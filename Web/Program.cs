using Application.Interfaces;
using Application.UseCases;
using Domain.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<GeneticTranslator>();
builder.Services.AddSingleton<SpliceosomeService>();
builder.Services.AddSingleton<SequenceAlignmentService>();
builder.Services.AddScoped<ITranslateDnaUseCase, TranslateDnaUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Solo forzamos HTTPS si NO estamos corriendo en Docker
if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") != "true")
{
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dogma}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
