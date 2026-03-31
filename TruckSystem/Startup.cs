using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TruckSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Authentication.Cookies;
using TruckSystem.ApplicationClass;
using TruckSystem.ViewModels;
using TruckSystem.Conbis;
using TruckSystem.Hubs;
using TruckSystem.Interfaces;
using TruckSystem.Services;
using TruckSystem.Services.BackgroundServices;

//using Microsoft.Extensions.Hosting;
//using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

//using IHostingEnvironment = Microsoft.Extensions.Hosting.IHostingEnvironment;

namespace TruckSystem
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder().SetBasePath(env.ContentRootPath).
                AddJsonFile("").
                AddJsonFile("").
                AddEnvironmentVariables();
            Configuration = builder.Build();

        }
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
         
                services.Configure<TruckSystemAutoConfirmSettings>(Configuration.GetSection("TruckSystemAutoConfirmSettings"));
            services.AddDbContext<TruckDbContext>(o => o.UseSqlServer(Configuration.GetConnectionString("TruckDefault"),sqlServerOptions => sqlServerOptions.CommandTimeout(180)));
            services.AddDbContext<ConbisproContext>(o => o.UseMySql(Configuration.GetConnectionString("ConbisDB")));
            services.AddScoped<ITruckExitProcessor, TruckExitProcessor>();
            services.AddScoped<NetworkFileProcessor>();
            services.AddScoped<ITmsSettingsService, TmsSettingsService>();
            services.AddScoped<UploadService>();
            services.AddScoped<IConbisService, ConbisService>();
            services.AddScoped<ISlotGenerationService, SlotGenerationService>();
            services.AddScoped<AppointmentService>();
            services.AddScoped<INetworkFolderContainerUploadService,NetworkFolderContainerUploadService>();
            
            //Hosted Service Here
            services.AddHostedService<ContainerUploadBackgroundService>();
            services.AddHostedService<FileUploaderBackgroundService>();
            services.AddHostedService<ExitEmptyTruckService>();
            services.AddHostedService<AssignmentExpiryService>();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
            
            
            services.AddIdentity<ApplicationUser, ApplicationRoles>(o =>
            {
                // Password settings.
                o.Password.RequireDigit = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequireDigit = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireLowercase = false;
                o.Lockout.MaxFailedAccessAttempts = 4;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);


            }).AddDefaultTokenProviders().AddEntityFrameworkStores<TruckDbContext>();
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.ConfigureApplicationCookie(a =>
            {
                a.AccessDeniedPath = "";
                a.CookieName = "WhatEverName";
                a.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                a.LoginPath = "";
                a.LogoutPath = "";
                a.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
                a.SlidingExpiration = true;
            });
            // Add SignalR service
            services.AddSignalR(options => {
                options.EnableDetailedErrors = true;
            });

            services.AddTransient<seed>();
            services.AddScoped<DataHelper>();
            services.AddScoped<GenerateClass>();
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddMvc()
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_1)
                .AddSessionStateTempDataProvider(); // Add this line

            services.AddSession();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("AddTruckPolicy", policy => policy.RequireClaim("Add Truck"));
                options.AddPolicy("EditTruckPolicy", policy => policy.RequireClaim("Edit Truck"));
                options.AddPolicy("DeleteTruckPolicy", policy => policy.RequireClaim("Delete Truck"));
                options.AddPolicy("AddContainerPolicy", policy => policy.RequireClaim("Add Container"));
                options.AddPolicy("EditContainerPolicy", policy => policy.RequireClaim("Edit Container"));
                options.AddPolicy("DeleteContainerPolicy", policy => policy.RequireClaim("Delete Container"));
                options.AddPolicy("AddWaiverPolicy", policy => policy.RequireClaim("Add Waiver"));
                options.AddPolicy("AmendWaiverPolicy", policy => policy.RequireClaim("Amend Waiver"));
                options.AddPolicy("AssignConatinerPolicy", policy => policy.RequireClaim("Assign Container"));
                options.AddPolicy("ExitTruckPolicy", policy => policy.RequireClaim("Exit Truck"));
                options.AddPolicy("TruckInterchangePolicy", policy => policy.RequireClaim("Add Interchange"));
                options.AddPolicy("AddTruckRegistrationPolicy", policy => policy.RequireClaim("Add Truck Registration"));
                options.AddPolicy("DeleteTruckRegistrationPolicy", policy => policy.RequireClaim("Delete Truck Registration"));
                options.AddPolicy("DeleteTruckInterchangePolicy", policy => policy.RequireClaim("Delete Interchange"));

                options.AddPolicy("EditTruckInterchangePolicy", policy => policy.RequireClaim("Edit Interchange"));
                
                /*  Permission for TMS Activities */
                options.AddPolicy("AddTMSTruckDriverPolicy", policy => policy.RequireClaim("Add TMSTruck_Driver"));
                options.AddPolicy("EditTMSTruckDriverPolicy", policy => policy.RequireClaim("Edit TMSTruck_Driver"));
                options.AddPolicy("DeleteTMSTruckDriverPolicy", policy => policy.RequireClaim("Delete TMSTruck_Driver"));
                
                options.AddPolicy("AddTMSAssignTruckPolicy", policy => policy.RequireClaim("Add TMSAssign Truck Terminal"));
                options.AddPolicy("EditTMSAssignTruckPolicy", policy => policy.RequireClaim("Edit TMSAssign Truck Terminal"));
                options.AddPolicy("DeleteTMSAssignTruckPolicy", policy => policy.RequireClaim("Delete TMSAssign Truck Terminal"));
                
                options.AddPolicy("AddTMSTruckGateinPolicy", policy => policy.RequireClaim("Add TMSTruck_Gatein"));
                options.AddPolicy("EditTMSTruckGateinPolicy", policy => policy.RequireClaim("Edit TMSTruck_Gatein"));
                options.AddPolicy("DeleteTMSTruckGateinPolicy", policy => policy.RequireClaim("Delete TMSTruck_Gatein"));
                
                options.AddPolicy("AddTMSTruckGateOutPolicy", policy => policy.RequireClaim("Add TMSTruck_GateOut"));
                options.AddPolicy("EditTMSTruckGateOutPolicy", policy => policy.RequireClaim("Edit TMSTruck_GateOut"));
                options.AddPolicy("DeleteTMSTruckGateOutPolicy", policy => policy.RequireClaim("Delete TMSTruck_GateOut"));
                
                options.AddPolicy("AddTMSLoadContainerPolicy", policy => policy.RequireClaim("Add TMSLoadContainer"));
                options.AddPolicy("EditTMSLoadContainerPolicy", policy => policy.RequireClaim("Edit TMSLoad Container"));
                options.AddPolicy("DeleteTMSLoadContainerPolicy", policy => policy.RequireClaim("Delete TMSLoad Container"));
                options.AddPolicy("ReceiveTMSTruckPolicy", policy => policy.RequireClaim("Receive Truck"));
                
                

            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env,seed seed)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            seed.insertDB();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseStatusCodePagesWithReExecute("/Error/{0}");
            app.UseCookiePolicy();
            app.UseSession();
                
            app.UseAuthentication();
            
            // Add SignalR route BEFORE UseMvc
            app.UseSignalR(routes =>
            {
                routes.MapHub<TransitHub>("/transitHub");
            });
            app.UseSession(); 
            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Settings}/{action=Unit}/{id?}");
            });
        }
    }
}