using System;
using System.Collections.Generic;

namespace AmusementPark
{
    public class Visitor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        
        public int Age { get; set; }
        
        private List<Ticket> purchasedTickets = new List<Ticket>();
        private decimal totalSpent = 0;
        
        public class Ticket
        {
            public Attraction Attraction { get; set; }
            public DateTime PurchaseDate { get; set; }
            public decimal Price { get; set; }
            public bool IsUsed { get; set; } 
        }
        
        public int CalculateAge()
        {
            int age = DateTime.Now.Year - BirthDate.Year;
            if (BirthDate.Date > DateTime.Now.AddYears(-age)) age --;
            return 0;
        }
        
        public bool BuyTicket(Attraction attraction)
        {
            if (attraction.IsWorking && attraction.CheckAgeRequirement(CalculateAge()))
            {
                Ticket newTicket = new Ticket
                {
                    Attraction = attraction,
                    PurchaseDate = DateTime.Now,
                    Price = attraction.Price,
                    IsUsed = false
                };

                purchasedTickets.Add(newTicket);
                totalSpent += attraction.Price;
                
                return true;
            }
            return false;
        }
        
        public bool UseTicket(Attraction attraction)
        {
            foreach (Ticket ticket in purchasedTickets)
            {
                if (ticket.Attraction == attraction && !ticket.IsUsed)
                {
                    ticket.IsUsed = true;
                    return true;
                }
            }
            return false;
        }
        
        public decimal CalculateTotalSpent()
        {
            return totalSpent;
        }
        
        public List<Ticket> GetUnusedTickets()
        {
            List<Ticket> unused = new List<Ticket>();
            
            foreach (Ticket ticket in purchasedTickets)
            {
                if (!ticket.IsUsed)
                {
                    unused.Add(ticket);
                }
            }
            return unused;
        }
        
        public void ShowVisitorInfo()
        {
            Console.WriteLine($"Посетитель: {FullName}");
            Console.WriteLine($"Дата рождения: {BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"Возраст: {CalculateAge()} лет");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Куплено билетов: {purchasedTickets.Count}");
            Console.WriteLine($"Потрачено всего: {totalSpent} руб.");
            
            var unused = GetUnusedTickets();
            if (unused.Count > 0)
            {
                Console.WriteLine($"Неиспользованных билетов: {unused.Count}");
            }
        }
    }
}