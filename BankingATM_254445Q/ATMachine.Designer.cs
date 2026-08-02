namespace BankingATM_254445Q
{
    partial class ATMachine
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblID = new System.Windows.Forms.Label();
            this.btnCard = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(9, 428);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(255, 13);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "Done By Goh Jin Quan Marcus (254445Q) Group E3";
            this.lblID.Click += new System.EventHandler(this.lblID_Click);
            // 
            // btnCard
            // 
            this.btnCard.AutoSize = true;
            this.btnCard.BackColor = System.Drawing.Color.Lime;
            this.btnCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCard.Location = new System.Drawing.Point(218, 272);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(46, 26);
            this.btnCard.TabIndex = 1;
            this.btnCard.Text = "Card";
            this.btnCard.UseVisualStyleBackColor = false;
            this.btnCard.Click += new System.EventHandler(this.btnCard_Click);
            // 
            // ATMachine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BankingATM_254445Q.Properties.Resources.POSBATM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(276, 450);
            this.Controls.Add(this.btnCard);
            this.Controls.Add(this.lblID);
            this.Name = "ATMachine";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ATMachine";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.ATMachine_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Button btnCard;
    }
}

