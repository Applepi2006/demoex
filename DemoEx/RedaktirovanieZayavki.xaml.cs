using DemoEx.Methods;
using DemoEx.Models;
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
using System.Windows.Shapes;

namespace DemoEx
{
    /// <summary>
    /// Логика взаимодействия для RedaktirovanieZayavki.xaml
    /// </summary>
    public partial class RedaktirovanieZayavki : Window
    {
        string NaimenovaniePartnera = DobavlenieRedaktirovanieZayavki.currentPartnerProductsRequest.NaimenovaniePartnera;
        Partners currentPartner = new Partners();
        public RedaktirovanieZayavki()
        {
            InitializeComponent();

            using (ContextDb  db = new ContextDb())
            {
                var query = from partner in db.Partnerss
                            where partner.NaimenovaniePartnera == NaimenovaniePartnera
                            select partner;
                currentPartner = query.FirstOrDefault();
                if (currentPartner != null)
                {
                    if (currentPartner.TipPartnera == "ООО" || currentPartner.TipPartnera == "ООО\r\n")
                    {
                        TipPartneraComboBox.SelectedIndex = 0;
                    }
                    else if (currentPartner.TipPartnera == "ЗАО" || currentPartner.TipPartnera == "ЗАО\r\n")
                    {
                        TipPartneraComboBox.SelectedIndex = 1;
                    }
                    else if (currentPartner.TipPartnera == "ПАО" || currentPartner.TipPartnera == "ПАО\r\n")
                    {
                        TipPartneraComboBox.SelectedIndex = 2;
                    }
                    else if (currentPartner.TipPartnera == "ОАО" || currentPartner.TipPartnera == "ОАО\r\n")
                    {
                        TipPartneraComboBox.SelectedIndex = 3;
                    }

                    NaimenovaniePartneraTextBox.Text = currentPartner.NaimenovaniePartnera;
                    DirektorTextBox.Text = currentPartner.Direktor;
                    YuridicheskiiAdresPartneraTextBox.Text = currentPartner.YuridicheskiiAdresPartnera;
                    ElPochtaPartneraTextBox.Text = currentPartner.ElPochtaPartnera;
                    TelephonPartneraTextBox.Text = currentPartner.TelephonPartnera;
                    ReitingTextBox.Text = currentPartner.Reiting;
                }
            }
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

        private void Sohranenie_Click(object sender, RoutedEventArgs e)
        {
            using (ContextDb db = new ContextDb())
            {
                bool Rezultat = Methodi.ProverkaPoleiZayavki(TipPartneraComboBox, NaimenovaniePartneraTextBox, DirektorTextBox, YuridicheskiiAdresPartneraTextBox, ElPochtaPartneraTextBox, TelephonPartneraTextBox, ReitingTextBox);
                if (Rezultat == false)
                {
                    return;
                }

                var query = from partner in db.Partnerss
                            where partner.NaimenovaniePartnera == NaimenovaniePartnera
                            select partner;
                var item = query.FirstOrDefault();

                var query2 = from zayavka in db.PartnerProductsRequests
                             where zayavka.NaimenovaniePartnera == NaimenovaniePartnera
                             select zayavka;
                var item2 = query2.ToList();
                //Создание новой заявки
                if (item != null)
                {
                    item.TipPartnera = TipPartneraComboBox.Text;
                    item.NaimenovaniePartnera = NaimenovaniePartneraTextBox.Text;
                    item.Direktor = DirektorTextBox.Text;
                    item.YuridicheskiiAdresPartnera = YuridicheskiiAdresPartneraTextBox.Text;
                    item.ElPochtaPartnera = ElPochtaPartneraTextBox.Text;
                    item.TelephonPartnera = TelephonPartneraTextBox.Text;
                    item.Reiting = ReitingTextBox.Text;
                }
                foreach (var zayavka in item2)
                {
                    zayavka.NaimenovaniePartnera = NaimenovaniePartneraTextBox.Text;
                }

                db.SaveChanges();

                DobavlenieRedaktirovanieZayavki dobavlenieRedaktirovanieZayavki = new DobavlenieRedaktirovanieZayavki();
                dobavlenieRedaktirovanieZayavki.Show();
                this.Hide();
            }
        }

        private void Otmenenie_Click(object sender, RoutedEventArgs e)
        {
            DobavlenieRedaktirovanieZayavki dobavlenieRedaktirovanieZayavki = new DobavlenieRedaktirovanieZayavki();
            dobavlenieRedaktirovanieZayavki.Show();
            this.Hide();
        }
    }
}
