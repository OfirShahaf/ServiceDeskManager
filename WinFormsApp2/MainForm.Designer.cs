namespace ServiceDeskManager
{

    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblTitle = new Label();
            btnNewTicket = new Button();
            btnTicketsList = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(477, 41);
            label1.Name = "label1";
            label1.Size = new Size(10, 15);
            label1.TabIndex = 0;
            label1.Text = " ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial Narrow", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(248, 41);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(402, 42);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "מערכת ניהול קריאות שירות";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNewTicket
            // 
            btnNewTicket.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewTicket.Location = new Point(361, 153);
            btnNewTicket.Name = "btnNewTicket";
            btnNewTicket.Size = new Size(220, 55);
            btnNewTicket.TabIndex = 2;
            btnNewTicket.Text = "פתיחת קריאה חדשה";
            btnNewTicket.UseVisualStyleBackColor = true;
            btnNewTicket.Click += btnNewTicket_Click;
            // 
            // btnTicketsList
            // 
            btnTicketsList.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTicketsList.Location = new Point(361, 250);
            btnTicketsList.Name = "btnTicketsList";
            btnTicketsList.Size = new Size(220, 55);
            btnTicketsList.TabIndex = 3;
            btnTicketsList.Text = "רשימת קריאות";
            btnTicketsList.UseVisualStyleBackColor = true;
            btnTicketsList.Click += btnTicketsList_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(361, 350);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(220, 55);
            btnExit.TabIndex = 4;
            btnExit.Text = "יציאה";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(btnExit);
            Controls.Add(btnTicketsList);
            Controls.Add(btnNewTicket);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "מערכת ניהול קריאות שירות";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblTitle;
        private Button btnNewTicket;
        private Button btnTicketsList;
        private Button btnExit;
    }


}
