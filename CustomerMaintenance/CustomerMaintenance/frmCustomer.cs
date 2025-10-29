namespace CustomerMaintenance
{
    public partial class frmCustomer : Form
    {
        public List<Customer> customers = null!;

        public frmCustomer()
        {
            InitializeComponent();
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            customers = CustomerDB.GetCustomers();
            foreach (Customer customer in customers)
            {
                string cust = customer.GetDisplayText();
                lstCustomers.Items.Add(cust);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddCustomer frmAddCustomer = new frmAddCustomer();
            Customer customer = frmAddCustomer.GetNewCustomer();

            if (customer.FirstName != null && customer.LastName != null && customer.Email != null)
            {
                customers.Add(customer);
                CustomerDB.SaveCustomers(customers);

                lstCustomers.Items.Clear();
                foreach (Customer mer in customers)
                {
                    string cust = mer.GetDisplayText();
                    lstCustomers.Items.Add(cust);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            customers.RemoveAt(lstCustomers.SelectedIndex);
            CustomerDB.SaveCustomers(customers);

            lstCustomers.Items.Clear();
            foreach (Customer mer in customers)
            {
                string cust = mer.GetDisplayText();
                lstCustomers.Items.Add(cust);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}