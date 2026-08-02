using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmBankManagement : Form
    {
        private bool hasPageSpeechPlayed = false;
        private string staffName = "";
        private string staffRole = "";

        public frmBankManagement()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Bank Management Page";

            this.Load -= frmBankManagement_Load;
            this.Load += frmBankManagement_Load;

            this.Shown -= frmBankManagement_Shown;
            this.Shown += frmBankManagement_Shown;

            btnDBConnect.Click -= btnDBConnect_Click;
            btnDBConnect.Click += btnDBConnect_Click;

            btnQuit.Click -= btnQuit_Click;
            btnQuit.Click += btnQuit_Click;
        }

        private void frmBankManagement_Load(object sender, EventArgs e)
        {
            SetManagementStaffDetails();
            SetupCustomerGrid();

            txtQueryString.Text =
                "SELECT * FROM customers;";

            ExecuteDatabaseQuery(false);
        }

        private async void frmBankManagement_Shown(
            object sender,
            EventArgs e)
        {
            if (hasPageSpeechPlayed)
            {
                return;
            }

            hasPageSpeechPlayed = true;

            // Delays speech until the management page is visible.
            await Task.Delay(700);

            SpeechManager.Say(
                "Good day " + staffName +
                ". You may proceed with your query."
            );
        }

        private void SetManagementStaffDetails()
        {
            /*
             * Reserved administrative PINs identify authorised bank
             * personnel and determine the role displayed on this page.
             */
            switch (GlobalVariables._pin)
            {
                case "123456":
                    staffName = "Ben";
                    staffRole = "Database Administrator";
                    break;

                case "888888":
                    staffName = "Joyce";
                    staffRole = "Branch Manager";
                    break;

                case "111111":
                    staffName = "John";
                    staffRole = "Finance Director";
                    break;

                default:
                    staffName = "Unknown";
                    staffRole = "Unauthorised User";
                    break;
            }

            GlobalVariables._id = staffName;

            lblStatus.Text = staffRole;

            lblGreeting.Text =
                "Good Day " + staffName +
                "! You may proceed with your query.";
        }

        private void SetupCustomerGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void btnDBConnect_Click(
            object sender,
            EventArgs e)
        {
            ExecuteDatabaseQuery(true);
        }

        private void ExecuteDatabaseQuery(bool announceResult)
        {
            string query = txtQueryString.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show(
                    "Please enter a query before connecting to the database.",
                    "Empty Query Detected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                SpeechManager.Say(
                    "Warning. Query string is empty. Please enter a query."
                );

                txtQueryString.Focus();
                return;
            }

            if (!IsAllowedQuery(query))
            {
                MessageBox.Show(
                    "Only SELECT, INSERT, UPDATE and DELETE commands are allowed.",
                    "Command Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                SpeechManager.Say(
                    "This database command is not allowed."
                );

                return;
            }

            if (query.StartsWith(
                    "DELETE",
                    StringComparison.OrdinalIgnoreCase))
            {
                SpeechManager.Say(
                    "Warning. Delete command detected. " +
                    "Please confirm before proceeding."
                );

                DialogResult confirmation =
                    MessageBox.Show(
                        "Warning! You are about to execute a DELETE command.\n\n" +
                        "This may permanently remove records from the database.\n\n" +
                        "Do you want to continue?",
                        "DELETE Command Detected",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                if (confirmation == DialogResult.No)
                {
                    SpeechManager.Say(
                        "Delete operation cancelled."
                    );

                    MessageBox.Show(
                        "DELETE operation cancelled.",
                        "Cancelled",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }
            }

            try
            {
                /*
                 * SELECT commands return records to the table. INSERT,
                 * UPDATE and DELETE commands modify records in the database.
                 */
                if (query.StartsWith(
                        "SELECT",
                        StringComparison.OrdinalIgnoreCase))
                {
                    DataTable resultTable = DB.Select(query);

                    dataGridView1.DataSource = resultTable;

                    if (announceResult)
                    {
                        SpeechManager.Say(
                            "Database connected successfully. " +
                            "The query result is displayed."
                        );
                    }
                }
                else
                {
                    int rowsAffected = DB.Execute(query);

                    MessageBox.Show(
                        rowsAffected + " row or rows affected.",
                        "Query Executed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    SpeechManager.Say(
                        "Query executed successfully."
                    );

                    LoadAllCustomers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                SpeechManager.Say(
                    "A database error was detected. " +
                    "Please check your query."
                );
            }
        }

        private bool IsAllowedQuery(string query)
        {
            return query.StartsWith(
                       "SELECT",
                       StringComparison.OrdinalIgnoreCase) ||
                   query.StartsWith(
                       "INSERT",
                       StringComparison.OrdinalIgnoreCase) ||
                   query.StartsWith(
                       "UPDATE",
                       StringComparison.OrdinalIgnoreCase) ||
                   query.StartsWith(
                       "DELETE",
                       StringComparison.OrdinalIgnoreCase);
        }

        private void LoadAllCustomers()
        {
            try
            {
                dataGridView1.DataSource =
                    DB.Select("SELECT * FROM customers;");
            }
            catch
            {
                // A refresh failure does not cancel a completed query.
            }
        }

        private async void btnQuit_Click(
            object sender,
            EventArgs e)
        {
            btnQuit.Enabled = false;
            btnDBConnect.Enabled = false;

            lblGreeting.Text =
                "Thank you for using the Bank Management System.";

            lblGreeting.Refresh();

            // The management session is cleared after the farewell finishes.
            await SpeechManager.SayAndWait(
                staffName +
                ", thank you for using the Bank Management System."
            );

            ClearManagementSession();

            if (this.Owner is frmLogin loginPage)
            {
                loginPage.ResetLoginPage();
                loginPage.Show();
            }
            else if (this.Owner != null)
            {
                this.Owner.Show();
            }

            this.Close();
        }

        private void ClearManagementSession()
        {
            GlobalVariables.customerID = 0;
            GlobalVariables._id = "";
            GlobalVariables._pin = "";
            GlobalVariables.firstName = "";
            GlobalVariables.lastName = "";
            GlobalVariables.gender = "";
            GlobalVariables.casa = 0;
            GlobalVariables.dateOfBirth = DateTime.MinValue;
        }
    }
}