using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicketManagement.BLL;
using TicketManagement.DAL;
using TicketManagement.Models;

namespace TicketManagement.UI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews().AddRazorRuntimeCompilation();

            // Register configuration
            services.AddSingleton(Configuration);

            // Register DAL and BLL with dependency injection
            services.AddScoped<TicketManagement.DAL.TicketDAL>();
            services.AddScoped<TicketManagement.BLL.TicketBLL>();
            services.AddScoped<TicketDAL>();

            services.AddScoped<IValidator<CustomerTicket>, CustomerTicketValidator>();
            services.AddScoped<IValidator<CustomerTicket>, UpdateCustomerTicketValidator>();

            services.AddScoped<TicketBLL>();

            services.AddSession();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Ticket/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Ticket}/{action=Home}/{id?}");
            });
        }
    }
}