using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DemoExamOld
{
    public partial class PartnerEditPage : Page
    {
        private readonly Frame _frame;
        private readonly int? _partnerId;

        public PartnerEditPage(Frame frame, int? partnerId)
        {
            InitializeComponent();
            _frame = frame;
            _partnerId = partnerId;
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new Entities())
            {
                TypeBox.ItemsSource = db.PartnerTypes.ToList();

                if (_partnerId != null)
                {
                    var partner = db.Partners.First(p => p.Id == _partnerId);

                    NameBox.Text = partner.Name;
                    InnBox.Text = partner.INN;
                    RatingBox.Text = partner.Rating.ToString();
                    AddressBox.Text = partner.LegalAddress;
                    DirectorBox.Text = partner.Director;
                    PhoneBox.Text = partner.Phone;
                    EmailBox.Text = partner.Email;
                    TypeBox.SelectedItem = partner.PartnerTypes;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(InnBox.Text) ||
                TypeBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Заполните обязательные поля:\nНаименование, ИНН и тип партнёра.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(RatingBox.Text, out int rating) || rating < 0)
            {
                MessageBox.Show(
                    "Рейтинг должен быть целым неотрицательным числом.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            using (var db = new Entities())
            {
                Partners partner;

                if (_partnerId == null)
                {
                    partner = new Partners();
                    db.Partners.Add(partner);
                }
                else
                {
                    partner = db.Partners.First(p => p.Id == _partnerId);
                }

                partner.Name = NameBox.Text.Trim();
                partner.INN = InnBox.Text.Trim();
                partner.Rating = rating;
                partner.LegalAddress = AddressBox.Text;
                partner.Director = DirectorBox.Text;
                partner.Phone = PhoneBox.Text;
                partner.Email = EmailBox.Text;
                partner.PartnerTypeId = ((PartnerTypes)TypeBox.SelectedItem).Id;

                try
                {
                    db.SaveChanges();
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "Ошибка сохранения данных. Проверьте корректность введённых значений.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }
            }

            MessageBox.Show(
                "Данные успешно сохранены.",
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            _frame.Navigate(new PartnersPage(_frame));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            _frame.GoBack();
        }
    }
}