using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Models;

namespace WpfApp1.Controllers
{
    /// <summary>
    /// Логика взаимодействия для UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public UserControl1(Equipment equipment)
        {
            InitializeComponent();
            DataContext = equipment;

            if (equipment.Discount > 15)
            {
                ProductDiscount.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
            }
            if (equipment.Discount > 0)
            {
                RunPrice.Foreground = new SolidColorBrush(Colors.Red);
                RunPrice.TextDecorations = TextDecorations.Strikethrough;

                RunNewPrice.Foreground = new SolidColorBrush(Colors.Black);
                RunNewPrice.Text = $"{equipment.RentalCost - (equipment.RentalCost * equipment.Discount) / 100}";
            }
            else
            {
                RunNewPrice.Text = string.Empty;
            }

        }
    }
}
