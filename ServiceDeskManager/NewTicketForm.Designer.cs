namespace ServiceDeskManager
{
    partial class NewTicketForm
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
            lblFormTitle = new Label();
            lblRequesterName = new Label();
            txtRequesterName = new TextBox();
            lblDepartment = new Label();
            cmbDepartment = new ComboBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblTicketTitle = new Label();
            txtTicketTitle = new TextBox();
            lblPriority = new Label();
            cmbPriority = new ComboBox();
            lblAssignedTo = new Label();
            cmbAssignedTo = new ComboBox();
            lblCreatedDate = new Label();
            dtpCreatedDate = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Arial Narrow", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.Location = new Point(296, 9);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(332, 37);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "פתיחת קריאת שירות חדשה";
            // 
            // lblRequesterName
            // 
            lblRequesterName.AutoSize = true;
            lblRequesterName.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRequesterName.Location = new Point(35, 86);
            lblRequesterName.Name = "lblRequesterName";
            lblRequesterName.Size = new Size(68, 20);
            lblRequesterName.TabIndex = 1;
            lblRequesterName.Text = "שם הפונה:";
            // 
            // txtRequesterName
            // 
            txtRequesterName.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRequesterName.Location = new Point(136, 80);
            txtRequesterName.Name = "txtRequesterName";
            txtRequesterName.Size = new Size(216, 26);
            txtRequesterName.TabIndex = 2;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepartment.Location = new Point(35, 163);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(52, 20);
            lblDepartment.TabIndex = 3;
            lblDepartment.Text = "מחלקה:";
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(136, 160);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(216, 28);
            cmbDepartment.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(35, 250);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(59, 20);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "קטגוריה:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(136, 242);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(216, 28);
            cmbCategory.TabIndex = 6;
            // 
            // lblTicketTitle
            // 
            lblTicketTitle.AutoSize = true;
            lblTicketTitle.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketTitle.Location = new Point(35, 327);
            lblTicketTitle.Name = "lblTicketTitle";
            lblTicketTitle.Size = new Size(96, 20);
            lblTicketTitle.TabIndex = 7;
            lblTicketTitle.Text = "כותרת הקריאה:";
            // 
            // txtTicketTitle
            // 
            txtTicketTitle.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTicketTitle.Location = new Point(136, 321);
            txtTicketTitle.Name = "txtTicketTitle";
            txtTicketTitle.Size = new Size(216, 26);
            txtTicketTitle.TabIndex = 8;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriority.Location = new Point(510, 86);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(79, 20);
            lblPriority.TabIndex = 9;
            lblPriority.Text = "רמת דחיפות:";
            // 
            // cmbPriority
            // 
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(622, 83);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(216, 28);
            cmbPriority.TabIndex = 10;
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedTo.Location = new Point(510, 168);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(85, 20);
            lblAssignedTo.TabIndex = 11;
            lblAssignedTo.Text = "אחראי טיפול:";
            // 
            // cmbAssignedTo
            // 
            cmbAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAssignedTo.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbAssignedTo.FormattingEnabled = true;
            cmbAssignedTo.Location = new Point(622, 160);
            cmbAssignedTo.Name = "cmbAssignedTo";
            cmbAssignedTo.Size = new Size(216, 28);
            cmbAssignedTo.TabIndex = 12;
            // 
            // lblCreatedDate
            // 
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreatedDate.Location = new Point(510, 250);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.Size = new Size(89, 20);
            lblCreatedDate.TabIndex = 13;
            lblCreatedDate.Text = "תאריך פתיחה:";
            // 
            // dtpCreatedDate
            // 
            dtpCreatedDate.Format = DateTimePickerFormat.Short;
            dtpCreatedDate.Location = new Point(622, 247);
            dtpCreatedDate.Name = "dtpCreatedDate";
            dtpCreatedDate.Size = new Size(216, 23);
            dtpCreatedDate.TabIndex = 14;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(510, 327);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(53, 20);
            lblStatus.TabIndex = 15;
            lblStatus.Text = "סטטוס:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(622, 319);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(216, 28);
            cmbStatus.TabIndex = 16;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(35, 411);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(89, 20);
            lblDescription.TabIndex = 17;
            lblDescription.Text = "תיאור התקלה:";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(136, 411);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(702, 102);
            txtDescription.TabIndex = 18;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(136, 551);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 30);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "ביטול";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(743, 551);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(95, 30);
            btnSave.TabIndex = 20;
            btnSave.Text = "שמור";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(439, 551);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 30);
            btnClear.TabIndex = 21;
            btnClear.Text = "נקה";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // NewTicketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 611);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtpCreatedDate);
            Controls.Add(lblCreatedDate);
            Controls.Add(cmbAssignedTo);
            Controls.Add(lblAssignedTo);
            Controls.Add(cmbPriority);
            Controls.Add(lblPriority);
            Controls.Add(txtTicketTitle);
            Controls.Add(lblTicketTitle);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(cmbDepartment);
            Controls.Add(lblDepartment);
            Controls.Add(txtRequesterName);
            Controls.Add(lblRequesterName);
            Controls.Add(lblFormTitle);
            Name = "NewTicketForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "פתיחת קריאה חדשה";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFormTitle;
        private Label lblRequesterName;
        private TextBox txtRequesterName;
        private Label lblDepartment;
        private ComboBox cmbDepartment;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblTicketTitle;
        private TextBox txtTicketTitle;
        private Label lblPriority;
        private ComboBox cmbPriority;
        private Label lblAssignedTo;
        private ComboBox cmbAssignedTo;
        private Label lblCreatedDate;
        private DateTimePicker dtpCreatedDate;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnCancel;
        private Button btnSave;
        private Button btnClear;
    }
}