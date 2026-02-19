// TODO:
// 1. Добавить поле для возраста посетителя
// 2. Реализовать учет купленных билетов
// 3. Реализовать расчет общей стоимости посещения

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
        
        // TODO 1: Добавить свойство Age (возраст, вычисляется из BirthDate)
        
        private List<Ticket> purchasedTickets = new List<Ticket>();
        private decimal totalSpent = 0;
        
        public class Ticket
        {
            public Attraction Attraction { get; set; }
            public DateTime PurchaseDate { get; set; }
            public decimal Price { get; set; }
            public bool IsUsed { get; set; } // Использован ли билет
        }
        
        // TODO 1: Вычислить возраст
        public int CalculateAge()
        {
            // Рассчитать возраст на основе BirthDate и текущей даты
            // Вернуть количество полных лет
            return 0;
        }
        
        // TODO 2: Купить билет на аттракцион
        public bool BuyTicket(Attraction attraction)
        {
            // Проверить работает ли аттракцион (attraction.IsWorking)
            // Проверить возрастное ограничение через attraction.CheckAgeRequirement()
            // Если обе проверки пройдены:
            //   - Создать новый Ticket
            //   - Установить текущую дату, аттракцион и цену
            //   - IsUsed = false
            //   - Добавить в purchasedTickets
            //   - Увеличить totalSpent на цену
            //   - Вернуть true
            // Иначе:
            //   - Вернуть false
            return false;
        }
        
        // TODO 2: Использовать билет
        public bool UseTicket(Attraction attraction)
        {
            // Найти билет на этот аттракцион в purchasedTickets
            // Который еще не использован (IsUsed == false)
            // Если найден:
            //   - Установить IsUsed = true
            //   - Вернуть true
            // Иначе:
            //   - Вернуть false
            return false;
        }
        
        // TODO 3: Рассчитать общую стоимость
        public decimal CalculateTotalSpent()
        {
            // Вернуть сумму всех купленных билетов (можно из totalSpent)
            return 0;
        }
        
        // TODO 3: Показать неиспользованные билеты
        public List<Ticket> GetUnusedTickets()
        {
            List<Ticket> unused = new List<Ticket>();
            
            // Пройти по purchasedTickets
            // Добавить в unused те билеты, где IsUsed == false
            return unused;
        }
        
        public void ShowVisitorInfo()
        {
            Console.WriteLine($"Посетитель: {FullName}");
            Console.WriteLine($"Дата рождения: {BirthDate:dd.MM.yyyy}");
            // TODO 1: Вывести возраст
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