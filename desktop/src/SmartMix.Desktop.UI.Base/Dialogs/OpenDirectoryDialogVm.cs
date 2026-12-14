using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System.Windows.Forms;

namespace BSU.UI.Base.Dialogs
{
    public class OpenDirectoryDialogVm : ViewModelBase
    {
        private readonly string _defaultPath;
        private readonly bool _multiselect;
        private string _selectedPath;

        public OpenDirectoryDialogVm()
        {
            RegisterCommands();
        }

        public OpenDirectoryDialogVm(string defaultPath, bool multiselect = false)
        {
            _defaultPath = defaultPath;
            _multiselect = multiselect;
            RegisterCommands();
        }

        public void Open()
        {
            OpenCommand.Execute(null);
        }

        public static RelayCommand OpenCommand { get; set; }

        public string SelectedPath
        {
            get { return _selectedPath; }
            set
            {
                _selectedPath = value;
                RaisePropertyChanged();
            }
        }

        private void RegisterCommands()
        {
            OpenCommand = new RelayCommand(ExecuteOpenFileDialog);
        }

        private void ExecuteOpenFileDialog()
        {
            var dialog = new FolderBrowserDialog();
            dialog.ShowDialog();

            SelectedPath = dialog.SelectedPath;
        }
    }
}