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
        
        // TODO 3: Проверить доступность по возрасту
        public bool CheckAgeRequirement(int visitorAge)
        {
            // Вернуть true если visitorAge >= MinAge
            // Иначе вернуть false
            return false;
        }
        
        // TODO 2: Рассчитать стоимость для группы
        public decimal CalculateGroupPrice(int peopleCount)
        {
            // Рассчитать общую стоимость: Price * peopleCount
            // Если группа больше 5 человек - скидка 10%
            // Вернуть итоговую стоимость
            return 0;
        }
        
        public override string ToString()
        {
            return $"{Name} ({Type}) - {Price} руб., от {MinAge} лет";
        }
        
        // TODO 1: Проверить свободные места (для будущего расширения)
        public bool HasAvailableSpots(int requiredSpots)
        {
            // Пока всегда возвращать true
            // В будущем можно добавить учет текущей загрузки
            return true;
        }
    }
}