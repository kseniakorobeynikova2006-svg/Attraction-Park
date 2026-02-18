// TODO:
// 1. Реализовать хранение аттракционов и посетителей
// 2. Реализовать поиск аттракционов по типу и возрасту
// 3. Реализовать учет популярности аттракционов

using System.Collections.Generic;

namespace AmusementPark
{
    public class ParkManager
    {
        private List<Attraction> attractions = new List<Attraction>();
        private List<Visitor> visitors = new List<Visitor>();
        private TicketBooth ticketBooth = new TicketBooth();
        
        private Dictionary<Attraction, int> rideCount = new Dictionary<Attraction, int>(); // Счетчик посещений
        
        // TODO 1: Добавить аттракцион
        public void AddAttraction(Attraction attraction)
        {
            // Добавить аттракцион в список attractions
            // Добавить в rideCount с начальным значением 0
        }
        
        // TODO 1: Добавить посетителя
        public void AddVisitor(Visitor visitor)
        {
            // Добавить посетителя в список visitors
        }
        
        // TODO 2: Найти аттракционы по типу
        public List<Attraction> FindAttractionsByType(string type)
        {
            List<Attraction> result = new List<Attraction>();
            
            // Пройти по всем аттракционам
            // Если Type совпадает и аттракцион работает (IsWorking)
            // Добавить в результат
            return result;
        }
        
        // TODO 2: Найти аттракционы подходящие по возрасту
        public List<Attraction> FindAttractionsByAge(int age)
        {
            List<Attraction> result = new List<Attraction>();
            
            // Пройти по всем аттракционам
            // Проверить через attraction.CheckAgeRequirement(age)
            // И что аттракцион работает
            // Добавить в результат
            return result;
        }
        
        // TODO 2: Найти посетителя по телефону
        public Visitor FindVisitorByPhone(string phone)
        {
            // Пройти по всем посетителям
            // Если телефон совпадает - вернуть посетителя
            // Иначе вернуть null
            return null;
        }
        
        // TODO 3: Зафиксировать посещение аттракциона
        public void RecordRide(Attraction attraction)
        {
            // Увеличить счетчик в rideCount для этого аттракциона на 1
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