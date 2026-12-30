using MySql.Data.MySqlClient;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmPinChange : Form
    {
        private readonly string connectionString =
            "server=localhost;user id=root;password=YOUR_PASSWORD_HERE;database=abcBANK;sslMode=0;";

        private bool hasPageSpeechPlayed = false;

        public frmPinChange()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "PIN Change Page";

            this.Load -= frmPinChange_Load;
            this.Load += frmPinChange_Load;

            this.Shown -= frmPinChange_Shown;
            this.Shown += frmPinChange_Shown;

            txtOldPIN.KeyPress -= Pin_KeyPress;
            txtOldPIN.KeyPress += Pin_KeyPress;

            txtNewPIN1.KeyPress -= Pin_KeyPress;
            txtNewPIN1.KeyPress += Pin_KeyPress;

            txtNewPIN2.KeyPress -= Pin_KeyPress;
            txtNewPIN2.KeyPress += Pin_KeyPress;

            // TextChanged validation also blocks letters pasted into the PIN fields.
            txtOldPIN.TextChanged -= Pin_TextChanged;
            txtOldPIN.TextChanged += Pin_TextChanged;

            txtNewPIN1.TextChanged -= Pin_TextChanged;
            txtNewPIN1.TextChanged += Pin_TextChanged;

            txtNewPIN2.TextChanged -= Pin_TextChanged;
            txtNewPIN2.TextChanged += Pin_TextChanged;
        }

        private void frmPinChange_Load(object sender, EventArgs e)
        {
            SetupPinChangePage();
        }

        private async void frmPinChange_Shown(object sender, EventArgs e)
        {
            if (hasPageSpeechPlayed)
            {
                return;
            }

            hasPageSpeechPlayed = true;

            // Delays speech until the PIN Change page is visible.
            await Task.Delay(700);

            SpeechManager.Say(
                "PIN change page. Please enter your old PIN and new PIN."
            );
        }

        private void SetupPinChangePage()
        {
            lblMsg.Text =
                "PIN Change\n" +
                "-------------------------\n\n" +
                "Please enter old PIN and 2 matching new PINs.";

            txtOldPIN.MaxLength = 6;
            txtNewPIN1.MaxLength = 6;
            txtNewPIN2.MaxLength = 6;

            txtOldPIN.PasswordChar = '*';
            txtNewPIN1.PasswordChar = '*';
            txtNewPIN2.PasswordChar = '*';

            ClearAllPinFields();
        }

        private void Pin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Pin_TextChanged(object sender, EventArgs e)
        {
            TextBox pinTextBox = sender as TextBox;

            if (pinTextBox == null)
            {
                return;
            }

            string originalText = pinTextBox.Text;
            string numericText = "";

            foreach (char character in originalText)
            {
                if (char.IsDigit(character))
                {
                    numericText += character;
                }
            }

            if (originalText != numericText)
            {
                int cursorPosition = pinTextBox.SelectionStart - 1;

                if (cursorPosition < 0)
                {
                    cursorPosition = 0;
                }

                pinTextBox.Text = numericText;
                pinTextBox.SelectionStart =
                    Math.Min(cursorPosition, pinTextBox.Text.Length);
            }
        }

        private bool IsSixDigitPin(string pin)
        {
            if (pin.Length != 6)
            {
                return false;
            }

            foreach (char character in pin)
            {
                if (!char.IsDigit(character))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsProhibitedPin(string pin)
        {
            // These predictable PINs are blocked for customer security.
            return pin == "123456" ||
                   pin == "888888" ||
                   pin == "111111";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string oldPin = txtOldPIN.Text.Trim();
            string newPin = txtNewPIN1.Text.Trim();
            string confirmedNewPin = txtNewPIN2.Text.Trim();

            if (!IsSixDigitPin(oldPin))
            {
                lblMsg.Text =
                    "Old PIN is invalid.\n\n" +
                    "Please enter a 6-digit old PIN.";

                SpeechManager.Say(
                    "Old PIN is invalid. Please enter a six digit old PIN."
                );

                txtOldPIN.Text = "";
                txtOldPIN.Focus();
                return;
            }

            if (!IsSixDigitPin(newPin) ||
                !IsSixDigitPin(confirmedNewPin))
            {
                lblMsg.Text =
                    "New PINs must contain exactly 6 digits.";

                SpeechManager.Say(
                    "New PINs must contain exactly six digits."
                );

                ClearNewPinFields();
                return;
            }

            if (newPin != confirmedNewPin)
            {
                lblMsg.Text =
                    "New PINs do not match.\n\n" +
                    "Please re-enter the new PINs.";

                SpeechManager.Say("New PINs do not match.");

                ClearNewPinFields();
                return;
            }

            if (newPin == oldPin)
            {
                lblMsg.Text =
                    "New PIN cannot be the same as old PIN.\n\n" +
                    "Please choose another PIN.";

                SpeechManager.Say(
                    "New PIN cannot be the same as old PIN."
                );

                ClearNewPinFields();
                return;
            }

            if (IsProhibitedPin(newPin))
            {
                lblMsg.Text =
                    "This new PIN is not allowed.\n\n" +
                    "Please choose a safer PIN.";

                SpeechManager.Say(
                    "This new PIN is not allowed. Please choose a safer PIN."
                );

                ClearNewPinFields();
                return;
            }

            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string checkQuery =
                        @"SELECT COUNT(*)
                          FROM customers
                          WHERE customer_id = @id
                          AND customer_pw = @oldPIN";

                    using (MySqlCommand checkCommand =
                           new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue(
                            "@id",
                            GlobalVariables.customerID
                        );

                        checkCommand.Parameters.AddWithValue(
                            "@oldPIN",
                            oldPin
                        );

                        int matchingCustomerCount =
                            Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (matchingCustomerCount == 0)
                        {
                            lblMsg.Text =
                                "Old PIN is incorrect.\n\n" +
                                "Please re-enter the old PIN.";

                            SpeechManager.Say("Old PIN is incorrect.");

                            txtOldPIN.Text = "";
                            txtOldPIN.Focus();
                            return;
                        }
                    }

                    string updateQuery =
                        @"UPDATE customers
                          SET customer_pw = @newPIN
                          WHERE customer_id = @id";

                    using (MySqlCommand updateCommand =
                           new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue(
                            "@newPIN",
                            newPin
                        );

                        updateCommand.Parameters.AddWithValue(
                            "@id",
                            GlobalVariables.customerID
                        );

                        updateCommand.ExecuteNonQuery();
                    }
                }

                GlobalVariables._pin = newPin;

                lblMsg.Text =
                    "PIN change successful.\n\n" +
                    "Please use your new PIN for next login.";

                SpeechManager.Say(
                    "PIN change successful. " +
                    "Please use your new PIN for next login."
                );

                ClearAllPinFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PIN change error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SpeechManager.Say(
                    "PIN change failed. Database error."
                );
            }
        }

        private void ClearNewPinFields()
        {
            txtNewPIN1.Text = "";
            txtNewPIN2.Text = "";
            txtNewPIN1.Focus();
        }

        private void ClearAllPinFields()
        {
            txtOldPIN.Text = "";
            txtNewPIN1.Text = "";
            txtNewPIN2.Text = "";
            txtOldPIN.Focus();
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
