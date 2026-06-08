namespace ServiceDeskManager
{
    partial class EditTicketForm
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
            btnClear = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            txtDescription = new TextBox();
            lblDescription = new Label();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            dtpCreatedDate = new DateTimePicker();
            lblCreatedDate = new Label();
            cmbAssignedTo = new ComboBox();
            lblAssignedTo = new Label();
            cmbPriority = new ComboBox();
            lblPriority = new Label();
            txtTicketTitle = new TextBox();
            lblTicketTitle = new Label();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            cmbDepartment = new ComboBox();
            lblDepartment = new Label();
            txtRequesterName = new TextBox();
            lblRequesterName = new Label();
            SuspendLayout();
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Arial Narrow", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.Location = new Point(350, 14);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(251, 37);
            lblFormTitle.TabIndex = 1;
            lblFormTitle.Text = "עריכת קריאת שירות";
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(437, 526);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 30);
            btnClear.TabIndex = 42;
            btnClear.Text = "נקה";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(767, 526);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(95, 30);
            btnSave.TabIndex = 41;
            btnSave.Text = "שמור";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSaveChanges_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(161, 526);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 30);
            btnCancel.TabIndex = 40;
            btnCancel.Text = "ביטול";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(161, 374);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.RightToLeft = RightToLeft.Yes;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(702, 102);
            txtDescription.TabIndex = 39;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(58, 374);
            lblDescription.Name = "lblDescription";
            lblDescription.RightToLeft = RightToLeft.Yes;
            lblDescription.Size = new Size(88, 20);
            lblDescription.TabIndex = 38;
            lblDescription.Text = "תיאור התקלה:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(646, 308);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.RightToLeft = RightToLeft.Yes;
            cmbStatus.Size = new Size(216, 28);
            cmbStatus.TabIndex = 37;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(521, 311);
            lblStatus.Name = "lblStatus";
            lblStatus.RightToLeft = RightToLeft.Yes;
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 36;
            lblStatus.Text = "סטטוס:";
            // 
            // dtpCreatedDate
            // 
            dtpCreatedDate.Format = DateTimePickerFormat.Short;
            dtpCreatedDate.Location = new Point(646, 237);
            dtpCreatedDate.Name = "dtpCreatedDate";
            dtpCreatedDate.RightToLeft = RightToLeft.Yes;
            dtpCreatedDate.Size = new Size(216, 23);
            dtpCreatedDate.TabIndex = 35;
            // 
            // lblCreatedDate
            // 
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreatedDate.Location = new Point(521, 239);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.RightToLeft = RightToLeft.Yes;
            lblCreatedDate.Size = new Size(88, 20);
            lblCreatedDate.TabIndex = 34;
            lblCreatedDate.Text = "תאריך פתיחה:";
            // 
            // cmbAssignedTo
            // 
            cmbAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAssignedTo.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbAssignedTo.FormattingEnabled = true;
            cmbAssignedTo.Location = new Point(646, 165);
            cmbAssignedTo.Name = "cmbAssignedTo";
            cmbAssignedTo.RightToLeft = RightToLeft.Yes;
            cmbAssignedTo.Size = new Size(216, 28);
            cmbAssignedTo.TabIndex = 33;
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedTo.Location = new Point(521, 168);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.RightToLeft = RightToLeft.Yes;
            lblAssignedTo.Size = new Size(84, 20);
            lblAssignedTo.TabIndex = 32;
            lblAssignedTo.Text = "אחראי טיפול:";
            // 
            // cmbPriority
            // 
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(646, 88);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.RightToLeft = RightToLeft.Yes;
            cmbPriority.Size = new Size(216, 28);
            cmbPriority.TabIndex = 31;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriority.Location = new Point(521, 93);
            lblPriority.Name = "lblPriority";
            lblPriority.RightToLeft = RightToLeft.Yes;
            lblPriority.Size = new Size(78, 20);
            lblPriority.TabIndex = 30;
            lblPriority.Text = "רמת דחיפות:";
            // 
            // txtTicketTitle
            // 
            txtTicketTitle.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTicketTitle.Location = new Point(161, 311);
            txtTicketTitle.Name = "txtTicketTitle";
            txtTicketTitle.Size = new Size(216, 26);
            txtTicketTitle.TabIndex = 29;
            // 
            // lblTicketTitle
            // 
            lblTicketTitle.AutoSize = true;
            lblTicketTitle.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketTitle.Location = new Point(58, 311);
            lblTicketTitle.Name = "lblTicketTitle";
            lblTicketTitle.RightToLeft = RightToLeft.Yes;
            lblTicketTitle.Size = new Size(95, 20);
            lblTicketTitle.TabIndex = 28;
            lblTicketTitle.Text = "כותרת הקריאה:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(161, 236);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.RightToLeft = RightToLeft.Yes;
            cmbCategory.Size = new Size(216, 28);
            cmbCategory.TabIndex = 27;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(58, 239);
            lblCategory.Name = "lblCategory";
            lblCategory.RightToLeft = RightToLeft.Yes;
            lblCategory.Size = new Size(58, 20);
            lblCategory.TabIndex = 26;
            lblCategory.Text = "קטגוריה:";
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(161, 165);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.RightToLeft = RightToLeft.Yes;
            cmbDepartment.Size = new Size(216, 28);
            cmbDepartment.TabIndex = 25;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepartment.Location = new Point(58, 171);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.RightToLeft = RightToLeft.Yes;
            lblDepartment.Size = new Size(51, 20);
            lblDepartment.TabIndex = 24;
            lblDepartment.Text = "מחלקה:";
            // 
            // txtRequesterName
            // 
            txtRequesterName.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRequesterName.Location = new Point(161, 87);
            txtRequesterName.Name = "txtRequesterName";
            txtRequesterName.Size = new Size(216, 26);
            txtRequesterName.TabIndex = 23;
            // 
            // lblRequesterName
            // 
            lblRequesterName.AutoSize = true;
            lblRequesterName.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRequesterName.Location = new Point(58, 91);
            lblRequesterName.Name = "lblRequesterName";
            lblRequesterName.RightToLeft = RightToLeft.Yes;
            lblRequesterName.Size = new Size(67, 20);
            lblRequesterName.TabIndex = 22;
            lblRequesterName.Text = "שם הפונה:";
            lblRequesterName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // EditTicketForm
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
            Name = "EditTicketForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "עריכת קריאת שירות";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFormTitle;
        private Button btnClear;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtDescription;
        private Label lblDescription;
        private ComboBox cmbStatus;
        private Label lblStatus;
        private DateTimePicker dtpCreatedDate;
        private Label lblCreatedDate;
        private ComboBox cmbAssignedTo;
        private Label lblAssignedTo;
        private ComboBox cmbPriority;
        private Label lblPriority;
        private TextBox txtTicketTitle;
        private Label lblTicketTitle;
        private ComboBox cmbCategory;
        private Label lblCategory;
        private ComboBox cmbDepartment;
        private Label lblDepartment;
        private TextBox txtRequesterName;
        private Label lblRequesterName;
    }
}