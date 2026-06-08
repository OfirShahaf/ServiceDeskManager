using System;
using System.Windows.Forms;
using ServiceDeskManager.Data;
using ServiceDeskManager.Models;

namespace ServiceDeskManager
{
    public partial class EditTicketForm : Form
    {
        private readonly int ticketId;
        private Ticket? currentTicket;

        public EditTicketForm(int ticketId)
        {
            InitializeComponent();

            this.ticketId = ticketId;

            LoadComboBoxes();
            LoadTicketData();
        }

        // Loads the default values into all ComboBox controls.
        private void LoadComboBoxes()
        {
            cmbDepartment.Items.Clear();
            cmbDepartment.Items.Add("ייצור");
            cmbDepartment.Items.Add("אחזקה");
            cmbDepartment.Items.Add("מערכות מידע");
            cmbDepartment.Items.Add("לוגיסטיקה");
            cmbDepartment.Items.Add("איכות");

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("תקלה במחשב");
            cmbCategory.Items.Add("תקלה במדפסת");
            cmbCategory.Items.Add("בעיה ברשת");
            cmbCategory.Items.Add("הרשאות משתמש");
            cmbCategory.Items.Add("ציוד");
            cmbCategory.Items.Add("אחר");

            cmbPriority.Items.Clear();
            cmbPriority.Items.Add("נמוכה");
            cmbPriority.Items.Add("בינונית");
            cmbPriority.Items.Add("גבוהה");
            cmbPriority.Items.Add("קריטית");

            cmbAssignedTo.Items.Clear();
            cmbAssignedTo.Items.Add("לא משויך");
            cmbAssignedTo.Items.Add("איש IT");
            cmbAssignedTo.Items.Add("אחזקה");
            cmbAssignedTo.Items.Add("מנהל מערכת");

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("פתוחה");
            cmbStatus.Items.Add("בטיפול");
            cmbStatus.Items.Add("ממתינה");
            cmbStatus.Items.Add("סגורה");
        }

        // Loads the selected ticket data into the edit form fields.
        private void LoadTicketData()
        {
            currentTicket = TicketStore.GetTicketById(ticketId);

            if (currentTicket == null)
            {
                MessageBox.Show(
                    "הקריאה לא נמצאה",
                    "שגיאה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
                return;
            }

            txtRequesterName.Text = currentTicket.RequesterName;
            cmbDepartment.Text = currentTicket.Department;
            cmbCategory.Text = currentTicket.Category;
            txtTicketTitle.Text = currentTicket.Title;
            txtDescription.Text = currentTicket.Description;
            cmbPriority.Text = currentTicket.Priority;
            cmbAssignedTo.Text = currentTicket.AssignedTo;
            cmbStatus.Text = currentTicket.Status;
            dtpCreatedDate.Value = currentTicket.CreatedDate;
        }

        // Saves the edited ticket after validating the form.
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            Ticket updatedTicket = new Ticket
            {
                Id = ticketId,
                CreatedDate = dtpCreatedDate.Value,
                RequesterName = txtRequesterName.Text.Trim(),
                Department = cmbDepartment.Text,
                Category = cmbCategory.Text,
                Title = txtTicketTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = cmbPriority.Text,
                AssignedTo = cmbAssignedTo.Text,
                Status = cmbStatus.Text
            };

            TicketStore.UpdateTicket(updatedTicket);

            MessageBox.Show(
                "הקריאה עודכנה בהצלחה",
                "עדכון קריאה",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Close();
        }

        // Closes the edit form without saving changes.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Validates required fields before saving changes.
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtRequesterName.Text))
            {
                MessageBox.Show("יש להזין שם פונה", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRequesterName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTicketTitle.Text))
            {
                MessageBox.Show("יש להזין כותרת לקריאה", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTicketTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("יש להזין תיאור תקלה", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return false;
            }

            return true;
        }
    }
}