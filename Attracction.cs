// TODO:
// 1. Добавить поле для вместимости аттракциона (сколько человек за раз)
// 2. Реализовать проверку корректности данных (цена, минимальный возраст)
// 3. Реализовать метод проверки доступности по возрасту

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
        
        // TODO 1: Добавить свойство Capacity (вместимость за один сеанс)
        // TODO 1: Добавить свойство DurationMinutes (продолжительность сеанса в минутах)
        
        public Attraction(int id, string name, string type, decimal price, 
                         int minAge, int capacity, int duration)
        {
            Id = id;
            Name = name;
            Type = type;
            Price = price;
            MinAge = minAge;
            IsWorking = true; // По умолчанию работает
            
            // TODO 2: Проверить что цена не отрицательная
            // Если цена < 0, установить 0
            
            // TODO 2: Проверить что минимальный возраст от 0 до 18
            // Если minAge < 0, установить 0
            // Если minAge > 18, установить 18
            
            // TODO 1: Сохранить вместимость и продолжительность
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