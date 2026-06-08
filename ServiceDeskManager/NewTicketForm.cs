using ServiceDeskManager.Data;
using ServiceDeskManager.Models;

namespace ServiceDeskManager
{
    public partial class NewTicketForm : Form
    {
        public NewTicketForm()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

       
        /// Loads the default values into all ComboBox controls.
   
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

            SetDefaultValues();
        }

       
        /// Saves a new service ticket after validating the form.
      
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            Ticket newTicket = new Ticket
            {
                RequesterName = txtRequesterName.Text.Trim(),
                Department = cmbDepartment.Text,
                Category = cmbCategory.Text,
                Title = txtTicketTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = cmbPriority.Text,
                AssignedTo = cmbAssignedTo.Text,
                Status = cmbStatus.Text
            };

            TicketStore.AddTicket(newTicket);

            MessageBox.Show(
                "הקריאה נשמרה בהצלחה!\nמספר קריאה: " + newTicket.Id,
                "שמירת קריאה",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ClearForm();
        }

        
        /// Clears all user input and restores default values.
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

       
        /// Closes the new ticket form without saving.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        
        /// Validates required fields before saving a ticket.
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

       
        /// Clears text fields and resets ComboBox/date values.
        private void ClearForm()
        {
            txtRequesterName.Clear();
            txtTicketTitle.Clear();
            txtDescription.Clear();

            SetDefaultValues();

            txtRequesterName.Focus();
        }

      
        /// Sets the default selected values for the form.
        private void SetDefaultValues()
        {
            cmbDepartment.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 1;
            cmbAssignedTo.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            dtpCreatedDate.Value = DateTime.Now;
        }
    }
}