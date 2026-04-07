
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using System.Windows.Media;
using TKDataManager.util;

namespace TKDataManager.behavior
{
    public class UserControlBehavior : Behavior<UserControl>
    {
        /// <summary>
        /// 关闭窗口
        /// </summary>
        public bool Close
        {
            get { return (bool)GetValue(CloseProperty); }
            set { SetValue(CloseProperty, value); }
        }
        public static readonly DependencyProperty CloseProperty =
            DependencyProperty.Register("Close", typeof(bool), typeof(UserControlBehavior), new PropertyMetadata(false, OnCloseChanged));
        private static void OnCloseChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Log.info("OnCloseChanged");
            var uc = ((UserControlBehavior)d).AssociatedObject;
            var newValue = (bool)e.NewValue;
            if (newValue)
            {
                Window window =  GetParent(uc);
                Log.info("OnCloseChanged window="+ window);
                window.Close();
            }
            //var window = ((WindowBehavior)d).AssociatedObject;
            //var newValue = (bool)e.NewValue;
            //if (newValue)
            //{
            //    window.Close();
            //}
        }
        public static Window GetParent (DependencyObject obj) {
           
            if (obj == null) {
                return null;
            }
            if (obj is Window)
            {
                return (Window)(obj);
            }
            else if (obj is FrameworkElement) {
                return GetParent(((FrameworkElement)obj).Parent);
            }
            
            return null;
        }
       
    }

}
