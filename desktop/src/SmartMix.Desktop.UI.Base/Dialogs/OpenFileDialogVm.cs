using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace BSU.UI.Base.Dialogs
{
    public class OpenFileDialogVm : ViewModelBase
    {
        private readonly string _defaultPath;
        private readonly bool _multiselect;
        private string _selectedPath;
        private string[] _fileNames;

        public OpenFileDialogVm()
        {
            RegisterCommands();
        }

        public OpenFileDialogVm(string defaultPath, bool multiselect = false)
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

        public string[] FileNames
        {
            get { return _fileNames; }
            set
            {
                _fileNames = value;
                RaisePropertyChanged();
            }
        }

        private void RegisterCommands()
        {
            OpenCommand = new RelayCommand(ExecuteOpenFileDialog);
        }

        private void ExecuteOpenFileDialog()
        {
            var dialog = new OpenFileDialog
            {
                InitialDirectory = _defaultPath,
                Multiselect = _multiselect
            };
            dialog.ShowDialog();

            SelectedPath = dialog.FileName;
            FileNames = dialog.FileNames;
        }
    }
}