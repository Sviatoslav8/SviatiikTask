using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
using WidgetsForSchool;
using WidgetsForSchool.Repository;

namespace TaskSchool
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly WidgetsRepository _repository;
        public MainWindow()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("config.json")
                .Build();
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseSqlServer(config["ConnectionString"])
                .Options;
            var context = new DataContext(options);
            _repository = new WidgetsRepository(context);
            InitializeComponent();
        }
    }
}