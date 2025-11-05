using Microsoft.EntityFrameworkCore;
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
using WpfApp1.Controllers;
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            using (var context = new ServiceCenterContext())
            {
                var equipment = context.Equipment
                    .Include(e => e.Manufacturer)
                    .Include(e => e.Supplier)
                    .Include(e => e.Type)
                    .ToList();

                foreach (var item in equipment)
                {
                    UserControl1 controller = new UserControl1(item);
                    ListProduct.Items.Add(controller);
                }
            }
        }
    }
}