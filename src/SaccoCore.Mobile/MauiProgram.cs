using Microsoft.Extensions.Logging;
using SaccoCore.Mobile.Services;
using SaccoCore.Mobile.ViewModels;
using SaccoCore.Mobile.Views;

namespace SaccoCore.Mobile;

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
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddHttpClient<IApiService, ApiService>(client =>
		{
			client.BaseAddress = new Uri("http://localhost:5089/api/v1/");
		});

		builder.Services.AddTransient<MemberBalanceViewModel>();
		builder.Services.AddTransient<MemberBalancePage>();
		builder.Services.AddTransient<LoanApplicationViewModel>();
		builder.Services.AddTransient<LoanApplicationPage>();
		builder.Services.AddTransient<MpesaRepaymentViewModel>();
		builder.Services.AddTransient<MpesaRepaymentPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
