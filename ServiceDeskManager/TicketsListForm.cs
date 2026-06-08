using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using ServiceDeskManager.Data;
using ServiceDeskManager.Models;

namespace ServiceDeskManager
{
    public partial class TicketsListForm : Form
    {
        private List<Ticket> currentDisplayedTickets = new List<Ticket>();

        public TicketsListForm()
        {
            InitializeComponent();
            SetupTicketsGrid();
            LoadStatusFilter();
            ApplyFilters();
        }

        // Configures the tickets table columns and display behavior.
        private void SetupTicketsGrid()
        {
            dgvTickets.Columns.Clear();

            dgvTickets.Columns.Add("Id", "מספר קריאה");
            dgvTickets.Columns.Add("CreatedDate", "תאריך פתיחה");
            dgvTickets.Columns.Add("ClosedDate", "תאריך סגירה");
            dgvTickets.Columns.Add("RequesterName", "שם הפונה");
            dgvTickets.Columns.Add("Department", "מחלקה");
            dgvTickets.Columns.Add("Category", "קטגוריה");
            dgvTickets.Columns.Add("Title", "כותרת");
            dgvTickets.Columns.Add("Priority", "דחיפות");
            dgvTickets.Columns.Add("AssignedTo", "אחראי");
            dgvTickets.Columns.Add("Status", "סטטוס");

            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.ReadOnly = true;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.MultiSelect = false;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            SetGridColumnWidths();
            SetGridColumnAlignment();
        }

        // Sets relative and minimum column widths.
        private void SetGridColumnWidths()
        {
            dgvTickets.Columns["Id"].FillWeight = 55;
            dgvTickets.Columns["CreatedDate"].FillWeight = 130;
            dgvTickets.Columns["ClosedDate"].FillWeight = 130;
            dgvTickets.Columns["RequesterName"].FillWeight = 110;
            dgvTickets.Columns["Department"].FillWeight = 100;
            dgvTickets.Columns["Category"].FillWeight = 130;
            dgvTickets.Columns["Title"].FillWeight = 180;
            dgvTickets.Columns["Priority"].FillWeight = 80;
            dgvTickets.Columns["AssignedTo"].FillWeight = 100;
            dgvTickets.Columns["Status"].FillWeight = 80;

            dgvTickets.Columns["Id"].MinimumWidth = 60;
            dgvTickets.Columns["CreatedDate"].MinimumWidth = 135;
            dgvTickets.Columns["ClosedDate"].MinimumWidth = 135;
            dgvTickets.Columns["Title"].MinimumWidth = 150;
            dgvTickets.Columns["Status"].MinimumWidth = 75;
        }

