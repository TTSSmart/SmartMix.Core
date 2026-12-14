using System.Windows;
using Microsoft.Xaml.Behaviors;

namespace BSU.UI.Base.Behaviors
{
    /// <summary>
    /// Поведение, которое устанавливает элементу наследующему от FrameworkElement отступ заданный в свойстве. 
    /// FrameworkElement должен быть в свойстве Content класса Window.
    /// </summary>
    public class WindowContentMarginResizeBehavior : Behavior<Window>
    {
        private FrameworkElement _element;
        private Thickness _marginOfElement;

        public WindowContentMarginResizeBehavior()
        {
            Margin = new Thickness();
            TargetWindowState = WindowState.Maximized;
        }

        /// <summary>
        /// Отступ, который будет установлен, если состояние окна совпадает с заданным в свойстве <see cref="TargetWindowState"/>
        /// </summary>
        public Thickness Margin { get; set; }

        /// <summary>
        /// Состояние как условие. Если у окна это состояние, то устанавливается отступ,
        /// заданный в свойстве <see cref="Margin"/>, иначе возвращает предыдущий.
        /// </summary>
        public WindowState TargetWindowState { get; set; }

        protected override void OnAttached()
        {
            base.OnAttached();

            //if (AssociatedObject != null)
            //{
            //    AssociatedObject.Initialized += AssociatedObject_Initialized;
            //}
        }

        protected override void OnDetaching()
        {
            //if (AssociatedObject != null)
            //{
            //    AssociatedObject.Initialized -= AssociatedObject_Initialized;
            //    AssociatedObject.StateChanged -= Window_StateChanged;
            //}

            base.OnDetaching();
        }

        private void AssociatedObject_Initialized(object sender, System.EventArgs e)
        {
            Window window = AssociatedObject;
            _element = window.Content as FrameworkElement;
            if (_element != null)
            {
                _marginOfElement = _element.Margin;
                UpdateWindowState(window); //нужно, если окно развёрнуто на весь экран изначально.
                window.StateChanged += (x, y) => { UpdateWindowState((Window)x); };
            }
        }

        private void UpdateWindowState(Window window)
        {
            _element.Margin = window.WindowState == TargetWindowState ? Margin : _marginOfElement;
        }
    }
}
