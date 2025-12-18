using System.Linq;
using System.Windows.Controls;

namespace DemoExamOld
{
    public partial class PartnerSalesPage : Page
    {
        private readonly Frame _frame;
        private readonly int _partnerId;

        public PartnerSalesPage(Frame frame, int partnerId)
        {
            InitializeComponent();
            _frame = frame;
            _partnerId = partnerId;
            LoadSales();
        }

        private void LoadSales()
        {
            using (var db = new Entities())
            {
                SalesGrid.ItemsSource = db.Sales
                    .Where(s => s.PartnerId == _partnerId)
                    .Select(s => new
                    {
                        ProductName = s.Products.Name,
                        Quantity = s.Quantity,
                        SaleDate = s.SaleDate
                    })
                    .ToList();
            }
        }

        private void Back_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _frame.GoBack();
        }
    }
}