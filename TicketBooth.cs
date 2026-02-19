// TODO:
// 1. Реализовать продажу билетов на аттракционы
// 2. Реализовать работу с абонементами (дневной, семейный)
// 3. Реализовать учет выручки

using System;
using System.Collections.Generic;

namespace AmusementPark
{
    public class TicketBooth
    {
        private int nextTicketId = 1000;
        private decimal dailyRevenue = 0;
        private int ticketsSoldToday = 0;
        
        // TODO 1: Продать билет посетителю
        public (bool success, string message) SellTicket(Visitor visitor, Attraction attraction)
        {
            // Проверить работает ли аттракцион
            // Проверить возрастные ограничения через visitor.CalculateAge() и attraction.CheckAgeRequirement()
            // Если проверки пройдены:
            //   - Вызвать visitor.BuyTicket(attraction)
            //   - Увеличить dailyRevenue на цену аттракциона
            //   - Увеличить ticketsSoldToday на 1
            //   - Вернуть (true, $"Билет на {attraction.Name} продан за {attraction.Price} руб.")
            // Иначе:
            //   - Вернуть (false, "Не удалось продать билет. Проверьте возраст или работу аттракциона.")
            
            return (false, "");
        }
        
        // TODO 2: Продать абонемент
        public (bool success, string message) SellPass(Visitor visitor, string passType)
        {
            decimal price = 0;
            string description = "";
            
            // В зависимости от passType:
            // - "дневной": 1000 руб., неограниченное количество аттракционов на день
            // - "семейный": 2500 руб., на 4 человек, на день
            // - "детский": 500 руб., только детские аттракционы, на день
            
            // Установить соответствующие price и description
            
            // Проверить возраст для детского абонемента (только до 14 лет)
            
            // Если все проверки пройдены:
            //   - Увеличить dailyRevenue на price
            //   - Вернуть (true, $"Абонемент '{description}' продан за {price} руб.")
            // Иначе:
            //   - Вернуть (false, "Не удалось продать абонемент")
            
            return (false, "");
        }
        
        // TODO 2: Проверить действительность абонемента
        public bool CheckPassValidity(Visitor visitor, string passType, DateTime purchaseDate)
        {
            // Проверить что с момента покупки не прошло больше 1 дня
            // Для детского абонемента проверить возраст
            // Вернуть true если абонемент действителен
            return false;
        }
        
        // TODO 3: Получить отчет за день
        public (decimal revenue, int tickets, decimal avgTicketPrice) GetDailyReport()
        {
            // Вернуть:
            // - Общую выручку (dailyRevenue)
            // - Количество проданных билетов (ticketsSoldToday)
            // - Среднюю цену билета (выручка / количество, если количество > 0)
            return (0, 0, 0);
        }
        
        // TODO 3: Создать чек
        public void PrintReceipt(Visitor visitor, Attraction attraction, decimal price)
        {
            Console.WriteLine("=== ЧЕК ===");
            Console.WriteLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Кассир: Касса #{nextTicketId % 10}");
            Console.WriteLine($"Посетитель: {visitor.FullName}");
            Console.WriteLine($"Аттракцион: {attraction.Name}");
            Console.WriteLine($"Цена: {price} руб.");
            Console.WriteLine($"Номер чека: {nextTicketId}");
            Console.WriteLine("Спасибо за покупку!");
            
            nextTicketId++;
        }
        
        public int GetNextTicketId()
        {
            return nextTicketId;
        }
    }
}