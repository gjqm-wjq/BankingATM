using MySql.Data.MySqlClient;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmWithdrawal : Form
    {
        private readonly string connectionString =
            "server=localhost;user id=root;password=YOUR_PASSWORD_HERE;database=abcBANK;sslMode=0;";

        private bool hasPageSpeechPlayed = false;

        public frmWithdrawal()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Account Withdrawal Page";

            this.Load -= frmWithdrawal_Load;
            this.Load += frmWithdrawal_Load;

            this.Shown -= frmWithdrawal_Shown;
            this.Shown += frmWithdrawal_Shown;

            txtAmt.Enter -= txtAmt_Enter;
            txtAmt.Enter += txtAmt_Enter;

            txtAmt.MouseClick -= txtAmt_MouseClick;
            txtAmt.MouseClick += txtAmt_MouseClick;

            txtAmt.KeyPress -= txtAmt_KeyPress;
            txtAmt.KeyPress += txtAmt_KeyPress;

            txtAmt.TextChanged -= txtAmt_TextChanged;
            txtAmt.TextChanged += txtAmt_TextChanged;
        }

        private void frmWithdrawal_Load(object sender, EventArgs e)
        {
            SetupWithdrawalPage();
        }

        private async void frmWithdrawal_Shown(object sender, EventArgs e)
        {
            if (hasPageSpeechPlayed)
            {
                return;
            }

            hasPageSpeechPlayed = true;

            // Delays speech until the withdrawal page is visible.
            await Task.Delay(700);

            SpeechManager.Say(
                "Withdrawal page. Please enter the withdrawal amount."
            );
        }

        private void SetupWithdrawalPage()
        {
            ResetAmountInput();

            decimal balance = GetBalance();

            lblMsg.Text =
                "Account Withdrawal\n" +
                "-------------------------\n\n" +
                "Current Balance: SGD $ " +
                balance.ToString("0.00") +
                "\n\nPlease enter the withdrawal amount.";
        }

        private decimal GetBalance()
        {
            decimal balance = 0;

            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    "SELECT casa " +
                    "FROM customers " +
                    "WHERE customer_id = @id";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@id",
                        GlobalVariables.customerID
                    );

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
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
            TextBox amountTextBox = sender as TextBox;

            if (amountTextBox == null)
            {
                return;
            }

            if (amountTextBox.Text == "0.00" &&
                !char.IsControl(e.KeyChar))
            {
                amountTextBox.Clear();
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

            if (e.KeyChar == '.' && amountTextBox.Text.Contains("."))
            {
                e.Handled = true;
                return;
            }

            string proposedText =
                amountTextBox.Text
                    .Remove(
                        amountTextBox.SelectionStart,
                        amountTextBox.SelectionLength
                    )
                    .Insert(
                        amountTextBox.SelectionStart,
                        e.KeyChar.ToString()
                    );

            int decimalPointIndex = proposedText.IndexOf(".");

            if (decimalPointIndex >= 0)
            {
                int decimalPlaces =
                    proposedText.Length - decimalPointIndex - 1;

                if (decimalPlaces > 2)
                {
                    e.Handled = true;
                }
            }
        }

        private void txtAmt_TextChanged(object sender, EventArgs e)
        {
            TextBox amountTextBox = sender as TextBox;

            if (amountTextBox == null)
            {
                return;
            }

            string originalText = amountTextBox.Text;
            string cleanedText = "";

            bool containsDecimalPoint = false;
            int decimalCount = 0;

            /*
             * Cleans pasted input so the amount remains numeric
             * and contains no more than two decimal places.
             */
            foreach (char character in originalText)
            {
                if (char.IsDigit(character))
                {
                    if (containsDecimalPoint)
                    {
                        if (decimalCount < 2)
                        {
                            cleanedText += character;
                            decimalCount++;
                        }
                    }
                    else
                    {
                        cleanedText += character;
                    }
                }
                else if (character == '.' &&
                         !containsDecimalPoint)
                {
                    cleanedText += character;
                    containsDecimalPoint = true;
                }
            }

            if (originalText != cleanedText)
            {
                int cursorPosition =
                    amountTextBox.SelectionStart - 1;

                if (cursorPosition < 0)
                {
                    cursorPosition = 0;
                }

                amountTextBox.Text = cleanedText;
                amountTextBox.SelectionStart =
                    Math.Min(
                        cursorPosition,
                        amountTextBox.Text.Length
                    );
            }
        }

        private bool IsValidMoney(
            string text,
            out decimal amount)
        {
            amount = 0;

            if (!decimal.TryParse(text, out amount) ||
                amount <= 0)
            {
                return false;
            }

            int decimalPointIndex = text.IndexOf(".");

            if (decimalPointIndex >= 0)
            {
                int decimalPlaces =
                    text.Length - decimalPointIndex - 1;

                if (decimalPlaces > 2)
                {
                    return false;
                }
            }

            return true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            decimal withdrawalAmount;

            if (!IsValidMoney(
                    txtAmt.Text.Trim(),
                    out withdrawalAmount))
            {
                lblMsg.Text =
                    "Invalid withdrawal amount.\n\n" +
                    "Please enter a valid amount with " +
                    "maximum 2 decimal places.";

                SpeechManager.Say(
                    "Invalid withdrawal amount. " +
                    "Please enter a valid amount."
                );

                ResetAmountInput();
                return;
            }

            try
            {
                decimal currentBalance = GetBalance();

                if (withdrawalAmount > currentBalance)
                {
                    lblMsg.Text =
                        "Withdrawal not successful.\n\n" +
                        "Your account does not have the requested " +
                        "withdrawal amount.\n\n" +
                        "Balance remains: SGD $ " +
                        currentBalance.ToString("0.00");

                    SpeechManager.Say(
                        "Withdrawal not successful. " +
                        "Insufficient balance."
                    );

                    ResetAmountInput();
                    return;
                }

                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        @"UPDATE customers
                          SET casa = casa - @amount
                          WHERE customer_id = @id";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@amount",
                            withdrawalAmount
                        );

                        command.Parameters.AddWithValue(
                            "@id",
                            GlobalVariables.customerID
                        );

                        command.ExecuteNonQuery();
                    }
                }

                decimal newBalance = GetBalance();
                GlobalVariables.casa = newBalance;

                lblMsg.Text =
                    "Withdrawal successful.\n\n" +
                    "Updated Balance: SGD $ " +
                    newBalance.ToString("0.00");

                SpeechManager.Say("Withdrawal successful.");

                ResetAmountInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Withdrawal error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SpeechManager.Say(
                    "Withdrawal failed. Database error."
                );
            }
        }

        private void ResetAmountInput()
        {
            txtAmt.Text = "0.00";
            txtAmt.Focus();
            txtAmt.SelectAll();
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
