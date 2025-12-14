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

using System.Data.Entity;
using DemoEx.Models;

namespace DemoEx
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //using (ContextDb db = new ContextDb())
            //{
            //    MaterialType materialType = new MaterialType() { TipMateriala = "Тип материала 1", ProcentBraka = 0.002};
            //    db.MaterialTypes.Add(materialType);
            //    db.SaveChanges();
            //}
        }

        private void ZayavkiPartnerov_Click(object sender, RoutedEventArgs e)
        {
            ZayavkiPartnerov zayavkiPartnerov = new ZayavkiPartnerov();
            zayavkiPartnerov.Show();
            this.Hide();
        }

        private void MainWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Hide();
        }

        private void RedaktirovanieSozdanieZayavki_Click(object sender, RoutedEventArgs e)
        {
            DobavlenieRedaktirovanieZayavki dobavlenieRedaktirovanieZayavki = new DobavlenieRedaktirovanieZayavki();
            dobavlenieRedaktirovanieZayavki.Show();
            this.Hide();
        }
    }
}