using System.Diagnostics;
using System.Windows.Input;

namespace qt
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
       
        private void OnOpenDBBtnClicked(object sender, EventArgs e)
        {
            Trace.WriteLine("open");
        }

        private void OnNewDBBtnClicked(object sender, EventArgs e)
        {
            Trace.WriteLine("new");
        }

        async private void OnAboutBtnClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//about");
        }
    }
}
