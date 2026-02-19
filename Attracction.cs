namespace AmusementPark
{
    public class Attraction
    {
        public int Id { get; set; }               // Код аттракциона
        public string Name { get; set; }          // Название
        public string Type { get; set; }          // Тип (экстремальный, семейный, детский)
        public decimal Price { get; set; }        // Цена билета
        public int MinAge { get; set; }           // Минимальный возраст
        public bool IsWorking { get; set; }       // Работает ли аттракцион
        public int Capacity { get; set; }
        public int DurationMinutes { get; set; }
        private int _currentVisitors = 0;
        public Attraction(int id, string name, string type, decimal price, 
                         int minAge, int capacity, int duration)
        {
            Id = id;
            Name = name;
            Type = type;
            Price = price;
            MinAge = minAge;
            IsWorking = true; // По умолчанию работает
            
            if (price < 0)
                Price = 0;
            else 
                Price = price;
            
            if (minAge < 0)
                MinAge = 0;
            else if (minAge > 18)
                MinAge = 18;
            else
                MinAge = minAge;
            
            Capacity = capacity;
            DurationMinutes = duration;
        }
        public bool CheckAgeRequirement(int visitorAge)
        {
             if (visitorAge >= MinAge)
                return true;
            else
            return false;
        }
        public decimal CalculateGroupPrice(int peopleCount)
        {
            decimal total = Price * peopleCount;
            if (peopleCount > 5)
            total = total * 0.9m;
            return total;
        }
        public override string ToString()
        {
            return $"{Name} ({Type}) - {Price} руб., от {MinAge} лет";
        }
        public bool HasAvailableSpots(int requiredSpots)
        {
            int availableSpots = Capacity - _currentVisitors;
            if (availableSpots >= requiredSpots)
                return true;
            else
                return false;
        }
    }
}