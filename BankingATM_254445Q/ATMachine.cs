using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankingATM_254445Q
{
    public partial class ATMachine : Form
    {
        private Timer clockTimer = new Timer();
        private Timer cardFlashTimer = new Timer();

        private Label dateTimeLabel;
        private Button cardButton;

        private bool isCardHidden = false;
        private bool hasWelcomeSpeechPlayed = false;
        private bool isCardClickable = true;

        public ATMachine()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Text = "ATMachine";

            this.Load -= ATMachine_Load;
            this.Load += ATMachine_Load;
        }

        private async void ATMachine_Load(object sender, EventArgs e)
        {
            SetupCardButton();
            SetupIDLabel();
            SetupDateTimeLabel();
            SetupFlashingCard();

            if (hasWelcomeSpeechPlayed == false)
            {
                hasWelcomeSpeechPlayed = true;

                // Delay prevents the speech engine from cutting off the first few words.
                await Task.Delay(800);

                SpeechManager.Say("Hello. Welcome to P O S B Banking. Please insert your card to begin.");
            }
        }

        private void SetupCardButton()
        {
            Control[] found = this.Controls.Find("btnCard", true);

            if (found.Length > 0 && found[0] is Button)
            {
                cardButton = (Button)found[0];

                cardButton.Click -= btnCard_Click;
                cardButton.Click += btnCard_Click;

                cardButton.Visible = true;
                cardButton.Enabled = true;
                cardButton.Text = "Card";
                cardButton.BackColor = Color.LimeGreen;
                cardButton.ForeColor = Color.Black;

                isCardClickable = true;
            }
        }

        private void SetupIDLabel()
        {
            Control[] found = this.Controls.Find("lblID", true);

            if (found.Length > 0)
            {
                found[0].Click -= lblID_Click;
                found[0].Click += lblID_Click;
            }
        }

        private void SetupDateTimeLabel()
        {
            Control[] found = this.Controls.Find("lblDateTime", true);

            if (found.Length > 0 && found[0] is Label)
            {
                dateTimeLabel = (Label)found[0];
            }
            else
            {
                dateTimeLabel = new Label();
                dateTimeLabel.Name = "lblDateTime";
                this.Controls.Add(dateTimeLabel);
            }

            dateTimeLabel.AutoSize = true;
            dateTimeLabel.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            dateTimeLabel.ForeColor = Color.White;
            dateTimeLabel.BackColor = Color.Black;
            dateTimeLabel.Location = new Point(40, 70);
            dateTimeLabel.BringToFront();

            clockTimer.Interval = 1000;
            clockTimer.Tick -= clockTimer_Tick;
            clockTimer.Tick += clockTimer_Tick;
            clockTimer.Start();

            UpdateClock();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            if (dateTimeLabel != null)
            {
                dateTimeLabel.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm:ss tt");
            }
        }

        private void SetupFlashingCard()
        {
            if (cardButton == null)
            {
                return;
            }

            cardFlashTimer.Interval = 700;
            cardFlashTimer.Tick -= cardFlashTimer_Tick;
            cardFlashTimer.Tick += cardFlashTimer_Tick;
            cardFlashTimer.Start();
        }

        private void cardFlashTimer_Tick(object sender, EventArgs e)
        {
            if (cardButton == null)
            {
                return;
            }

            /*
             * The card flashes by disappearing and appearing.
             * When hidden, it cannot be clicked, so users can only proceed
             * when the card is visibly available.
             */
            if (isCardHidden)
            {
                cardButton.Visible = true;
                cardButton.Enabled = true;
                cardButton.Text = "Card";
                cardButton.BackColor = Color.LimeGreen;
                cardButton.ForeColor = Color.Black;
                cardButton.BringToFront();

                isCardClickable = true;
            }
            else
            {
                cardButton.Visible = false;
                isCardClickable = false;
            }

            isCardHidden = !isCardHidden;
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            if (isCardClickable == false)
            {
                return;
            }

            frmLogin login = new frmLogin();
            login.Show(this);
            this.Hide();
        }

        private void lblID_Click(object sender, EventArgs e)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            GuidAttribute attribute = (GuidAttribute)assembly.GetCustomAttributes(typeof(GuidAttribute), true)[0];

            Clipboard.SetText(attribute.Value.ToString());

            MessageBox.Show("Program GUID copied to clipboard.",
                            "GUID Copied",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            SpeechManager.Say("Program GUID copied to clipboard.");
        }
    }
}