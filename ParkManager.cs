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
                if (attraction.Type == type && attraction.IsWorking)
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
        public List<Attraction> GetMostPopularAttractions(int count = 5)
        {
            List<Attraction> popular = new List<Attraction>();
            
            List<KeyValuePair<Attraction, int>> items = new List<KeyValuePair<Attraction, int>>();

            foreach (var pair in rideCount)
            {
                items.Add(pair);
            }

        for (int i = 0; i < items.Count - 1; i++)
            {
                for (int j = i + 1; j < items.Count; j++)
                {
                    if (items[i].Value < items[j].Value)
                    {
                        var temp = items[i];
                        items[i] = items[j];
                        items[j] = temp;
                    }
                }
            }

            for (int i = 0; i < count && i < items.Count; i++)
            {
                popular.Add(items[i].Key);
            }
            return popular;
        }
        
        public (int visitorsCount, int attractionsCount, decimal estimatedRevenue) GetParkStats()
        {
            int visitorsCount = visitors.Count;
            int attractionsWorking = 0;
            foreach (Attraction attraction in attractions)
            {
                if (attraction.IsWorking)
                {
                    attractionsWorking++;
                }
            }
            
            decimal estimatedRevenue = ticketBooth.GetDailyRevenue();
            return (visitorsCount, attractionsWorking, estimatedRevenue);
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