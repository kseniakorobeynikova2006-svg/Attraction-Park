using System;
using System.Collections.Generic;
using System.Dynamic;

namespace AmusementPark
{
    public class TicketBooth
    {
        private int nextTicketId = 1000;
        private decimal dailyRevenue = 0;
        private int ticketsSoldToday = 0;
        
        public (bool success, string message) SellTicket(Visitor visitor, Attraction attraction)
        {
            if(!attraction.IsWorking)
                return (false, "Аттракцион не работает.");
            
            if (!attraction.CheckAgeRequirement(visitor.CalculateAge()))
                return (false, "Возраст не подходит для этого аттракциона.");

            visitor.BuyTicket(attraction);
            dailyRevenue += attraction.Price;
            ticketSoldToday++;

            return(true, $"Билет на {attraction.Name} продан за {attraction.Price} руб.");

            return (false, "Не удалось продать билет. Проверьте возраст или работу аттракциона.");
        }
        
        public (bool success, string message) SellPass(Visitor visitor, string passType)
        {
            decimal price = 0;
            string description = "";
            
            if (passType == "Дневной")
            {
                price = 1000;
                description = "Дневной абонемент";
            }
            else if (passType == "Семейный")
            {
                price = 2500;
                description = "Семейный абонемент";
            }
            else if (passType == "Детский")
            {
                price = 500;
                description = "Детский абонемент"; 
            }

            if (passType == "Детский" && visitor.Calculate.Age() > 14)
                return (false, "Детский абонемент только для посетителей до 14 лет.");
            
            dailyRevenue += price;
            
            return (true, $"Абонемент '{description}' продан за {price} руб.");
            return (false, "Не удалось продать абонемент");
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