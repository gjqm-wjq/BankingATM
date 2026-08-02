using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class frmTransaction : Form
    {
        private bool hasGreetingPlayed = false;

        public frmTransaction()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "Transaction Page";

            this.Load -= frmTransaction_Load;
            this.Load += frmTransaction_Load;

            this.Shown -= frmTransaction_Shown;
            this.Shown += frmTransaction_Shown;
        }

        private void frmTransaction_Load(object sender, EventArgs e)
        {
            string displayName = GetCustomerDisplayName();

            lblMsg.Text =
                "Welcome " + displayName + ".\n\n" +
                "Please select your transaction.";
        }

        private async void frmTransaction_Shown(object sender, EventArgs e)
        {
            if (hasGreetingPlayed)
            {
                return;
            }

            hasGreetingPlayed = true;

            // Delays speech until the transaction page is visible.
            await Task.Delay(700);

            string displayName = GetCustomerDisplayName();

            SpeechManager.Say(
                "Welcome " + displayName +
                ". Please select your transaction."
            );
        }

        private string GetCustomerDisplayName()
        {
            string customerName = GlobalVariables.firstName;
            string gender = GlobalVariables.gender ?? "";

            gender = gender.Trim().ToLower();

            if (gender == "male" || gender == "m")
            {
                return "Mr " + customerName;
            }

            if (gender == "female" || gender == "f")
            {
                return "Ms " + customerName;
            }

            return customerName;
        }

        private void OpenNextPage(Form nextPage)
        {
            nextPage.StartPosition = FormStartPosition.CenterScreen;
            nextPage.TopMost = true;

            nextPage.Show(this);
            this.Hide();
        }

        private void btnBalance_Click(object sender, EventArgs e)
        {
            frmBalance balancePage = new frmBalance();
            OpenNextPage(balancePage);
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            frmDeposit depositPage = new frmDeposit();
            OpenNextPage(depositPage);
        }

        private void btnWithdrawal_Click(object sender, EventArgs e)
        {
            frmWithdrawal withdrawalPage = new frmWithdrawal();
            OpenNextPage(withdrawalPage);
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            btnWithdrawal_Click(sender, e);
        }

        private void btnPinChange_Click(object sender, EventArgs e)
        {
            frmPinChange pinChangePage = new frmPinChange();
            OpenNextPage(pinChangePage);
        }

        private void btnProfileInfo_Click(object sender, EventArgs e)
        {
            frmProfile profilePage = new frmProfile();
            OpenNextPage(profilePage);
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            btnProfileInfo_Click(sender, e);
        }

        private async void btnQuit_Click(object sender, EventArgs e)
        {
            string customerName = GlobalVariables.firstName;

            if (string.IsNullOrWhiteSpace(customerName))
            {
                customerName = "Customer";
            }

            btnQuit.Enabled = false;

            lblMsg.Text =
                customerName +
                ", thank you for banking with POSB.\n\n" +
                "Please remove your ATM card.";

            lblMsg.Refresh();

            // The session is cleared only after the farewell announcement finishes.
            await SpeechManager.SayAndWait(
                customerName +
                ", thank you for banking with P O S B. " +
                "Please remove your ATM card."
            );

            ClearCustomerSession();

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

        private void ClearCustomerSession()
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