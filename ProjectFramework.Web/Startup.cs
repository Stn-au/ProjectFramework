using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProjectFramework.DS.Lib;
using ProjectFramework.BLL.Utils;
using ProjectFramework.Web.Services;
using System.IO;

namespace ProjectFramework.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();
            Console.WriteLine("DEBUG: Controllers with views added");
            
            // Add explicit API controller support
            services.AddControllers();
            Console.WriteLine("DEBUG: API controllers added");
            
            // Add SignalR
            services.AddSignalR();
            Console.WriteLine("DEBUG: SignalR services added");
            
            // Add CORS support for cross-origin requests
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });
            Console.WriteLine("DEBUG: CORS policy configured");
            
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Register database services
            services.AddSingleton<DatabaseInitializationService>();
            services.AddSingleton<DatabaseConfigurationService>();
            services.AddSingleton<LoginErrorLogger>();
            
            // Debug controller discovery
            Console.WriteLine("DEBUG: Services configured, checking controller discovery...");
            
            // Add controller discovery debugging
            Console.WriteLine("DEBUG: Checking for API controllers...");
            var apiControllerTypes = typeof(Startup).Assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.Contains("API"))
                .ToList();
            
            Console.WriteLine($"DEBUG: Found {apiControllerTypes.Count} potential API controllers:");
            foreach (var controllerType in apiControllerTypes)
            {
                Console.WriteLine($"DEBUG: Potential API Controller: {controllerType.Name} in namespace {controllerType.Namespace}");
            }

            // Database connection will be configured in Configure method where env is available

            string EncryptionDecryptionKey = Configuration.GetValue(typeof(string),"PFEncryptDecryptKey").ToString();
            
            if(string.IsNullOrEmpty(EncryptionDecryptionKey))
            {
                EncryptionDecryptionKey = "KtsInfotechPalaKeralaIndia";
            }

            PFCrypt.Key = EncryptionDecryptionKey;
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Use this if you want App_Data off your project root folder
            string baseDir = env.ContentRootPath;
            Console.WriteLine($"Content Root Path: {baseDir}");

            AppDomain.CurrentDomain.SetData("DataDirectory", System.IO.Path.Combine(baseDir, "App_Data"));
            Console.WriteLine($"Data Directory: {AppDomain.CurrentDomain.GetData("DataDirectory")}");

            // Configure database connection directly using DatabaseUtils
            var connectionString = Configuration.GetConnectionString("PFConnStr");
            if (!string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine($"DEBUG: Original connection string: {connectionString}");
                Console.WriteLine($"DEBUG: Current working directory: {Directory.GetCurrentDirectory()}");
                Console.WriteLine($"DEBUG: Content root path: {env.ContentRootPath}");
                
                // Resolve relative paths in the connection string
                if (connectionString.Contains("Data Source="))
                {
                    var dataSourceMatch = System.Text.RegularExpressions.Regex.Match(connectionString, @"Data Source=([^;]+)");
                    if (dataSourceMatch.Success)
                    {
                        var dataSourcePath = dataSourceMatch.Groups[1].Value;
                        Console.WriteLine($"DEBUG: Extracted data source path: {dataSourcePath}");
                        
                        if (!Path.IsPathRooted(dataSourcePath))
                        {
                            // Convert relative path to absolute path relative to content root
                            var absolutePath = Path.Combine(env.ContentRootPath, dataSourcePath);
                            connectionString = connectionString.Replace(dataSourcePath, absolutePath);
                            Console.WriteLine($"DEBUG: Converted relative path '{dataSourcePath}' to absolute path '{absolutePath}' using content root");
                            Console.WriteLine($"DEBUG: Database file exists at resolved path: {File.Exists(absolutePath)}");
                            
                            // Also check if the directory exists
                            var directoryPath = Path.GetDirectoryName(absolutePath);
                            Console.WriteLine($"DEBUG: Database directory exists: {Directory.Exists(directoryPath)}");
                            Console.WriteLine($"DEBUG: Database directory path: {directoryPath}");
                        }
                        else
                        {
                            Console.WriteLine($"DEBUG: Path is already absolute: {dataSourcePath}");
                            Console.WriteLine($"DEBUG: Database file exists at absolute path: {File.Exists(dataSourcePath)}");
                        }
                    }
                }
                
                Console.WriteLine($"DEBUG: Final resolved connection string: {connectionString}");
                
                // Auto-detect database type based on connection string
                if (connectionString.Contains("Data Source=") || connectionString.Contains("Filename="))
                {
                    Console.WriteLine("DEBUG: Setting SQLite connection string");
                    DatabaseUtils.SetConnectionString(connectionString, ProjectFramework.BLL.Utils.DatabaseType.SQLite);
                    Console.WriteLine("DEBUG: SQLite connection string set successfully");
                }
                else if (connectionString.Contains("ODBC") || connectionString.Contains("odbc") || connectionString.Contains("dsn"))
                {
                    Console.WriteLine("DEBUG: Setting MySQL ODBC connection string");
                    DatabaseUtils.SetConnectionString(connectionString, ProjectFramework.BLL.Utils.DatabaseType.MySQL_ODBC);
                }
                
            }
            else
            {
                Console.WriteLine("ERROR: No connection string found in configuration");
            }

            // Initialize database
            try
            {
                Console.WriteLine("Attempting to get DatabaseInitializationService...");
                var databaseInitService = app.ApplicationServices.GetRequiredService<DatabaseInitializationService>();
                Console.WriteLine("DatabaseInitializationService retrieved successfully");
                
                Console.WriteLine("Calling InitializeDatabase...");
                databaseInitService.InitializeDatabase();
                Console.WriteLine("Database initialization completed successfully");
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the application startup
                Console.WriteLine($"ERROR: Database initialization failed: {ex.Message}");
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
            }

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            
            app.UseRouting();
            
            // Enable CORS
            app.UseCors("AllowAll");
            Console.WriteLine("DEBUG: CORS middleware enabled");

            app.UseAuthorization();

            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                // Add SignalR hub mapping
                endpoints.MapHub<ProjectFramework.Web.Hubs.ProjectFrameworkHub>("/projectframeworkhub");
                Console.WriteLine("DEBUG: SignalR hub mapped at /projectframeworkhub");
                
                // Add WebAPI attribute routing support FIRST (before MVC routing)
                endpoints.MapControllers();
                Console.WriteLine("DEBUG: WebAPI attribute routing enabled with MapControllers()");
                
                // Add health check endpoint for testing
                endpoints.MapGet("/health", context =>
                {
                    context.Response.StatusCode = 200;
                    return Task.CompletedTask;
                });
                Console.WriteLine("DEBUG: Health check endpoint added at /health");
                
                // Add explicit WebAPI route for testing
                endpoints.MapControllerRoute(
                    name: "api",
                    pattern: "api/{controller}/{action}/{id?}",
                    defaults: new { controller = "Settings", action = "GetSettingsInfo" });
                Console.WriteLine("DEBUG: Explicit API route pattern added");
                
                // Add MVC conventional routing LAST (after WebAPI routing)
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                Console.WriteLine("DEBUG: MVC conventional routing enabled");
                
                // Log all registered endpoints for debugging
                Console.WriteLine("DEBUG: Registered endpoints:");
                foreach (var endpoint in endpoints.DataSources.SelectMany(ds => ds.Endpoints))
                {
                    Console.WriteLine($"DEBUG: Endpoint: {endpoint.DisplayName}");
                }
                
                // Add debugging for route matching
                Console.WriteLine("DEBUG: Route order: 1. MapControllers (WebAPI), 2. Health check, 3. API pattern, 4. Default MVC");
                
                // Add request logging middleware for debugging
                app.Use(async (context, next) =>
                {
                    Console.WriteLine($"DEBUG: Request: {context.Request.Method} {context.Request.Path}");
                    await next();
                });
            });
        }

        private string ExtractDatabasePath(string connectionString)
        {
            // Parse connection string to extract Data Source or Filename
            var parts = connectionString.Split(';');
            foreach (var part in parts)
            {
                var trimmedPart = part.Trim();
                if (trimmedPart.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                {
                    return trimmedPart.Substring("Data Source=".Length).Trim();
                }
                if (trimmedPart.StartsWith("Filename=", StringComparison.OrdinalIgnoreCase))
                {
                    return trimmedPart.Substring("Filename=".Length).Trim();
                }
            }
            return null;
        }
    }
}
