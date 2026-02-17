using CiclosDeVidaInyeccionDependencia.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace CiclosDeVidaInyeccionDependencia.Repositories
{
    public interface ITicketRepository
    {
        //Agregar métodos para manejar los tickets, por ejemplo:
        void AddTicket(Ticket ticket);

        Ticket GetTicketById(int id);

        IEnumerable<Ticket> GetAllTickets();
    
        void UpdateTicket(Ticket ticket);
    
        void DeleteTicket(int id);
    }
}
