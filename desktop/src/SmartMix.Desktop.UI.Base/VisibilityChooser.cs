using System.Windows;

namespace BSU.UI.Base
{
    public class ConditionChooser : DependencyObject
    {
        public static readonly DependencyProperty IsInDesignModeProperty = DependencyProperty.Register(
            "IsInDesignMode", typeof(bool), typeof(ConditionChooser),
            new PropertyMetadata(default(bool), new PropertyChangedCallback(IsInDesignPropertyCallback)));

        public static readonly DependencyProperty VisibilityProperty = DependencyProperty.Register(
            "Visibility", typeof(Visibility), typeof(ConditionChooser), new PropertyMetadata(default(Visibility)));

        public static readonly DependencyProperty ForceVisibleStateProperty = DependencyProperty.Register(
            "ForceVisibleState", typeof(bool), typeof(ConditionChooser), new PropertyMetadata(default(bool),
                new PropertyChangedCallback(ForceVisibleStateCallback)));

        public static readonly DependencyProperty AreConditionsTrueProperty = DependencyProperty.Register(
            "AreConditionsTrue", typeof(bool), typeof(ConditionChooser), new PropertyMetadata(default(bool),
                new PropertyChangedCallback(IsConditionsTrueCallback)));


        private static void IsConditionsTrueCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((ConditionChooser)d).Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Hidden;
        }

        private static void IsInDesignPropertyCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ConditionChooser)d;
            UpdateIsConditionsTrue(control, (bool)e.NewValue, control.ForceVisibleState);
        }

        private static void ForceVisibleStateCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ConditionChooser)d;
            UpdateIsConditionsTrue(control, control.IsInDesignMode, (bool)e.NewValue);
        }

        private static void UpdateIsConditionsTrue(ConditionChooser control, bool isInDesignMode, bool forceVisibleState)
        {
            control.AreConditionsTrue = isInDesignMode && forceVisibleState;
        }

        private static void UpdateVisibility(ConditionChooser control)
        {
            if (control.IsInDesignMode && control.ForceVisibleState)
            {
                control.Visibility = Visibility.Visible;
            }
            else
            {
                control.Visibility = Visibility.Hidden;
            }
        }

        public Visibility Visibility
        {
            get { return (Visibility)GetValue(VisibilityProperty); }
            set { SetValue(VisibilityProperty, value); }
        }

        /// <summary>
        /// Возвращает True, если условия соблюдены
        /// </summary>
        public bool AreConditionsTrue
        {
            get { return (bool)GetValue(AreConditionsTrueProperty); }
            set { SetValue(AreConditionsTrueProperty, value); }
        }

        /// <summary>
        /// Сообщает селектору состояний, что нужно принудительно присваивать 
        /// свойству <see cref="AreConditionsTrue"/> значение true
        /// </summary>
        public bool ForceVisibleState
        {
            get { return (bool)GetValue(ForceVisibleStateProperty); }
            set { SetValue(ForceVisibleStateProperty, value); }
        }

        /// <summary>
        /// Возвращает или задаёт, что в данный момент проект находится в режиме дизайнера кода
        /// </summary>
        public bool IsInDesignMode
        {
            get { return (bool)GetValue(IsInDesignModeProperty); }
            set { SetValue(IsInDesignModeProperty, value); }
        }
    }
}
