# ServiceDeskManager

ServiceDeskManager is a small desktop application I built while learning C# and Windows Forms.

The idea behind the project is simple: manage service tickets in a way that feels close to a real internal support system. A user can open a new ticket, view all tickets, update existing ones, close them, delete them, filter the list, and export the results to Excel.

I chose this project because it includes many common things that appear in real desktop applications: forms, buttons, tables, validation, saving data, loading data, and working with files.

## What the system does

The application currently supports:

- Creating a new service ticket
- Viewing all tickets in a table
- Searching tickets by free text
- Filtering tickets by status
- Editing an existing ticket
- Closing a ticket and saving its closing date
- Deleting a ticket after confirmation
- Showing basic ticket statistics
- Coloring rows according to ticket status
- Saving all data to a local JSON file
- Loading saved data when the application starts
- Exporting the currently displayed tickets to Excel

## Technologies

The project was built with:

- C#
- .NET
- Windows Forms
- JSON file storage
- ClosedXML for Excel export

## Main screens

### Main screen

The main screen is used for navigation. From there, the user can open a new ticket, view the ticket list, or exit the application.

### New ticket screen

This screen is used to create a new ticket. It includes fields such as requester name, department, category, title, description, priority, assigned user, status, and opening date.

The form also includes basic validation, so required fields must be filled before saving.

### Ticket list screen

This is the main working screen of the system. It shows all tickets in a table and includes search, status filtering, statistics, row colors, editing, deleting, closing tickets, and Excel export.

The Excel export uses the tickets that are currently displayed in the table. For example, if the user filters the list to show only open tickets, only those tickets are exported.

### Edit ticket screen

This screen allows the user to update an existing ticket. The ticket ID is used behind the scenes to update the correct ticket, but it is not displayed in the edit form itself.

## Data storage

The application stores the tickets in a local JSON file:

```text
tickets.json
```

The file is loaded when the application starts. Every change is saved automatically, including creating, editing, closing, or deleting a ticket.

For this project, JSON was enough because the goal was to keep the system simple and focus on learning the main structure of a WinForms application. In a larger system, I would consider using SQL Server.

## Ticket statuses

The current statuses are:

- פתוחה
- בטיפול
- ממתינה
- סגורה

Each status is also shown with a different row color in the ticket list.

## Excel export

The Excel export includes:

- Ticket ID
- Opening date
- Opening time
- Closing date
- Closing time
- Requester name
- Department
- Category
- Title
- Description
- Priority
- Assigned user
- Status

Opening and closing dates are split into separate date and time columns to make sorting and filtering easier in Excel.

## What I learned from this project

This project helped me practice:

- Building screens with the Visual Studio Designer
- Working with common WinForms controls
- Handling button clicks and form events
- Passing data between forms
- Creating model classes
- Managing application data from one central store
- Validating user input
- Saving and loading JSON data
- Exporting data to Excel
- Organizing a small desktop project

## Possible next improvements

Some improvements I may add later:


- Treatment duration calculation
- Filtering by date range
- Filtering by priority
- Moving the Excel export code into a separate service class
- Moving from JSON storage to a database
- Improving the visual design of the forms
