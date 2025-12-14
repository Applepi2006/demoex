using DemoEx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DemoEx.Methods
{
    public static class Methodi
    {
        public static bool ProverkaPoleiZayavki(ComboBox TipPartneraComboBox, TextBox NaimenovaniePartneraTextBox, TextBox DirektorTextBox, TextBox YuridicheskiiAdresPartneraTextBox, TextBox ElPochtaPartneraTextBox, TextBox TelephonPartneraTextBox, TextBox ReitingTextBox)
        {
            //Метод для проверки верного заполнения полей при редактировании заявки
            if (TipPartneraComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TipPartneraComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(NaimenovaniePartneraTextBox.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                NaimenovaniePartneraTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(DirektorTextBox.Text))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                DirektorTextBox.Focus();
                return false;

            }

            if (string.IsNullOrWhiteSpace(YuridicheskiiAdresPartneraTextBox.Text))
            {
                MessageBox.Show("Введите юридический адрес", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                YuridicheskiiAdresPartneraTextBox.Focus();
                return false;

            }

            string email = ElPochtaPartneraTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {

                MessageBox.Show("Введите электронную почту", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ElPochtaPartneraTextBox.Focus();
                return false;

            }
            if (!email.Contains("@") || email.IndexOf("@") == 0 || email.IndexOf("@") == email.Length - 1 || !email.Contains("."))
            {
                MessageBox.Show("Введите корректный email адрес (...@...)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ElPochtaPartneraTextBox.Focus();
                return false;
            }

            string phone = TelephonPartneraTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TelephonPartneraTextBox.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{3} \d{3} \d{2} \d{2}$"))
            {
                MessageBox.Show("Телефон должен быть в формате: 111 111 11 11", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TelephonPartneraTextBox.Focus();
                return false;
            }

            string rating = ReitingTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(rating))
            {
                MessageBox.Show("Введите рейтинг", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ReitingTextBox.Focus();
                return false;
            }
            if (!int.TryParse(rating, out int ratingValue) || ratingValue < 1 || ratingValue > 10)
            {
                MessageBox.Show("Рейтинг должен быть числом от 1 до 10", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ReitingTextBox.Focus();
                return false;
            }
            return true;
        }
        public static bool ProverkaPoleiZayavki(ComboBox TipPartneraComboBox, TextBox NaimenovaniePartneraTextBox, TextBox DirektorTextBox, TextBox YuridicheskiiAdresPartneraTextBox, TextBox ElPochtaPartneraTextBox, TextBox TelephonPartneraTextBox, TextBox ReitingTextBox, ComboBox ProdukciyaComboBox, TextBox KolvoProdukciiTextBox)
        {
            //Метод для проверки верного заполнения полей при добавлении заявки заявки
            if (TipPartneraComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TipPartneraComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(NaimenovaniePartneraTextBox.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                NaimenovaniePartneraTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(DirektorTextBox.Text))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                DirektorTextBox.Focus();
                return false;

            }

            if (string.IsNullOrWhiteSpace(YuridicheskiiAdresPartneraTextBox.Text))
            {
                MessageBox.Show("Введите юридический адрес", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                YuridicheskiiAdresPartneraTextBox.Focus();
                return false;

            }

            string email = ElPochtaPartneraTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {

                MessageBox.Show("Введите электронную почту", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ElPochtaPartneraTextBox.Focus();
                return false;

            }
            if (!email.Contains("@") || email.IndexOf("@") == 0 || email.IndexOf("@") == email.Length - 1 || !email.Contains("."))
            {
                MessageBox.Show("Введите корректный email адрес (...@...)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ElPochtaPartneraTextBox.Focus();
                return false;
            }

            string phone = TelephonPartneraTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TelephonPartneraTextBox.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{3} \d{3} \d{2} \d{2}$"))
            {
                MessageBox.Show("Телефон должен быть в формате: 111 111 11 11", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TelephonPartneraTextBox.Focus();
                return false;
            }

            string rating = ReitingTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(rating))
            {
                MessageBox.Show("Введите рейтинг", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ReitingTextBox.Focus();
                return false;
            }
            if (!int.TryParse(rating, out int ratingValue) || ratingValue < 1 || ratingValue > 10)
            {
                MessageBox.Show("Рейтинг должен быть числом от 1 до 10", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ReitingTextBox.Focus();
                return false;
            }

            if (ProdukciyaComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите продукцию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TipPartneraComboBox.Focus();
                return false;
            }

            string kolvo = KolvoProdukciiTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(kolvo))
            {
                MessageBox.Show("Введите количество продукции", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ReitingTextBox.Focus();
                return false;
            }
            if (!int.TryParse(kolvo, out int kolvoValue) || kolvoValue < 1)
            {
                MessageBox.Show("Рейтинг должен быть вещевственным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ReitingTextBox.Focus();
                return false;
            }

            return true;
        }
        public static void UpdateZayavki(ListBox ListBoxName)
        {
            //Метод для отображения списка заявок по макету
            using (ContextDb db = new ContextDb())
            {
                //Запрос, возвращающий все данные заявок и партнеров, необходимые для отображения по макету, а также высчитывающий стоимость заказа
                var query = from zakaz in db.PartnerProductsRequests
                            join partner in db.Partnerss on zakaz.NaimenovaniePartnera equals partner.NaimenovaniePartnera
                            join produkciya in db.Productss on zakaz.Produkciya equals produkciya.NaimenovanieProdukcii
                            select new
                            {
                                zakaz.Id,
                                partner.TipPartnera,
                                zakaz.NaimenovaniePartnera,
                                partner.YuridicheskiiAdresPartnera,
                                partner.TelephonPartnera,
                                partner.Reiting,
                                Stoimost = zakaz.KolvoProdukcii * produkciya.MinStoimostDlyaPartnera
                            };
                foreach (var item in query)
                {
                    //Создание элементов, необходимых для отображения по макету
                    ListBoxItem listBoxItem = new ListBoxItem();
                    Border BorderMain = new Border();
                    StackPanel StackPanelMain = new StackPanel();
                    StackPanel StackPanelLeft = new StackPanel();
                    Label TipAndNaimenovanie = new Label();
                    Label YurAdsress = new Label();
                    Label Nomer = new Label();
                    Label Rating = new Label();
                    StackPanel StackPanelRight = new StackPanel();
                    Label Stoimost = new Label();

                    BorderMain.Width = 1400;
                    BorderMain.Height = 250;
                    BorderMain.BorderBrush = Brushes.Black;
                    BorderMain.BorderThickness = new Thickness(2);
                    BorderMain.Margin = new Thickness(15);

                    TipAndNaimenovanie.Width = 1000;
                    TipAndNaimenovanie.Content = $"{item.TipPartnera} | {item.NaimenovaniePartnera}";
                    TipAndNaimenovanie.FontSize = 20;
                    TipAndNaimenovanie.Margin = new Thickness(20, 10, 0, 0);

                    YurAdsress.Content = $"{item.YuridicheskiiAdresPartnera}";
                    YurAdsress.FontSize = 20;
                    YurAdsress.Margin = new Thickness(20, 0, 0, 0);

                    Nomer.Content = $"{item.TelephonPartnera}";
                    Nomer.FontSize = 20;
                    Nomer.Margin = new Thickness(20, 0, 0, 0);

                    Rating.Content = $"{item.Reiting}";
                    Rating.FontSize = 20;
                    Rating.Margin = new Thickness(20, 0, 0, 0);

                    Stoimost.Content = $"{item.Stoimost:F2}";
                    Stoimost.FontSize = 20;
                    Stoimost.Margin = new Thickness(20, 0, 0, 0);

                    //Привязка элементов для корректного отображения
                    StackPanelLeft.Children.Add(TipAndNaimenovanie);
                    StackPanelLeft.Children.Add(YurAdsress);
                    StackPanelLeft.Children.Add(Nomer);
                    StackPanelLeft.Children.Add(Rating);

                    StackPanelRight.Children.Add(Stoimost);

                    StackPanelMain.Children.Add(StackPanelLeft);
                    StackPanelMain.Children.Add(StackPanelRight);
                    StackPanelMain.Orientation = Orientation.Horizontal;
                    StackPanelLeft.Width = 1000;

                    BorderMain.Child = StackPanelMain;
                    listBoxItem.Content = BorderMain;
                    listBoxItem.Tag = item.Id;

                    ListBoxName.Items.Add(listBoxItem);
                }
            }
        }
        public static int RaschetMateriala(int TipProdukciiId, int TipMaterialaId, int NewKolvoProdukcii, int OldKolvoProdukcii, double DlinaProdukcii, double ShirinaProdukcii)
        {
            using (ContextDb db = new ContextDb())
            {
                //Запрос, возвращающий Используемый тип продукции
                var queryTipProdukciiId = from productType in db.ProductTypes
                                          where productType.Id == TipProdukciiId
                                          select productType;
                var TipProdukcii = queryTipProdukciiId.FirstOrDefault();

                //Запрос, возвращающий Используемый тип материала
                var queryTipMaterialaId = from material in db.MaterialTypes
                                          where material.Id == TipMaterialaId
                                          select material;
                var TipMateriala = queryTipMaterialaId.FirstOrDefault();

                //Проверка на корректность данных
                if (TipProdukcii.Id == null ||
                    TipMateriala.Id == null ||
                    NewKolvoProdukcii < 1 ||
                    OldKolvoProdukcii < 1)
                {
                    return -1;
                }

                //Вычисление необходимого количества продукции и Количества материала на ее создание
                int DeltaKolvoProdukcii = OldKolvoProdukcii - NewKolvoProdukcii;
                int KolvoMaterialaNaProdukcyu = (int)Math.Ceiling(DlinaProdukcii * ShirinaProdukcii * TipProdukcii.KoefTipaProdukcii);
                int NeobhodimoeKolvoMateriala = KolvoMaterialaNaProdukcyu * DeltaKolvoProdukcii;
                int BrakMateriala = (int)Math.Ceiling(NeobhodimoeKolvoMateriala * TipMateriala.ProcentBraka);

                //Учет нового брака, который мог произойти при добавлении нового количества материала
                while (BrakMateriala > 1)
                {
                    NeobhodimoeKolvoMateriala += BrakMateriala;
                    int NovyiBrak = (int)Math.Ceiling(BrakMateriala * TipMateriala.ProcentBraka);
                    BrakMateriala = NovyiBrak;
                }
                NeobhodimoeKolvoMateriala++;
                return NeobhodimoeKolvoMateriala;
            }
        }
    }
}
