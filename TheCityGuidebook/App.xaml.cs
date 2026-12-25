using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using TheCityGuidebook.Data;

namespace TheCityGuidebook
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AppDataContext.DbPath)!);

                using var db = new AppDataContext();
                db.Database.Migrate();
                SeedArticleLoader.Load(db);
                SeedTermLoader.Load(db);

                var window = new MainWindow();
                MainWindow = window;
                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured while getting database ready: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }
    }
}
