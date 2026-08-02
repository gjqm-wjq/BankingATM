namespace BankingATM_254445Q
{
    partial class frmPinChange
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblMsg = new System.Windows.Forms.Label();
            this.OldPinlbl = new System.Windows.Forms.Label();
            this.txtOldPIN = new System.Windows.Forms.TextBox();
            this.NewPinlbl = new System.Windows.Forms.Label();
            this.txtNewPIN1 = new System.Windows.Forms.TextBox();
            this.txtNewPIN2 = new System.Windows.Forms.TextBox();
            this.btnConfrim = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 24);
            this.label1.TabIndex = 37;
            this.label1.Text = "PIN Change Page";
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnReturn.Location = new System.Drawing.Point(11, 209);
            this.btnReturn.Margin = new System.Windows.Forms.Padding(2);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(77, 30);
            this.btnReturn.TabIndex = 4;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // lblMsg
            // 
            this.lblMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.Location = new System.Drawing.Point(9, 41);
            this.lblMsg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(220, 165);
            this.lblMsg.TabIndex = 35;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMsg.Click += new System.EventHandler(this.frmPinChange_Load);
            // 
            // OldPinlbl
            // 
            this.OldPinlbl.AutoSize = true;
            this.OldPinlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OldPinlbl.Location = new System.Drawing.Point(252, 41);
            this.OldPinlbl.Name = "OldPinlbl";
            this.OldPinlbl.Size = new System.Drawing.Size(63, 18);
            this.OldPinlbl.TabIndex = 38;
            this.OldPinlbl.Text = "Old Pin";
            // 
            // txtOldPIN
            // 
            this.txtOldPIN.Location = new System.Drawing.Point(234, 78);
            this.txtOldPIN.Name = "txtOldPIN";
            this.txtOldPIN.Size = new System.Drawing.Size(100, 20);
            this.txtOldPIN.TabIndex = 0;
            // 
            // NewPinlbl
            // 
            this.NewPinlbl.AutoSize = true;
            this.NewPinlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NewPinlbl.Location = new System.Drawing.Point(252, 125);
            this.NewPinlbl.Name = "NewPinlbl";
            this.NewPinlbl.Size = new System.Drawing.Size(70, 18);
            this.NewPinlbl.TabIndex = 40;
            this.NewPinlbl.Text = "New Pin";
            // 
            // txtNewPIN1
            // 
            this.txtNewPIN1.Location = new System.Drawing.Point(234, 146);
            this.txtNewPIN1.Name = "txtNewPIN1";
            this.txtNewPIN1.Size = new System.Drawing.Size(100, 20);
            this.txtNewPIN1.TabIndex = 1;
            // 
            // txtNewPIN2
            // 
            this.txtNewPIN2.Location = new System.Drawing.Point(234, 172);
            this.txtNewPIN2.Name = "txtNewPIN2";
            this.txtNewPIN2.Size = new System.Drawing.Size(100, 20);
            this.txtNewPIN2.TabIndex = 2;
            // 
            // btnConfrim
            // 
            this.btnConfrim.BackColor = System.Drawing.Color.Red;
            this.btnConfrim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfrim.ForeColor = System.Drawing.Color.Black;
            this.btnConfrim.Location = new System.Drawing.Point(252, 209);
            this.btnConfrim.Margin = new System.Windows.Forms.Padding(2);
            this.btnConfrim.Name = "btnConfrim";
            this.btnConfrim.Size = new System.Drawing.Size(77, 30);
            this.btnConfrim.TabIndex = 3;
            this.btnConfrim.Text = "Confrim";
            this.btnConfrim.UseVisualStyleBackColor = false;
            this.btnConfrim.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // frmPinChange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(339, 241);
            this.Controls.Add(this.btnConfrim);
            this.Controls.Add(this.txtNewPIN2);
            this.Controls.Add(this.txtNewPIN1);
            this.Controls.Add(this.NewPinlbl);
            this.Controls.Add(this.txtOldPIN);
            this.Controls.Add(this.OldPinlbl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.lblMsg);
            this.Name = "frmPinChange";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPinChange";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmPinChange_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Label OldPinlbl;
        private System.Windows.Forms.TextBox txtOldPIN;
        private System.Windows.Forms.Label NewPinlbl;
        private System.Windows.Forms.TextBox txtNewPIN1;
        private System.Windows.Forms.TextBox txtNewPIN2;
        private System.Windows.Forms.Button btnConfrim;
    }
}