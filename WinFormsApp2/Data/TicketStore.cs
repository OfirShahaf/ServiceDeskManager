using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ServiceDeskManager.Models;

namespace ServiceDeskManager.Data
{
  
    /// Manages service tickets in memory and persists them to a local JSON file.
    public static class TicketStore
    {
        private static List<Ticket> tickets = new List<Ticket>();

        private static readonly string filePath = "tickets.json";

        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

     
        /// Returns all tickets currently loaded in memory.
        public static List<Ticket> GetAllTickets()
        {
            return tickets.ToList();
        }

        /// Adds a new ticket, assigns an ID and creation date, and saves the data.
        public static void AddTicket(Ticket ticket)
        {
            ticket.Id = GetNextId();
            ticket.CreatedDate = DateTime.Now;

            tickets.Add(ticket);
            SaveToFile();
        }

        /// Deletes a ticket by its ID.
        public static void DeleteTicket(int ticketId)
        {
            Ticket? ticketToDelete = GetTicketById(ticketId);

            if (ticketToDelete == null)
            {
                return;
            }

            tickets.Remove(ticketToDelete);
            SaveToFile();
        }

       
        /// Finds a ticket by its ID.
        public static Ticket? GetTicketById(int ticketId)
        {
            return tickets.FirstOrDefault(ticket => ticket.Id == ticketId);
        }

        
        /// Updates an existing ticket and handles closing/reopening date logic.
        public static void UpdateTicket(Ticket updatedTicket)
        {
            Ticket? existingTicket = GetTicketById(updatedTicket.Id);

            if (existingTicket == null)
            {
                return;
            }

            existingTicket.CreatedDate = updatedTicket.CreatedDate;
            existingTicket.RequesterName = updatedTicket.RequesterName;
            existingTicket.Department = updatedTicket.Department;
            existingTicket.Category = updatedTicket.Category;
            existingTicket.Title = updatedTicket.Title;
            existingTicket.Description = updatedTicket.Description;
            existingTicket.Priority = updatedTicket.Priority;
            existingTicket.AssignedTo = updatedTicket.AssignedTo;

            UpdateClosedDate(existingTicket, updatedTicket.Status);

            existingTicket.Status = updatedTicket.Status;

            SaveToFile();
        }

        /// Closes a ticket and sets the closed date.
        public static void CloseTicket(int ticketId)
        {
            Ticket? ticket = GetTicketById(ticketId);

            if (ticket == null)
            {
                return;
            }

            ticket.Status = "סגורה";
            ticket.ClosedDate = DateTime.Now;

            SaveToFile();
        }

        
        /// Loads tickets from the JSON file when the application starts.
        public static void LoadFromFile()
        {
            if (!File.Exists(filePath))
            {
                tickets = new List<Ticket>();
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    tickets = new List<Ticket>();
                    return;
                }

                tickets = JsonSerializer.Deserialize<List<Ticket>>(json) ?? new List<Ticket>();
            }
            catch
            {
                tickets = new List<Ticket>();
            }
        }

     
        /// Saves the current tickets list to the JSON file.
        private static void SaveToFile()
        {
            string json = JsonSerializer.Serialize(tickets, jsonOptions);
            File.WriteAllText(filePath, json);
        }

        
        /// Updates the closed date according to the new status.
        private static void UpdateClosedDate(Ticket existingTicket, string newStatus)
        {
            if (newStatus == "סגורה" && existingTicket.Status != "סגורה")
            {
                existingTicket.ClosedDate = DateTime.Now;
                return;
            }

            if (newStatus != "סגורה")
            {
                existingTicket.ClosedDate = null;
            }
        }

        
        /// Generates the next available ticket ID.
        private static int GetNextId()
        {
            if (tickets.Count == 0)
            {
                return 1;
            }

            return tickets.Max(ticket => ticket.Id) + 1;
        }
    }
}