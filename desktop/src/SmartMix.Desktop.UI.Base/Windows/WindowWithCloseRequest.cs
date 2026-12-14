using System.Windows;

namespace BSU.UI.Base.Windows
{
    public class WindowWithCloseRequest : Window
    {
        public static readonly DependencyProperty CloseRequestProperty = DependencyProperty.Register(
            "CloseRequest", typeof(bool), typeof(WindowWithCloseRequest), new PropertyMetadata(default(bool),
                new PropertyChangedCallback(CloseRequestChangedCallback)));

        private static void CloseRequestChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
            {
                var w = (WindowWithCloseRequest)d;
                w.Close();
            }
        }

        public bool CloseRequest
        {
            get { return (bool)GetValue(CloseRequestProperty); }
            set { SetValue(CloseRequestProperty, value); }
        }
    }
}
