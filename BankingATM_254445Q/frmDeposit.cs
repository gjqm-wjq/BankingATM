using MySql.Data.MySqlClient;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmDeposit : Form
    {
        private readonly string connString =
            "server=localhost;user id=root;password=YOUR_PASSWORD_HERE;database=abcBANK;sslMode=0;";

        private bool pageSpeechPlayed = false;

        public frmDeposit()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Account Deposit Page";

            this.Load -= frmDeposit_Load;
            this.Load += frmDeposit_Load;

            this.Shown -= frmDeposit_Shown;
            this.Shown += frmDeposit_Shown;

            txtAmt.Enter -= txtAmt_Enter;
            txtAmt.Enter += txtAmt_Enter;

            txtAmt.MouseClick -= txtAmt_MouseClick;
            txtAmt.MouseClick += txtAmt_MouseClick;

            txtAmt.KeyPress -= txtAmt_KeyPress;
            txtAmt.KeyPress += txtAmt_KeyPress;

            txtAmt.TextChanged -= txtAmt_TextChanged;
            txtAmt.TextChanged += txtAmt_TextChanged;
        }

        private void frmDeposit_Load(object sender, EventArgs e)
        {
            SetupDepositPage();
        }

        private async void frmDeposit_Shown(object sender, EventArgs e)
        {
            if (pageSpeechPlayed == true)
            {
                return;
            }

            pageSpeechPlayed = true;

            // Delays speech until the deposit page is visible to the user.
            await Task.Delay(700);

            SpeechManager.Say("Deposit page. Please enter the deposit amount.");
        }

        private void SetupDepositPage()
        {
            txtAmt.Text = "0.00";
            txtAmt.SelectAll();

            decimal balance = GetBalance();

            lblMsg.Text = "Account Deposit\n" +
                          "-------------------------\n\n" +
                          "Current Balance: SGD $ " + balance.ToString("0.00") + "\n\n" +
                          "Please enter the deposit amount.";
        }

        private decimal GetBalance()
        {
            decimal balance = 0;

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
                        balance = Convert.ToDecimal(result);
                    }
                }
            }

            return balance;
        }

        private void txtAmt_Enter(object sender, EventArgs e)
        {
            txtAmt.SelectAll();
        }

        private void txtAmt_MouseClick(object sender, MouseEventArgs e)
        {
            txtAmt.SelectAll();
        }

        private void txtAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb == null)
            {
                return;
            }

            if (tb.Text == "0.00" && !char.IsControl(e.KeyChar))
            {
                tb.Clear();
            }

            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && tb.Text.Contains("."))
            {
                e.Handled = true;
                return;
            }

            string newText = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength)
                                    .Insert(tb.SelectionStart, e.KeyChar.ToString());

            int dotIndex = newText.IndexOf(".");

            if (dotIndex >= 0)
            {
                int decimalPlaces = newText.Length - dotIndex - 1;

                if (decimalPlaces > 2)
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void txtAmt_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb == null)
            {
                return;
            }

            string oldText = tb.Text;
            string newText = "";
            bool hasDot = false;
            int decimalCount = 0;

            /*
             * Cleans pasted input so the amount stays numeric
             * and uses a maximum of two decimal places.
             */
            foreach (char c in oldText)
            {
                if (char.IsDigit(c))
                {
                    if (hasDot)
                    {
                        if (decimalCount < 2)
                        {
                            newText += c;
                            decimalCount++;
                        }
                    }
                    else
                    {
                        newText += c;
                    }
                }
                else if (c == '.' && !hasDot)
                {
                    newText += c;
                    hasDot = true;
                }
            }

            if (oldText != newText)
            {
                int cursor = tb.SelectionStart - 1;

                if (cursor < 0)
                {
                    cursor = 0;
                }

                tb.Text = newText;
                tb.SelectionStart = Math.Min(cursor, tb.Text.Length);
            }
        }

        private bool IsValidMoney(string text, out decimal amount)
        {
            amount = 0;

            if (!decimal.TryParse(text, out amount))
            {
                return false;
            }

            if (amount <= 0)
            {
                return false;
            }

            int dotIndex = text.IndexOf(".");

            if (dotIndex >= 0)
            {
                int decimalPlaces = text.Length - dotIndex - 1;

                if (decimalPlaces > 2)
                {
                    return false;
                }
            }

            return true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            decimal depositAmount;

            if (!IsValidMoney(txtAmt.Text.Trim(), out depositAmount))
            {
                lblMsg.Text = "Invalid deposit amount.\n\nPlease enter a valid amount with maximum 2 decimal places.";

                SpeechManager.Say("Invalid deposit amount. Please enter a valid amount.");

                txtAmt.Text = "0.00";
                txtAmt.Focus();
                txtAmt.SelectAll();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = "UPDATE customers SET casa = casa + @amount WHERE customer_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@amount", depositAmount);
                        cmd.Parameters.AddWithValue("@id", GlobalVariables.customerID);

                        cmd.ExecuteNonQuery();
                    }
                }

                decimal newBalance = GetBalance();
                GlobalVariables.casa = newBalance;

                lblMsg.Text = "Deposit successful.\n\n" +
                              "Updated Balance: SGD $ " + newBalance.ToString("0.00");

                SpeechManager.Say("Deposit successful.");

                txtAmt.Text = "0.00";
                txtAmt.Focus();
                txtAmt.SelectAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Deposit error:\n" + ex.Message,
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                SpeechManager.Say("Deposit failed. Database error.");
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
