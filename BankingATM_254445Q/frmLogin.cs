using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmLogin : Form
    {
        private int wrongPinCount = 0;
        private bool isLoginLocked = false;
        private bool hasLoginPromptPlayed = false;

        public frmLogin()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Login Page";

            this.Load -= frmLogin_Load;
            this.Load += frmLogin_Load;

            this.Shown -= frmLogin_Shown;
            this.Shown += frmLogin_Shown;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtPIN.MaxLength = 6;
            txtPIN.PasswordChar = '*';

            txtPIN.KeyPress -= txtPIN_KeyPress;
            txtPIN.KeyPress += txtPIN_KeyPress;

            ResetLoginPage();
        }

        private void frmLogin_Shown(object sender, EventArgs e)
        {
            if (hasLoginPromptPlayed)
            {
                return;
            }

            hasLoginPromptPlayed = true;

            SpeechManager.Say(
                "Please enter your six digit PIN."
            );
        }

        public void ResetLoginPage()
        {
            isLoginLocked = false;

            lblMsg.Text = "Please enter your 6 digit PIN";

            txtPIN.Text = "";
            txtPIN.Enabled = true;
            txtPIN.Focus();

            Control confirmButton = GetConfirmButton();

            if (confirmButton != null)
            {
                confirmButton.Enabled = true;
                confirmButton.BackColor =
                    System.Drawing.Color.Red;

                confirmButton.ForeColor =
                    System.Drawing.Color.White;
            }
        }

        private void txtPIN_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private async void btnConfrim_Click(
            object sender,
            EventArgs e)
        {
            await CheckLogin();
        }

        private async Task CheckLogin()
        {
            if (isLoginLocked)
            {
                return;
            }

            string pin = txtPIN.Text.Trim();

            if (string.IsNullOrWhiteSpace(pin))
            {
                lblMsg.Text = "Please enter PIN.";

                SpeechManager.Say(
                    "Please enter PIN."
                );

                txtPIN.Focus();
                return;
            }

            if (pin.Length != 6)
            {
                lblMsg.Text = "PIN must be 6 digits.";

                SpeechManager.Say(
                    "PIN must be six digits."
                );

                ResetPinInput();
                return;
            }

            /*
             * Administrative PINs are checked before customer PINs
             * because customers are prohibited from using these numbers.
             */
            if (IsManagementPin(pin))
            {
                await OpenBankManagementPage(pin);
                return;
            }

            try
            {
                string sql =
                    @"SELECT customer_id, customer_pw, first_name,
                             last_name, gender, casa, date_of_birth
                      FROM customers
                      WHERE customer_pw = @pin
                      LIMIT 1";

                DataTable customerTable = DB.Select(
                    sql,
                    new MySqlParameter("@pin", pin)
                );

                if (customerTable.Rows.Count > 0)
                {
                    LoadCustomerSession(
                        customerTable.Rows[0]
                    );

                    wrongPinCount = 0;
                    isLoginLocked = true;

                    DisableLoginControls();
                    SpeechManager.StopAll();

                    if (IsCustomerBirthday())
                    {
                        string customerName =
                            GlobalVariables.firstName;

                        lblMsg.Text =
                            "Happy Birthday, " +
                            customerName +
                            "!";

                        lblMsg.Refresh();

                        await SpeechManager.SayAndWait(
                            "Happy Birthday " +
                            customerName +
                            "."
                        );

                        await Task.Run(() =>
                            SpeechManager.PlayBirthdaySong(
                                CancellationToken.None
                            )
                        );
                    }

                    lblMsg.Text = "Login successful!";
                    lblMsg.Refresh();

                    await SpeechManager.SayAndWait(
                        "Login successful."
                    );

                    await Task.Delay(500);

                    frmTransaction transactionPage =
                        new frmTransaction();

                    transactionPage.Show(this);

                    this.Hide();
                    txtPIN.Text = "";
                }
                else
                {
                    wrongPinCount++;
                    ResetPinInput();

                    /*
                     * The third and fourth incorrect attempts temporarily
                     * lock login. The fifth attempt closes the ATM.
                     */
                    if (wrongPinCount <= 2)
                    {
                        int attemptsBeforeLock =
                            3 - wrongPinCount;

                        lblMsg.Text =
                            "PIN is incorrect!\n\n" +
                            "Wrong attempt " +
                            wrongPinCount +
                            " of 5.\n" +
                            "Login will be disabled after " +
                            attemptsBeforeLock +
                            " more wrong attempt(s).";

                        SpeechManager.Say(
                            "PIN is incorrect. Please try again."
                        );
                    }
                    else if (wrongPinCount == 3)
                    {
                        lblMsg.Text =
                            "PIN is incorrect!\n\n" +
                            "Wrong attempt 3 of 5.";

                        SpeechManager.Say(
                            "PIN is incorrect. " +
                            "Login will be disabled for ten seconds."
                        );

                        await LockLoginForTenSeconds(
                            "Too many wrong PIN attempts.\n\n" +
                            "Login disabled for 10 seconds."
                        );
                    }
                    else if (wrongPinCount == 4)
                    {
                        lblMsg.Text =
                            "PIN is incorrect!\n\n" +
                            "Wrong attempt 4 of 5.";

                        SpeechManager.Say(
                            "PIN is incorrect again. " +
                            "Login will be disabled for ten seconds."
                        );

                        await LockLoginForTenSeconds(
                            "Warning! Wrong attempt 4 of 5.\n\n" +
                            "Login disabled for 10 seconds."
                        );
                    }
                    else
                    {
                        lblMsg.Text =
                            "Wrong PIN entered 5 times.\n\n" +
                            "For security, the ATM will now close.";

                        DisableLoginControls();

                        await SpeechManager.SayAndWait(
                            "Wrong PIN entered five times. " +
                            "For security, the ATM will now close."
                        );

                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text =
                    "Database connection failed.";

                MessageBox.Show(
                    "Database error:\n" + ex.Message,
                    "MySQL Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SpeechManager.Say(
                    "Database connection failed."
                );
            }
        }

        private bool IsManagementPin(string pin)
        {
            return pin == "123456" ||
                   pin == "888888" ||
                   pin == "111111";
        }

        private string GetManagementName(string pin)
        {
            switch (pin)
            {
                case "123456":
                    return "Ben";

                case "888888":
                    return "Joyce";

                case "111111":
                    return "John";

                default:
                    return "Unknown";
            }
        }

        private async Task OpenBankManagementPage(
            string pin)
        {
            wrongPinCount = 0;
            isLoginLocked = true;

            DisableLoginControls();
            ClearCustomerSession();

            GlobalVariables._pin = pin;
            GlobalVariables._id =
                GetManagementName(pin);

            lblMsg.Text =
                "Bank management access granted.";

            lblMsg.Refresh();

            await SpeechManager.SayAndWait(
                "Bank management access granted."
            );

            await Task.Delay(500);

            frmBankManagement managementPage =
                new frmBankManagement();

            managementPage.Show(this);

            this.Hide();
            txtPIN.Text = "";
        }

        private void LoadCustomerSession(
            DataRow customerRow)
        {
            GlobalVariables.customerID =
                Convert.ToInt32(
                    customerRow["customer_id"]
                );

            GlobalVariables._pin =
                customerRow["customer_pw"].ToString();

            GlobalVariables._id =
                customerRow["first_name"].ToString();

            GlobalVariables.firstName =
                customerRow["first_name"].ToString();

            GlobalVariables.lastName =
                customerRow["last_name"].ToString();

            GlobalVariables.gender =
                customerRow["gender"].ToString();

            GlobalVariables.casa =
                Convert.ToDecimal(
                    customerRow["casa"]
                );

            if (customerRow["date_of_birth"] != DBNull.Value)
            {
                GlobalVariables.dateOfBirth =
                    Convert.ToDateTime(
                        customerRow["date_of_birth"]
                    );
            }
            else
            {
                GlobalVariables.dateOfBirth =
                    DateTime.MinValue;
            }
        }

        private bool IsCustomerBirthday()
        {
            DateTime dateOfBirth =
                GlobalVariables.dateOfBirth;

            return dateOfBirth != DateTime.MinValue &&
                   dateOfBirth.Month == DateTime.Today.Month &&
                   dateOfBirth.Day == DateTime.Today.Day;
        }

        private void ResetPinInput()
        {
            txtPIN.Text = "";
            txtPIN.Focus();
        }

        private async Task LockLoginForTenSeconds(
            string lockMessage)
        {
            isLoginLocked = true;

            Control confirmButton =
                GetConfirmButton();

            txtPIN.Enabled = false;

            if (confirmButton != null)
            {
                confirmButton.Enabled = false;
                confirmButton.BackColor =
                    System.Drawing.Color.Black;
                confirmButton.ForeColor =
                    System.Drawing.Color.White;
            }

            for (int secondsRemaining = 10;
                 secondsRemaining >= 1;
                 secondsRemaining--)
            {
                lblMsg.Text =
                    lockMessage +
                    "\n\nPlease try again in " +
                    secondsRemaining +
                    " seconds.";

                await Task.Delay(1000);
            }

            isLoginLocked = false;

            txtPIN.Enabled = true;
            ResetPinInput();

            if (confirmButton != null)
            {
                confirmButton.Enabled = true;
                confirmButton.BackColor =
                    System.Drawing.Color.Red;
                confirmButton.ForeColor =
                    System.Drawing.Color.White;
            }

            lblMsg.Text =
                "You may try again now.\n\n" +
                "Please enter PIN.";

            SpeechManager.Say(
                "You may try again now."
            );
        }

        private void DisableLoginControls()
        {
            txtPIN.Enabled = false;

            Control confirmButton =
                GetConfirmButton();

            if (confirmButton != null)
            {
                confirmButton.Enabled = false;
                confirmButton.BackColor =
                    System.Drawing.Color.Black;
                confirmButton.ForeColor =
                    System.Drawing.Color.White;
            }
        }

        private Control GetConfirmButton()
        {
            Control[] misspelledName =
                this.Controls.Find(
                    "btnConfrim",
                    true
                );

            if (misspelledName.Length > 0)
            {
                return misspelledName[0];
            }

            Control[] correctName =
                this.Controls.Find(
                    "btnConfirm",
                    true
                );

            if (correctName.Length > 0)
            {
                return correctName[0];
            }

            return null;
        }

        private void btnExit_Click(
            object sender,
            EventArgs e)
        {
            ClearCustomerSession();

            if (this.Owner != null)
            {
                this.Owner.Show();
            }

            this.Close();
        }

        private void ClearCustomerSession()
        {
            GlobalVariables.customerID = 0;
            GlobalVariables._id = "";
            GlobalVariables._pin = "";
            GlobalVariables.firstName = "";
            GlobalVariables.lastName = "";
            GlobalVariables.gender = "";
            GlobalVariables.casa = 0;
            GlobalVariables.dateOfBirth =
                DateTime.MinValue;
        }
    }
}