using System;
using System.Linq;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Helpers;
using KlinikMathilde.Infrastructure.Data;
using KlinikMathilde.Infrastructure.Data.Repositories;
using KlinikMathilde.Infrastructure.Email;
using KlinikMathilde.UI.RestAPI.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace KlinikMathilde.UI.RestAPI
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public IHostingEnvironment Environment { get; }
        public Startup(IConfiguration configuration, IHostingEnvironment env)
        {
            Configuration = configuration;
            Environment = env;
        }


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Create 3 byte arrays with random different values. The byte arrays are used
            // to generate keys for signing JWT tokens.

            var secretBytesForLogin = new byte[40];
            var secretBytesForActivation = new byte[40];
            var secretBytesForReset = new byte[40];
            var rand = new Random();
            rand.NextBytes(secretBytesForLogin);

            // Make sure that all bytes are different
            var createdUniqueRandomByte = false;
            while (!createdUniqueRandomByte)
            {
                rand.NextBytes(secretBytesForActivation);
                if (!secretBytesForLogin.SequenceEqual(secretBytesForActivation))
                {
                    createdUniqueRandomByte = true;
                }
            }
            createdUniqueRandomByte = false;
            while (!createdUniqueRandomByte)
            {
                rand.NextBytes(secretBytesForReset);
                if (!secretBytesForLogin.SequenceEqual(secretBytesForReset) && !secretBytesForActivation.SequenceEqual(secretBytesForReset))
                {
                    createdUniqueRandomByte = true;
                }
            }

            // Add JWT based authentication
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                    //ValidAudience = "TodoApiClient",
                    ValidateIssuer = false,
                    //ValidIssuer = "TodoApi",
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(secretBytesForLogin),
                    ValidateLifetime = true, //validate the expiration and not before values in the token
                    ClockSkew = TimeSpan.FromMinutes(5) //5 minute tolerance for the expiration date
                };
            });

            // Add CORS
            services.AddCors();

            //Stops self referencing loops
            services.AddMvc().AddJsonOptions(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

            if (Environment.IsDevelopment())
            {
                services.AddDbContext<ClinicContext>(opt => opt.UseSqlite("Data Source=klinik.db"));
            }
            else
            {
                services.AddDbContext<ClinicContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("defaultConnection")));
            }
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
            services.AddScoped<ITreatmentApplicationService, TreatmentApplicationService>();
            services.AddScoped<ITreatmentRepository, TreatmentRepository>();
            services.AddScoped<IWebpageSectionApplicationService, WebpageSectionApplicationService>();
            services.AddScoped<IWebpageSectionRepository, WebpageSectionRepository>();
            services.AddScoped<ICategoryApplicationService, CategoryApplicationService>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();

            services.AddScoped<IUserApplicationService, UserApplicationService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPasswordValidator, PasswordValidator>();

            services.AddScoped<IBookingApplicationService, BookingApplicationService>();
            services.AddScoped<IBookingRepository, BookingRepository>();

            services.AddScoped<IVisitorApplicationService, VisitorApplicationService>();

            services.AddScoped<IWorkdayRepository, WorkdayRepository>();
            services.AddScoped<IWorkdayApplicationService, WorkdayApplicationService>();

            services.AddScoped<ITimeHelper, TimeHelper>();

            services.AddSingleton<IAuthenticationHelper>(
                new AuthenticationHelper(secretBytesForLogin));

            services.AddSingleton<IUserHelper>(
                new UserHelper(secretBytesForActivation, secretBytesForReset));

            services.AddTransient<IDbInitializer, DbInitializer.DbInitializer>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetService<ClinicContext>();
                var dbInitializer = scope.ServiceProvider.GetService<IDbInitializer>();
                if (env.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                    context.Database.EnsureDeleted();
                    dbInitializer.SeedDb(context);
                }
                else
                {
                    app.UseHsts();
                    dbInitializer.SeedDb(context);
                }
            }
            // Enable CORS
            if (env.IsDevelopment())
            {
                app.UseCors(builder => builder.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod());
            }
            else if (env.IsProduction())
            {
                app.UseCors(builder => builder.WithOrigins("https://klinikmathilde-1fcc6.firebaseapp.com")
                .AllowAnyHeader()
                .AllowAnyMethod());
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseMvc();
        }
    }
}
