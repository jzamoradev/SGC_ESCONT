using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SGC_ESCONT.Web.Data;
using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading;

namespace SGC_ESCONT.Web;

public class Startup
{
    private static Process? _nextDevServerProcess;

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllersWithViews();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseInMemoryDatabase("SGC_ESCONT");
        });

        services.AddSpaStaticFiles(options =>
        {
            options.RootPath = "ClientApp/.next";
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (!env.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        if (env.IsDevelopment())
        {
            EnsureNextDevServerRunning(env.ContentRootPath);
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapControllerRoute(
                name: "mvc",
                pattern: "mvc/{controller=Home}/{action=Index}/{id?}");
        });

        app.UseSpaStaticFiles();

        app.UseSpa(spa =>
        {
            spa.Options.SourcePath = "ClientApp";

            if (env.IsDevelopment())
            {
                spa.UseProxyToSpaDevelopmentServer("http://localhost:3000");
            }
        });
    }

    private static void EnsureNextDevServerRunning(string contentRootPath)
    {
        if (IsPortOpen("127.0.0.1", 3000))
        {
            return;
        }

        if (_nextDevServerProcess is { HasExited: false })
        {
            WaitForPort("127.0.0.1", 3000, TimeSpan.FromSeconds(30));
            return;
        }

        var workingDirectory = System.IO.Path.Combine(contentRootPath, "ClientApp");
        var startInfo = new ProcessStartInfo
        {
            FileName = "cmd",
            Arguments = "/c npm run dev",
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        _nextDevServerProcess = Process.Start(startInfo);
        WaitForPort("127.0.0.1", 3000, TimeSpan.FromSeconds(60));
    }

    private static bool IsPortOpen(string host, int port)
    {
        try
        {
            using var client = new TcpClient();
            var result = client.BeginConnect(host, port, null, null);
            var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(200));
            if (!success) return false;
            client.EndConnect(result);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void WaitForPort(string host, int port, TimeSpan timeout)
    {
        var start = DateTime.UtcNow;
        while (DateTime.UtcNow - start < timeout)
        {
            if (IsPortOpen(host, port))
            {
                return;
            }

            Thread.Sleep(250);
        }

        throw new InvalidOperationException($"Next.js dev server did not start on http://{host}:{port} within {timeout.TotalSeconds} seconds.");
    }
}
