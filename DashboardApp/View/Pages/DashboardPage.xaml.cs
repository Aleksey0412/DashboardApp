using DashboardApp.Models;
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

namespace DashboardApp.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для DashboardPage.xaml
    /// </summary>
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();

            LoadData();
        }
        public void LoadData()
        {
            //общее кол-во

            //Морозильные аппараты
            FridgeCountTbl.Text = App.context.Warehouses.Count().ToString();
            //Товар
            FridgeCountTb1l.Text = App.context.Products.Count().ToString();
            //Поставщики
            FridgeCountTb2l.Text = App.context.Suppliers.Count().ToString();

            //Кол-во объема

            //Весь доступный обьем
            FridgeCountTb3l.Text = App.context.Fridges.Sum(fridge => fridge.TotalVolume).ToString("F0") + " л";
            //Занято
            FridgeCountTb5l.Text = App.context.Fridges.Sum(fridge => fridge.UsedVolume).ToString("F0") + " л";
            //Свободно
            FridgeCountTb4l.Text = App.context.Fridges.Sum(fridge => fridge.TotalVolume - fridge.UsedVolume).ToString("F0") + " л";
        }

    }
}
