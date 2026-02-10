using BlazorTestApp.Components;
using FastEndpoints;
using FastEndpoints.Swagger;

namespace BlazorTestApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //Add Blazor Service and add interactive server components
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            //Add Web API controllers
            builder.Services.AddControllers();
            builder.Services.AddFastEndpoints().SwaggerDocument(x =>
            {
                x.DocumentSettings = dS =>
                {
                    dS.Title = "API Documentation";
                    dS.Version = "v1";
                };
            });
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());
            builder.Services.AddEndpointsApiExplorer();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                

            }
            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();
            app.UseAntiforgery();
            app.MapStaticAssets();
            //Map Blazor components to the app and enable interactive server render mode
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();
            //Map API controllers / enable routing for API controllers
            app.MapControllers();
            //Enable FastEndpoints
            app.UseFastEndpoints().UseSwaggerGen();
            app.Run();
        }
    }
}
