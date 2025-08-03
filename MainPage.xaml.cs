using qt.Model;
using System.Diagnostics;
using System.Windows.Input;

namespace qt
{
    public partial class MainPage : ContentPage
    {
        public bool DatabaseLoaded { 
            get
            {
                return !string.IsNullOrEmpty(QuestionStore.DatabaseFilename);
            }
        }
        
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void OnNewDBBtnClicked(object sender, EventArgs e)
        {
            Trace.WriteLine("new");
        }

        private async void OnOpenDBBtnClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.Default.PickAsync();
                if (result != null)
                {
                    QuestionStore.LoadDatabase(result.FileName);
                    OnPropertyChanged(nameof(DatabaseLoaded));
                }
            }
            catch (Exception ex)
            {
                OnPropertyChanged(nameof(DatabaseLoaded));
            }
        }

        async private void OnAboutBtnClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//about");
        }

        async private void OnGotoQuestionsBtnClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//questions");
        }
    }
}
