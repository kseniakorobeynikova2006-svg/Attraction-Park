using System.Collections.Generic;
using System.Linq.Expressions;

namespace AmusementPark
{
    public class ParkManager
    {
        private List<Attraction> attractions = new List<Attraction>();
        private List<Visitor> visitors = new List<Visitor>();
        private TicketBooth ticketBooth = new TicketBooth();
        
        private Dictionary<Attraction, int> rideCount = new Dictionary<Attraction, int>(); // Счетчик посещений
        
        public void AddAttraction(Attraction attraction)
        {
            attractions.Add(attraction);
            rideCount.Add(attraction, 0);
        }
        
        public void AddVisitor(Visitor visitor)
        {
            visitors.Add(visitor);
        }
        public List<Attraction> FindAttractionsByType(string type)
        {
            List<Attraction> result = new List<Attraction>();
            
            foreach (Attraction attraction in attractions)
            {
                if (attraction.Type == type && attracttion.IsWorking)
                {
                    result.Add(attraction);
                }
            }
            return result;
        }
        
        public List<Attraction> FindAttractionsByAge(int age)
        {
            List<Attraction> result = new List<Attraction>();
            
            foreach (Attraction attraction in attractions)
            {
                if (attraction.CheckAgeRequirement(age) && attraction.IsWorking)
                {
                    result.Add(attraction);
                }
            }
            return result;
        }
        
        public Visitor FindVisitorByPhone(string phone)
        {
            foreach (Visitor visitor in visitors)
            {
                if (visitor.Phone == phone)
                {
                    return visitor;
                }
            }
            return null;
        }
        public void RecordRide(Attraction attraction)
        {
            if (rideCount.ContainsKey(attraction))
            {
                rideCount[attraction] = rideCount[attraction] + 1;
            }
        }
        
        // TODO 3: Получить самые популярные аттракционы
        public List<Attraction> GetMostPopularAttractions(int count = 5)
        {
            List<Attraction> popular = new List<Attraction>();
            
            // Отсортировать аттракционы по значению в rideCount (по убыванию)
            // Взять первые count аттракционов
            return popular;
        }
        
        // TODO 3: Получить статистику парка
        public (int visitorsCount, int attractionsCount, decimal estimatedRevenue) GetParkStats()
        {
            // Вернуть:
            // - Количество посетителей за сегодня
            // - Количество работающих аттракционов
            // - Оценочную выручку (можно из ticketBooth)
            return (0, 0, 0);
        }
        
        // Готовые методы:
        public List<Attraction> GetAllAttractions()
        {
            return attractions;
        }
        
        public TicketBooth GetTicketBooth()
        {
            return ticketBooth;
        }
        
        public Attraction GetAttractionById(int id)
        {
            foreach (var attraction in attractions)
            {
                if (attraction.Id == id)
                    return attraction;
            }
            return null;
        }
    }
}