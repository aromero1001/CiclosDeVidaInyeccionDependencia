using CiclosDeVidaInyeccionDependencia.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace CiclosDeVidaInyeccionDependencia.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        //Implmentación de los métodos definidos en la interfaz ITicketRepository agregando solo Console
        
        public void AddTicket(Ticket ticket)
        {
            Console.WriteLine($"Ticket agregado: {ticket.Description}");
        }
        
        public Classes.Ticket GetTicketById(int id)
        {
            Console.WriteLine($"Obteniendo ticket con ID: {id}");
            return new Classes.Ticket { Id = id, Description = "Descripción del ticket", CreatedAt = DateTime.Now };
        }

        public void UpdateTicket(Ticket ticket)
        {
            Console.WriteLine($"Ticket actualizado: {ticket.Description}");

        }

        public void DeleteTicket(int id)
        {
            Console.WriteLine($"Ticket eliminado con ID: {id}");
        }

        public IEnumerable<Ticket> GetAllTickets()
        {
            Console.WriteLine("Obteniendo todos los tickets");
            return new List<Ticket>
            {
                new Classes.Ticket { Id = 1, Description = "Primer ticket", CreatedAt = DateTime.Now },
                new Classes.Ticket { Id = 2, Description = "Segundo ticket", CreatedAt = DateTime.Now }
            };
        }
    }
}
