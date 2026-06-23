using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using OrquestradorIA.Data.Extensions;

namespace Tissoft.OrquestradorLocal.Desktop;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		// 4. Adaptação do Carregamento do appsettings.json no MAUI
		var assembly = Assembly.GetExecutingAssembly();
		using var stream = assembly.GetManifestResourceStream("Tissoft.OrquestradorLocal.Desktop.appsettings.json");
		if (stream != null)
		{
			var config = new ConfigurationBuilder()
				.AddJsonStream(stream)
				.Build();
			
			builder.Configuration.AddConfiguration(config);
		}

		builder.Services.AddMauiBlazorWebView();
#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
#endif

		// Injeção de Dependências Legadas
		builder.Services.Configure<OrquestradorIA.Data.Configuration.LlmSettings>(builder.Configuration.GetSection("LlmSettings"));
		builder.Services.Configure<OrquestradorIA.Data.Configuration.WorkspaceSettings>(builder.Configuration.GetSection("WorkspaceSettings"));
		
		builder.Services.AddOrquestradorDataServices();

		return builder.Build();
	}
}
