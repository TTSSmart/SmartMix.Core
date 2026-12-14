using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace BSU.UI.Base.Helpers
{
    public class TreeViewHelper
    {
        private static Dictionary<DependencyObject, TreeViewSelectedItemBehavior> behaviors = new Dictionary<DependencyObject, TreeViewSelectedItemBehavior>();

        public static object GetSelectedItem(DependencyObject obj)
        {
            return (object)obj.GetValue(SelectedItemProperty);
        }

        public static void SetSelectedItem(DependencyObject obj, object value)
        {
            obj.SetValue(SelectedItemProperty, value);
        }

        // Using a DependencyProperty as the backing store for SelectedItem.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.RegisterAttached("SelectedItem", typeof(object), typeof(TreeViewHelper), new UIPropertyMetadata(null, SelectedItemChanged));

        private static void SelectedItemChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (!(obj is TreeView))
                return;

            if (!behaviors.ContainsKey(obj))
                behaviors.Add(obj, new TreeViewSelectedItemBehavior(obj as TreeView));

            TreeViewSelectedItemBehavior view = behaviors[obj];
            view.ChangeSelectedItem(e.NewValue);
        }
        private class TreeViewSelectedItemBehavior
        {
            TreeView view;
            public TreeViewSelectedItemBehavior(TreeView view)
            {
                this.view = view;
                view.SelectedItemChanged += (sender, e) => SetSelectedItem(view, e.NewValue);
            }

            internal void ChangeSelectedItem(object p)
            {
                TreeViewItem item = (TreeViewItem)view.ItemContainerGenerator.ContainerFromItem(p);
                item.IsSelected = true;
            }
        }
    }

    public class BindableSelectedItemBehavior : Behavior<TreeView>
    {
        private static Dictionary<BindableSelectedItemBehavior, DependencyObject> behaviors = new Dictionary<BindableSelectedItemBehavior, DependencyObject>();

        #region SelectedItem Property

        public object SelectedItem
        {
            get { return (object)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register("SelectedItem", typeof(object), typeof(BindableSelectedItemBehavior), new UIPropertyMetadata(null, OnSelectedItemChanged));

        private static void OnSelectedItemChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!behaviors.ContainsKey((BindableSelectedItemBehavior)sender))
                return;

            TreeView view = (TreeView)behaviors[(BindableSelectedItemBehavior)sender];

            TreeViewItem item = (TreeViewItem)view.ItemContainerGenerator.ContainerFromItem(e.NewValue);
            if (item != null)
                item.IsSelected = true;
        }

        #endregion

        protected override void OnAttached()
        {
            base.OnAttached();

            if (!behaviors.ContainsKey(this))
            {
                behaviors.Add(this, AssociatedObject);
            }

            this.AssociatedObject.SelectedItemChanged += (sender, e) => { SelectedItem = e.NewValue; };
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            if (this.AssociatedObject != null)
            {
                if (behaviors.ContainsKey(this))
                {
                    behaviors.Remove(this);
                }
            }
        }

    }
}