        // Centers short columns for better readability.
        private void SetGridColumnAlignment()
        {
            dgvTickets.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTickets.Columns["CreatedDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTickets.Columns["ClosedDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTickets.Columns["Priority"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTickets.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // Loads the available status filter values.
        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();

            cmbStatusFilter.Items.Add("הכל");
            cmbStatusFilter.Items.Add("פתוחה");
            cmbStatusFilter.Items.Add("בטיפול");
            cmbStatusFilter.Items.Add("ממתינה");
            cmbStatusFilter.Items.Add("סגורה");

            cmbStatusFilter.SelectedIndex = 0;
        }

        // Displays the given ticket list in the table.
        private void LoadTicketsToGrid(List<Ticket> tickets)
        {
            dgvTickets.Rows.Clear();

            foreach (Ticket ticket in tickets)
            {
                dgvTickets.Rows.Add(
                    ticket.Id,
                    ticket.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                    ticket.ClosedDate.HasValue ? ticket.ClosedDate.Value.ToString("dd/MM/yyyy HH:mm") : "",
                    ticket.RequesterName,
                    ticket.Department,
                    ticket.Category,
                    ticket.Title,
                    ticket.Priority,
                    ticket.AssignedTo,
                    ticket.Status
                );
            }

            ApplyRowColors();
        }

        // Applies search and status filters to the ticket list.
        private void ApplyFilters()
        {
            List<Ticket> tickets = TicketStore.GetAllTickets();

            string searchText = txtSearch.Text.Trim().ToLower();
            string selectedStatus = cmbStatusFilter.Text;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                tickets = tickets
                    .Where(ticket =>
                        ticket.RequesterName.ToLower().Contains(searchText) ||
                        ticket.Department.ToLower().Contains(searchText) ||
                        ticket.Category.ToLower().Contains(searchText) ||
                        ticket.Title.ToLower().Contains(searchText) ||
                        ticket.Description.ToLower().Contains(searchText) ||
                        ticket.Priority.ToLower().Contains(searchText) ||
                        ticket.AssignedTo.ToLower().Contains(searchText) ||
                        ticket.Status.ToLower().Contains(searchText)
                    )
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(selectedStatus) && selectedStatus != "הכל")
            {
                tickets = tickets
                    .Where(ticket => ticket.Status == selectedStatus)
                    .ToList();
            }

            currentDisplayedTickets = tickets;

            LoadTicketsToGrid(currentDisplayedTickets);
            UpdateStatistics();
        }

        // Gets the selected ticket ID from the table.
        private int GetSelectedTicketId()
        {
            if (dgvTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "יש לבחור קריאה מהרשימה",
                    "בחירת קריאה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return -1;
            }

            DataGridViewRow selectedRow = dgvTickets.SelectedRows[0];
            return Convert.ToInt32(selectedRow.Cells["Id"].Value);
        }

        // Deletes the selected ticket after user confirmation.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int ticketId = GetSelectedTicketId();

            if (ticketId == -1)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "האם אתה בטוח שברצונך למחוק את הקריאה?",
                "אישור מחיקה",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                TicketStore.DeleteTicket(ticketId);
                ApplyFilters();

                MessageBox.Show(
                    "הקריאה נמחקה בהצלחה",
                    "מחיקה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Closes the selected ticket after user confirmation.
        private void btnCloseTicket_Click(object sender, EventArgs e)
        {
            int ticketId = GetSelectedTicketId();

            if (ticketId == -1)
            {
                return;
            }

            Ticket? selectedTicket = TicketStore.GetTicketById(ticketId);

            if (selectedTicket == null)
            {
                MessageBox.Show(
                    "הקריאה שנבחרה לא נמצאה",
                    "שגיאה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            if (selectedTicket.Status == "סגורה")
            {
                MessageBox.Show(
                    "הקריאה כבר סגורה",
                    "סגירת קריאה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "האם לסגור את הקריאה שנבחרה?",
                "סגירת קריאה",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                TicketStore.CloseTicket(ticketId);
                ApplyFilters();

                MessageBox.Show(
                    "הקריאה נסגרה בהצלחה",
                    "סגירת קריאה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Opens the edit form for the selected ticket.
        private void btnEdit_Click(object sender, EventArgs e)
        {
            int ticketId = GetSelectedTicketId();

            if (ticketId == -1)
            {
                return;
            }

            EditTicketForm editTicketForm = new EditTicketForm(ticketId);
            editTicketForm.ShowDialog();

            ApplyFilters();
        }

        // Exports the currently displayed tickets to an Excel file.
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            List<Ticket> tickets = currentDisplayedTickets;

            if (tickets.Count == 0)
            {
                MessageBox.Show(
                    "אין קריאות לייצוא",
                    "ייצוא לאקסל",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                Title = "שמירת קובץ אקסל",
                FileName = "ServiceTickets.xlsx"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            ExportTicketsToExcel(tickets, saveFileDialog.FileName);

            MessageBox.Show(
                "הקובץ יוצא בהצלחה",
                "ייצוא לאקסל",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Creates the Excel workbook and saves it to the selected file path.
        private void ExportTicketsToExcel(List<Ticket> tickets, string fileName)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("קריאות שירות");

                AddExcelHeaders(worksheet);
                AddExcelRows(worksheet, tickets);
                FormatExcelWorksheet(worksheet);

                workbook.SaveAs(fileName);
            }
        }

        // Adds column headers to the Excel worksheet.
        private void AddExcelHeaders(IXLWorksheet worksheet)
        {
            worksheet.Cell(1, 1).Value = "מספר קריאה";
            worksheet.Cell(1, 2).Value = "תאריך פתיחה";
            worksheet.Cell(1, 3).Value = "שעת פתיחה";
            worksheet.Cell(1, 4).Value = "תאריך סגירה";
            worksheet.Cell(1, 5).Value = "שעת סגירה";
            worksheet.Cell(1, 6).Value = "שם הפונה";
            worksheet.Cell(1, 7).Value = "מחלקה";
            worksheet.Cell(1, 8).Value = "קטגוריה";
            worksheet.Cell(1, 9).Value = "כותרת";
            worksheet.Cell(1, 10).Value = "תיאור";
            worksheet.Cell(1, 11).Value = "דחיפות";
            worksheet.Cell(1, 12).Value = "אחראי טיפול";
            worksheet.Cell(1, 13).Value = "סטטוס";
        }

        // Adds ticket data rows to the Excel worksheet.
        private void AddExcelRows(IXLWorksheet worksheet, List<Ticket> tickets)
        {
            int row = 2;

            foreach (Ticket ticket in tickets)
            {
                worksheet.Cell(row, 1).Value = ticket.Id;

                worksheet.Cell(row, 2).Value = ticket.CreatedDate.Date;
                worksheet.Cell(row, 2).Style.DateFormat.Format = "dd/MM/yyyy";

                worksheet.Cell(row, 3).Value = ticket.CreatedDate.TimeOfDay;
                worksheet.Cell(row, 3).Style.DateFormat.Format = "HH:mm";

                if (ticket.ClosedDate.HasValue)
                {
                    worksheet.Cell(row, 4).Value = ticket.ClosedDate.Value.Date;
                    worksheet.Cell(row, 4).Style.DateFormat.Format = "dd/MM/yyyy";

                    worksheet.Cell(row, 5).Value = ticket.ClosedDate.Value.TimeOfDay;
                    worksheet.Cell(row, 5).Style.DateFormat.Format = "HH:mm";
                }
                else
                {
                    worksheet.Cell(row, 4).Value = "";
                    worksheet.Cell(row, 5).Value = "";
                }

                worksheet.Cell(row, 6).Value = ticket.RequesterName;
                worksheet.Cell(row, 7).Value = ticket.Department;
                worksheet.Cell(row, 8).Value = ticket.Category;
                worksheet.Cell(row, 9).Value = ticket.Title;
                worksheet.Cell(row, 10).Value = ticket.Description;
                worksheet.Cell(row, 11).Value = ticket.Priority;
                worksheet.Cell(row, 12).Value = ticket.AssignedTo;
                worksheet.Cell(row, 13).Value = ticket.Status;

                row++;
            }
        }

        // Applies basic formatting to the Excel worksheet.
        private void FormatExcelWorksheet(IXLWorksheet worksheet)
        {
            worksheet.Columns().AdjustToContents();

            worksheet.Column(2).Width = 14;
            worksheet.Column(3).Width = 10;
            worksheet.Column(4).Width = 14;
            worksheet.Column(5).Width = 10;
        }

        // Applies row colors according to ticket status.
        private void ApplyRowColors()
        {
            foreach (DataGridViewRow row in dgvTickets.Rows)
            {
                if (row.Cells["Status"].Value == null)
                {
                    continue;
                }

                string status = row.Cells["Status"].Value.ToString() ?? string.Empty;

                switch (status)
                {
                    case "פתוחה":
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;

                    case "בטיפול":
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;

                    case "ממתינה":
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;

                    case "סגורה":
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;

                    default:
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;
                }
            }
        }

        // Updates the ticket counters displayed above the table.
        private void UpdateStatistics()
        {
            List<Ticket> tickets = TicketStore.GetAllTickets();

            int totalTickets = tickets.Count;
            int openTickets = tickets.Count(ticket => ticket.Status == "פתוחה");
            int inProgressTickets = tickets.Count(ticket => ticket.Status == "בטיפול");
            int waitingTickets = tickets.Count(ticket => ticket.Status == "ממתינה");
            int closedTickets = tickets.Count(ticket => ticket.Status == "סגורה");

            lblTotalTickets.Text = "סה\"כ: " + totalTickets;
            lblOpenTickets.Text = "פתוחות: " + openTickets;
            lblInProgressTickets.Text = "בטיפול: " + inProgressTickets;
            lblWaitingTickets.Text = "ממתינות: " + waitingTickets;
            lblClosedTickets.Text = "סגורות: " + closedTickets;
        }

        // Refreshes the table according to the current filters.
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Closes the ticket list form.
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Applies filters whenever the search text changes.
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Applies filters whenever the selected status changes.
        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}