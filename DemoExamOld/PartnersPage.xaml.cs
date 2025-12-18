using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;

namespace DemoExamOld
{
    public partial class PartnersPage : Page
    {
        private readonly Frame _frame;

        public PartnersPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            LoadPartners();
        }

        private void LoadPartners()
        {
            using (var db = new Entities())
            {
                var partnersData = db.Partners
                    .Select(p => new
                    {
                        Partner = p,
                        Header = p.PartnerTypes.Name + " | " + p.Name,
                        Director = p.Director,
                        Phone = p.Phone,
                        Rating = "Рейтинг: " + p.Rating,
                        TotalSales = p.Sales.Sum(s => (int?)s.Quantity) ?? 0
                    })
                    .ToList();

                PartnersList.ItemsSource = partnersData
                    .Select(p => new
                    {
                        p.Partner,
                        p.Header,
                        p.Director,
                        Phone = FormatPhone(p.Phone),
                        p.Rating,
                        Discount = CalculateDiscount(p.TotalSales)
                    })
                    .ToList();
            }
        }

        private string FormatPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return string.Empty;
            }

            if (phone.StartsWith("+7"))
            {
                return phone;
            }

            return "+7 " + phone;
        }

        private string CalculateDiscount(int totalSales)
        {
            if (totalSales < 10000) return "0%";
            if (totalSales < 50000) return "5%";
            if (totalSales < 300000) return "10%";
            return "15%";
        }

        private void AddPartner_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _frame.Navigate(new PartnerEditPage(_frame, null));
        }

        private void Partner_Click(object sender, MouseButtonEventArgs e)
        {
            var partner = ((dynamic)((Grid)sender).DataContext).Partner;
            _frame.Navigate(new PartnerEditPage(_frame, partner.Id));
        }

        private void History_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var partner = ((dynamic)((Button)sender).DataContext).Partner;
            _frame.Navigate(new PartnerSalesPage(_frame, partner.Id));
        }
    }
}
