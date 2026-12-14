namespace BSU.UI.Base.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Представляет объект модели презентации.
    /// </summary>
    public abstract class PresentationObject : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion INotifyPropertyChanged Members
    }
}
