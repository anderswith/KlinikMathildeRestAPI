using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KlinikMathilde.Core.ApplicationServices;
using KlinikMathilde.Core.ApplicationServices.Impl;
using KlinikMathilde.Core.DomainServices;
using KlinikMathilde.Core.Helpers;
using KlinikMathilde.Infrastructure.Data;
using KlinikMathilde.Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace KlinikMathilde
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

            Byte[] secretBytesForLogin = new byte[40];
            Byte[] secretBytesForActivation = new byte[40];
            Byte[] secretBytesForReset = new byte[40];
            Random rand = new Random();
            rand.NextBytes(secretBytesForLogin);
            bool createdUniqueRandomByte = false;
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
                services.AddDbContext<Infrastructure.Data.ClinicContext>(opt => opt.UseSqlite("Data Source=klinik.db"));
            }
            else
            {
                services.AddDbContext<Infrastructure.Data.ClinicContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("defaultConnection")));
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
            services.AddScoped<IEmailApplicationService, EmailApplicationService>();
            services.AddScoped<IPasswordValidator, PasswordValidator>();

            services.AddScoped<IBookingApplicationService, BookingApplicationService>();
            services.AddScoped<IBookingRepository, BookingRepository>();

            services.AddScoped<IVisitorApplicationService, VisitorApplicationService>();

            services.AddScoped<IWorkdayRepository, WorkdayRepository>();
            services.AddScoped<IWorkdayApplicationService, WorkdayApplicationService>();

            // Register the AuthenticationHelper in the helpers folder for dependency
            // injection. It must be registered as a singleton service. The AuthenticationHelper
            // is instantiated with a parameter. The parameter is the previously created
            // "secretBytes" array, which is used to generate a key for signing JWT tokens,
            services.AddSingleton<IAuthenticationHelper>(new AuthenticationHelper(secretBytesForLogin, secretBytesForActivation, secretBytesForReset));

            services.AddTransient<IDbInitializer, DbInitializer>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetService<Infrastructure.Data.ClinicContext>();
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
            app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseMvc();
        }
    }
}
