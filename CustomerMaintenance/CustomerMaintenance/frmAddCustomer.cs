
namespace CustomerMaintenance
{
    public partial class frmAddCustomer : Form
    {
        public frmAddCustomer()
        {
            InitializeComponent();
        }

        public Customer customer;

        public Customer GetNewCustomer()
        {
            this.ShowDialog();
            return customer;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg = "";
            msg += Validator.IsPresent(txtFirstName.Text, "First Name");
            msg += Validator.IsPresent(txtLastName.Text, "Last Name");
            msg += Validator.IsPresent(txtEmail.Text, "Email");
            msg += Validator.IsValidEmail(txtEmail.Text, "Email");

            if (msg != "")
            {
                MessageBox.Show(msg, "Entry Error");
            }
            else
            {
                customer = new Customer()
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Email = txtEmail.Text
                };
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}