using Microsoft.EntityFrameworkCore;
using Registro.DAL;
using Registro.Services;
using Registro.Components;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddHttpClient<IJugadoresApiService, JugadoresApiService>(client =>
        {
            client.BaseAddress = new Uri("https://gestionhuacalesapi.azurewebsites.net/");
        });

        builder.Services.AddHttpClient<IPartidaApiService, PartidaApiService>(client =>
        {
            client.BaseAddress = new Uri("https://gestionhuacalesapi.azurewebsites.net/");
        });

        var ConStr = builder.Configuration.GetConnectionString("SqlConStr");
        builder.Services.AddDbContextFactory<Contexto>(options => options.UseSqlServer(ConStr));

        builder.Services.AddScoped<JugadoresServices>();

        builder.Services.AddScoped<MovimientosApiService>();

        builder.Services.AddScoped<PartidasServices>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}