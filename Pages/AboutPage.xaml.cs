using System.Windows.Input;

namespace qt.Pages;

public partial class AboutPage : ContentPage
{
    public ICommand TapCommand => new Command<string>(async (url) => await Launcher.OpenAsync(url));
    public AboutPage()
	{
		InitializeComponent();
        BindingContext = this;
    }

    async private void OnHomeBtnClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }
}