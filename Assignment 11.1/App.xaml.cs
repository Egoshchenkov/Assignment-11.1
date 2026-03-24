using Assignment_11._1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // this service provider will register all our services/ dbcontext and also provide 
        // instances/ objects as we inject those services in the constructors of diff classes
        // in our app
        private ServiceProvider provider;
        public App()
        {
            ServiceCollection services = new ServiceCollection();

            services.AddDbContext<BookContext>(options =>
            {
                options.UseSqlite("Data Source=products.db");
            }
            );
            //interface,implementor
            services.AddSingleton<Services.ICRUD, Services.CRUD>();
            services.AddSingleton<MainWindow>();

            provider = services.BuildServiceProvider();
        }

        private void OnStartUp(object sender, StartupEventArgs e)
        {
            var mainWindow = provider.GetService<MainWindow>();
            mainWindow.Show();
        }


    }

}
