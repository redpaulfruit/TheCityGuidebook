using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TheCityGuidebook.Models;
using TheCityGuidebook.ViewModels;

namespace TheCityGuidebook.Views
{
    /// <summary>
    /// Логика взаимодействия для DictionaryView.xaml
    /// </summary>
    public partial class DictionaryView : UserControl
    {
        public DictionaryView()
        {
            InitializeComponent();
        }

        private void Term_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2 ||
                sender is not FrameworkElement { DataContext: Term term } ||
                DataContext is not DictionaryViewModel vm)
                return;

            if (vm.EditTermCommand.CanExecute(term))
                vm.EditTermCommand.Execute(term);
        }
    }
}
