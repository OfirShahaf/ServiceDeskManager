namespace ServiceDeskManager
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Opens the new ticket form.
        private void btnNewTicket_Click(object sender, EventArgs e)
        {
            NewTicketForm newTicketForm = new NewTicketForm();
            newTicketForm.ShowDialog();
        }

        // Opens the tickets list form.
        private void btnTicketsList_Click(object sender, EventArgs e)
        {
            TicketsListForm ticketsListForm = new TicketsListForm();
            ticketsListForm.ShowDialog();
        }

        // Exits the application.
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}