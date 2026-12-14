using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace BSU.UI.Base.Common.Waiting.View
{
    /// <summary>
    /// Interaction logic for LoadingWait.xaml
    /// </summary>
    public partial class LoadingWait : UserControl
    {
        /// <summary>
        /// Представляет анимацию элемента loader.
        /// </summary>
        private DoubleAnimation _animation;

        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public LoadingWait()
        {
            InitializeComponent();

            _animation = new DoubleAnimation(0, 360, new Duration(TimeSpan.FromMilliseconds(2000)));
            _animation.RepeatBehavior = RepeatBehavior.Forever;
        }

        private void HandleAnimationTick(object sender, EventArgs e)
        {
            SpinnerRotate.Angle = (SpinnerRotate.Angle + 36) % 360;
        }

        private void HandleLoaded(object sender, RoutedEventArgs e)
        {
            const double offset = Math.PI;
            const double step = Math.PI * 2 / 10.0;

            SetPosition(C0, offset, 0.0, step);
            SetPosition(C1, offset, 1.0, step);
            SetPosition(C2, offset, 2.0, step);
            SetPosition(C3, offset, 3.0, step);
            SetPosition(C4, offset, 4.0, step);
            SetPosition(C5, offset, 5.0, step);
            SetPosition(C6, offset, 6.0, step);
            SetPosition(C7, offset, 7.0, step);
            SetPosition(C8, offset, 8.0, step);
        }

        private void HandleUnloaded(object sender, RoutedEventArgs e)
        {
            Stop();
        }

        private void HandleVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is bool isVisible && isVisible == true)
                Start();
            else
                Stop();
        }

        /// <summary>
        /// Выполняет старт анимации.
        /// </summary>
        private void Start()
        {
            Mouse.OverrideCursor = Cursors.Wait;
            SpinnerRotate.BeginAnimation(RotateTransform.AngleProperty, _animation);
        }

        /// <summary>
        /// Выполняет остановку анимации.
        /// </summary>
        private void Stop()
        {
            Mouse.OverrideCursor = null;
            SpinnerRotate.BeginAnimation(RotateTransform.AngleProperty, null);
        }

        /// <summary>
        /// Устанавливает позицию для элемента <paramref name="ellipse"/> по указанным параметрам.
        /// </summary>
        /// <param name="ellipse">Эллипс элемента loader..</param>
        /// <param name="offset">Смещение.</param>
        /// <param name="posOffSet">Дополнительное смещение</param>
        /// <param name="step">Шаг.</param>
        private void SetPosition(Ellipse ellipse, double offset, double posOffSet, double step)
        {
            ellipse.SetValue(Canvas.LeftProperty, 50.0 + Math.Sin(offset + posOffSet * step) * 50.0);
            ellipse.SetValue(Canvas.TopProperty, 50 + Math.Cos(offset + posOffSet * step) * 50.0);
        }
    }
}