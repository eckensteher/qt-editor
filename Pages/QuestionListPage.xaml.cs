namespace qt.Pages;

public partial class QuestionListPage : ContentPage
{
	public QuestionListPage()
	{
		InitializeComponent();
	}

    async private void OnHomeBtnClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }
}