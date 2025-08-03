using System.Diagnostics;

namespace qt
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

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
    }
}
