namespace ServiceDeskManager
{
    partial class TicketsListForm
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
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            cmbStatusFilter = new ComboBox();
            lblStatusFilter = new Label();
            dgvTickets = new DataGridView();
            btnRefresh = new Button();
            btnEdit = new Button();
            btnCloseTicket = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            btnExportExcel = new Button();
            lblTotalTickets = new Label();
            lblInProgressTickets = new Label();
            lblOpenTickets = new Label();
            lblWaitingTickets = new Label();
            lblClosedTickets = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial Narrow", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(403, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(265, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "רשימת קריאות שירות";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(200, 92);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 20);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "חיפוש:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(252, 88);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(226, 26);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(650, 88);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(216, 28);
            cmbStatusFilter.TabIndex = 11;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusFilter.Location = new Point(541, 91);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(104, 20);
            lblStatusFilter.TabIndex = 12;
            lblStatusFilter.Text = "סינון לפי סטטוס:";
            // 
            // dgvTickets
            // 
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(45, 191);
            dgvTickets.MultiSelect = false;
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.Size = new Size(1000, 350);
            dgvTickets.TabIndex = 13;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(47, 84);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 30);
            btnRefresh.TabIndex = 20;
            btnRefresh.Text = "רענן";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(403, 558);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(95, 30);
            btnEdit.TabIndex = 21;
            btnEdit.Text = "עריכה";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnCloseTicket
            // 
            btnCloseTicket.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCloseTicket.Location = new Point(586, 558);
            btnCloseTicket.Name = "btnCloseTicket";
            btnCloseTicket.Size = new Size(95, 30);
            btnCloseTicket.TabIndex = 22;
            btnCloseTicket.Text = "סגירת קריאה";
            btnCloseTicket.UseVisualStyleBackColor = true;
            btnCloseTicket.Click += btnCloseTicket_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(771, 558);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 30);
            btnDelete.TabIndex = 23;
            btnDelete.Text = "מחיקה";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(222, 558);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(95, 30);
            btnBack.TabIndex = 24;
            btnBack.Text = "חזרה";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(936, 87);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(111, 30);
            btnExportExcel.TabIndex = 25;
            btnExportExcel.Text = "ייצוא ל EXCEL";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // lblTotalTickets
            // 
            lblTotalTickets.AutoSize = true;
            lblTotalTickets.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTickets.Location = new Point(47, 155);
            lblTotalTickets.Name = "lblTotalTickets";
            lblTotalTickets.Size = new Size(52, 20);
            lblTotalTickets.TabIndex = 30;
            lblTotalTickets.Text = "סה\"כ: 0";
            // 
            // lblInProgressTickets
            // 
            lblInProgressTickets.AutoSize = true;
            lblInProgressTickets.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInProgressTickets.Location = new Point(515, 155);
            lblInProgressTickets.Name = "lblInProgressTickets";
            lblInProgressTickets.Size = new Size(61, 20);
            lblInProgressTickets.TabIndex = 31;
            lblInProgressTickets.Text = "בטיפול: 0";
            // 
            // lblOpenTickets
            // 
            lblOpenTickets.AutoSize = true;
            lblOpenTickets.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOpenTickets.Location = new Point(253, 155);
            lblOpenTickets.Name = "lblOpenTickets";
            lblOpenTickets.Size = new Size(64, 20);
            lblOpenTickets.TabIndex = 32;
            lblOpenTickets.Text = "פתוחות: 0";
            // 
            // lblWaitingTickets
            // 
            lblWaitingTickets.AutoSize = true;
            lblWaitingTickets.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWaitingTickets.Location = new Point(748, 155);
            lblWaitingTickets.Name = "lblWaitingTickets";
            lblWaitingTickets.Size = new Size(69, 20);
            lblWaitingTickets.TabIndex = 33;
            lblWaitingTickets.Text = "ממתינות: 0";
            // 
            // lblClosedTickets
            // 
            lblClosedTickets.AutoSize = true;
            lblClosedTickets.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClosedTickets.Location = new Point(984, 155);
            lblClosedTickets.Name = "lblClosedTickets";
            lblClosedTickets.Size = new Size(61, 20);
            lblClosedTickets.TabIndex = 34;
            lblClosedTickets.Text = "סגורות: 0";
            // 
            // TicketsListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1094, 611);
            Controls.Add(lblClosedTickets);
            Controls.Add(lblWaitingTickets);
            Controls.Add(lblOpenTickets);
            Controls.Add(lblInProgressTickets);
            Controls.Add(lblTotalTickets);
            Controls.Add(btnExportExcel);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnCloseTicket);
            Controls.Add(btnEdit);
            Controls.Add(btnRefresh);
            Controls.Add(dgvTickets);
            Controls.Add(lblStatusFilter);
            Controls.Add(cmbStatusFilter);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblTitle);
            Name = "TicketsListForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "רשימת קריאות שירות";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private ComboBox cmbStatusFilter;
        private Label lblStatusFilter;
        private DataGridView dgvTickets;
        private Button btnRefresh;
        private Button btnEdit;
        private Button btnCloseTicket;
        private Button btnDelete;
        private Button btnBack;
        private Button btnExportExcel;
        private Label lblTotalTickets;
        private Label lblInProgressTickets;
        private Label lblOpenTickets;
        private Label lblWaitingTickets;
        private Label lblClosedTickets;
    }
}