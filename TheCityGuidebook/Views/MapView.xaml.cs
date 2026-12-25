using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using TheCityGuidebook.ViewModels;

namespace TheCityGuidebook.Views
{
    /// <summary>
    /// Логика взаимодействия для MapView.xaml
    /// </summary>
    public partial class MapView : UserControl
    {
        public MapView()
        {
            InitializeComponent();
        }

        private void District_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Path path || !int.TryParse(path.Tag?.ToString(), out var districtNumber) || DataContext is not MapViewModel mapViewModel)
                return;

            mapViewModel.SelectDistrictCommand.Execute(districtNumber);
        }

        private void MapCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            DistrictLabels.Children.Clear();

            if (DataContext is not MapViewModel mapViewModel)
                return;

            foreach (var path in MapCanvas.Children.OfType<Path>())
            {
                if (!int.TryParse(path.Tag?.ToString(), out var number) || !mapViewModel.HasArticleForDistrict(number))
                    continue;

                var bounds = path.RenderedGeometry.Bounds;
                if (bounds.IsEmpty)
                    continue;

                var center = path.TranslatePoint(new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2), DistrictLabels);

                const double labelWidth = 60;
                const double labelHeight = 50;

                var label = new TextBlock
                {
                    Text = number.ToString(),
                    Width = labelWidth,
                    Height = labelHeight,
                    FontSize = 30,
                    FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                Canvas.SetLeft(label, center.X - labelWidth / 2);
                Canvas.SetTop(label, center.Y - labelHeight / 2);
                DistrictLabels.Children.Add(label);
            }
        }
    }
}
