namespace BankingATM_254445Q
{
    partial class frmBankManagement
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
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDBConnect = new System.Windows.Forms.Button();
            this.txtQueryString = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblQueryString = new System.Windows.Forms.Label();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.Location = new System.Drawing.Point(693, 275);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(2);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(79, 25);
            this.btnQuit.TabIndex = 13;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = true;
            // 
            // btnDBConnect
            // 
            this.btnDBConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDBConnect.Location = new System.Drawing.Point(525, 275);
            this.btnDBConnect.Margin = new System.Windows.Forms.Padding(2);
            this.btnDBConnect.Name = "btnDBConnect";
            this.btnDBConnect.Size = new System.Drawing.Size(121, 25);
            this.btnDBConnect.TabIndex = 12;
            this.btnDBConnect.Text = "Connect to DB";
            this.btnDBConnect.UseVisualStyleBackColor = true;
            // 
            // txtQueryString
            // 
            this.txtQueryString.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQueryString.Location = new System.Drawing.Point(109, 251);
            this.txtQueryString.Margin = new System.Windows.Forms.Padding(2);
            this.txtQueryString.Multiline = true;
            this.txtQueryString.Name = "txtQueryString";
            this.txtQueryString.Size = new System.Drawing.Size(398, 48);
            this.txtQueryString.TabIndex = 11;
            this.txtQueryString.Text = "SELECT * FROM customers";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(622, 223);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(67, 16);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "lblStatus";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblQueryString
            // 
            this.lblQueryString.AutoSize = true;
            this.lblQueryString.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQueryString.Location = new System.Drawing.Point(11, 254);
            this.lblQueryString.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQueryString.Name = "lblQueryString";
            this.lblQueryString.Size = new System.Drawing.Size(92, 17);
            this.lblQueryString.TabIndex = 9;
            this.lblQueryString.Text = "Query String:";
            this.lblQueryString.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGreeting
            // 
            this.lblGreeting.AutoSize = true;
            this.lblGreeting.BackColor = System.Drawing.SystemColors.Control;
            this.lblGreeting.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGreeting.ForeColor = System.Drawing.Color.Blue;
            this.lblGreeting.Location = new System.Drawing.Point(105, 223);
            this.lblGreeting.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(97, 20);
            this.lblGreeting.TabIndex = 8;
            this.lblGreeting.Text = "lblGreeting";
            this.lblGreeting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(35, 11);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(719, 198);
            this.dataGridView1.TabIndex = 7;
            // 
            // frmBankManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 313);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDBConnect);
            this.Controls.Add(this.txtQueryString);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblQueryString);
            this.Controls.Add(this.lblGreeting);
            this.Controls.Add(this.dataGridView1);
            this.Name = "frmBankManagement";
            this.Text = "frmBankManagement";
            this.Load += new System.EventHandler(this.frmBankManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDBConnect;
        private System.Windows.Forms.TextBox txtQueryString;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblQueryString;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}