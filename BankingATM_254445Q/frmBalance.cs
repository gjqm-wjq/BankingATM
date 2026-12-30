using MySql.Data.MySqlClient;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmBalance : Form
    {
        private readonly string connString =
            "server=localhost;user id=root;password=YOUR_PASSWORD_HERE;database=abcBANK;sslMode=0;";

        private bool pageSpeechPlayed = false;
        private string balanceSpeechMessage = "Your account balance is displayed.";

        public frmBalance()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Account Balance Page";

            this.Load -= frmBalance_Load;
            this.Load += frmBalance_Load;

            this.Shown -= frmBalance_Shown;
            this.Shown += frmBalance_Shown;
        }

        private void frmBalance_Load(object sender, EventArgs e)
        {
            LoadBalance();
        }

        private async void frmBalance_Shown(object sender, EventArgs e)
        {
            if (pageSpeechPlayed == true)
            {
                return;
            }

            pageSpeechPlayed = true;

            // Speech is delayed until the form is visible to the user.
            await Task.Delay(700);

            SpeechManager.Say(balanceSpeechMessage);
        }

        private void LoadBalance()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT casa FROM customers WHERE customer_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", GlobalVariables.customerID);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            decimal balance = Convert.ToDecimal(result);

                            GlobalVariables.casa = balance;

                            lblMsg.Text = "Account Balance\n" +
                                          "-------------------------\n\n" +
                                          "SGD $: " + balance.ToString("0.00");

                            balanceSpeechMessage = "Balance page. Your account balance is displayed.";
                        }
                        else
                        {
                            lblMsg.Text = "No account balance found.";

                            balanceSpeechMessage = "No account balance found.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error loading balance.";

                MessageBox.Show("Error loading balance:\n" + ex.Message,
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                balanceSpeechMessage = "Error loading balance.";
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
