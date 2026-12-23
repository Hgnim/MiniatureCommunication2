using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MiniatureCommunication2.Models;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MiniatureCommunication2
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
			var builder = WebApplication.CreateBuilder(args);

			var env = builder.Environment;

			{//初始化日志系统
				var loggerConfig = new LoggerConfiguration()
														.MinimumLevel.Information()
														.Enrich.FromLogContext()
														.WriteTo.Console()//同时输出至控制台
														.WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day/*按天输出日志文件*/);
				loggerConfig.ReadFrom.Configuration(builder.Configuration.GetSection("SerilogConfig"));//读取json中的配置

				Log.Logger = loggerConfig.CreateLogger();

				builder.Host.UseSerilog(Log.Logger);//将默认日志系统替换为serilog
			}
			if (env.IsDevelopment())
				Log.Information("当前为开发模式");
			Log.Information(
@"----------
微型通信2
版本：正在开发中，无版本号
----------"
);
			Log.Debug("服务端开始加载");

			///加载配置日志输出函数
			static void loadConfigLogger(string configKey,bool isSuccess,string? configValue=null) {
				if(isSuccess)
					Log.Debug($"已加载\"{configKey}\"配置：{configValue}");
				else
					Log.Warning($"未成功加载\"{configKey}\"配置");
			}

			builder.Services.AddControllersWithViews();

			{
				const string key = "Config:Server:Url";
				string? url = builder.Configuration.GetSection(key).Get<string>();
				if (url != null) {
					builder.WebHost.UseUrls(url);
					loadConfigLogger(key, true, url);
				}
				else
					loadConfigLogger(key, false);
			}
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddSession();

			var app = builder.Build();

			{
				const string key = "Config:Server:PathBase";
				//PathBase不能只包含单独的斜杠；开头必须是斜杠，结尾不能是斜杠；可以为空或为null
				string ? pathBase = builder.Configuration.GetSection(key).Get<string>();
				if (pathBase != null) {
					StaticData.Config.PathBase = pathBase;//保存至静态数据中，更方便其它地方使用
					app.UsePathBase(pathBase);
					loadConfigLogger(key, true, pathBase);
				}
				else
					loadConfigLogger(key, false);
			}
			app.UseSession();

			/*// Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }*/
			app.UseHttpsRedirection();
			app.UseStaticFiles();
			app.UseRouting();
			/*app.UseAuthentication();
			app.UseAuthorization();*/
			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}"); // /{id?}");
			app.Run();
		}
	}
}
