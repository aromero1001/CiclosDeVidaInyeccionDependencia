using System;
using CiclosDeVidaInyeccionDependencia.Repositories;
using CiclosDeVidaInyeccionDependencia.Classes;

namespace CiclosDeVidaInyeccionDependencia.Services
{
    internal class TicketService
    {
        // Campo para inyección por constructor
        private readonly ITicketRepository _constructorRepo;

        // Propiedad pública para inyección por setter
        public ITicketRepository Repository { get; set; }

        // Constructor vacío (permite crear la instancia manualmente)
        public TicketService()
        {
        }

        // Constructor para inyección por constructor
        public TicketService(ITicketRepository ticketRepository)
        {
            _constructorRepo = ticketRepository;
        }

        // Uso del repositorio inyectado por constructor
        public void DoWorkUsingConstructorInjectedRepo()
        {
            if (_constructorRepo == null) return;
            _constructorRepo.AddTicket(new Ticket { Id = 10, Description = "Desde constructor injection", CreatedAt = DateTime.Now });
        }

        // Uso del repositorio inyectado por setter (propiedad)
        public void DoWorkUsingPropertyInjectedRepo()
        {
            if (Repository == null) return;
            Repository.AddTicket(new Ticket { Id = 20, Description = "Desde setter (property) injection", CreatedAt = DateTime.Now });
        }

        // Uso del repositorio pasado por método (method injection)
        public void DoWorkUsingMethodInjectedRepo(ITicketRepository repo)
        {
            if (repo == null) return;
            repo.AddTicket(new Ticket { Id = 30, Description = "Desde method injection", CreatedAt = DateTime.Now });
        }
    }
}
