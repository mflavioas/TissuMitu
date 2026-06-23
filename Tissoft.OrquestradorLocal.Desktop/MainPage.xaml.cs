namespace Tissoft.OrquestradorLocal.Desktop;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

		Loaded += (s, e) =>
		{
			const int WindowWidth = 1280;
			const int WindowHeight = 800;

			if (this.Window != null)
			{
				this.Window.Width = WindowWidth;
				this.Window.Height = WindowHeight;
				
				// Center the window
				var displayInfo = DeviceDisplay.Current.MainDisplayInfo;
				this.Window.X = (displayInfo.Width / displayInfo.Density - WindowWidth) / 2;
				this.Window.Y = (displayInfo.Height / displayInfo.Density - WindowHeight) / 2;
			}
		};
	}
}
