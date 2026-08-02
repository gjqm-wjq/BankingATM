using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmProfile : Form
    {
        private bool hasPageSpeechPlayed = false;

        public frmProfile()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Customer Profile Page";

            this.Load -= frmProfile_Load;
            this.Load += frmProfile_Load;

            this.Shown -= frmProfile_Shown;
            this.Shown += frmProfile_Shown;
        }

        private void frmProfile_Load(object sender, EventArgs e)
        {
            LoadCustomerProfile(false);
        }

        private async void frmProfile_Shown(object sender, EventArgs e)
        {
            if (hasPageSpeechPlayed)
            {
                return;
            }

            hasPageSpeechPlayed = true;

            // Delays speech until the customer profile page is visible.
            await Task.Delay(700);

            SpeechManager.Say(
                "Customer profile page. Your profile information is displayed."
            );
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadCustomerProfile(true);
        }

        private void btnCASA_Click(object sender, EventArgs e)
        {
            LoadCasaInformation();
        }

        private void LoadCustomerProfile(bool announceResult)
        {
            try
            {
                string query =
                    @"SELECT customer_id, customer_pw, first_name, last_name,
                             gender, casa, email, phone_number, nationality,
                             date_of_birth, inception_date, created_at
                      FROM customers
                      WHERE customer_id = @id";

                DataTable customerTable = DB.Select(
                    query,
                    new MySqlParameter(
                        "@id",
                        GlobalVariables.customerID
                    )
                );

                dataGridView1.DataSource = customerTable;

                if (announceResult)
                {
                    SpeechManager.Say("Customer profile loaded.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Profile loading error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SpeechManager.Say("Profile loading error.");
            }
        }

        private void LoadCasaInformation()
        {
            try
            {
                string query =
                    @"SELECT first_name, last_name, casa
                      FROM customers
                      WHERE customer_id = @id";

                DataTable casaTable = DB.Select(
                    query,
                    new MySqlParameter(
                        "@id",
                        GlobalVariables.customerID
                    )
                );

                dataGridView1.DataSource = casaTable;

                SpeechManager.Say(
                    "CASA balance information loaded."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "CASA loading error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SpeechManager.Say("CASA loading error.");
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
            }

            this.Close();
        }
    }
}