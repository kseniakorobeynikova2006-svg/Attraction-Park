using System;
using System.Data;

namespace AmusementPark
{
    public class ParkMenu
    {
        private ParkManager manager;
        
        public ParkMenu()
        {
            manager = new ParkManager();
            InitializeData();
        }
        
        private void InitializeData()
        {
            manager.AddAttraction(new Attraction(1, "Американские горки", "экстремальный", 300, 12, 20, 5));
            manager.AddAttraction(new Attraction(2, "Колесо обозрения", "семейный", 200, 6, 30, 15));
            manager.AddAttraction(new Attraction(3, "Детская карусель", "детский", 100, 3, 15, 10));
            manager.AddAttraction(new Attraction(4, "Комната страха", "экстремальный", 250, 14, 10, 8));
            manager.AddAttraction(new Attraction(5, "Лодочки", "семейный", 150, 5, 20, 12));
            manager.AddAttraction(new Attraction(6, "Батутный центр", "детский", 120, 4, 25, 30));
        }
        public void ShowAllAttractions()
        {
            Console.WriteLine("=== ВСЕ АТТРАКЦИОНЫ ===");

            var attractions = manager.GetAllAttractions();

            foreach (var attraction in attractions)
            {
                string workingStatus = attraction.IsWorking ? "Работает" : "Не работает";
                Console.WriteLine($"{attraction.Id}. {attraction.Name} - {attraction.Type}, {attraction.Price} руб., от {attraction.MinAge} лет, {attraction.DurationMinutes} мин. [{workingStatus}]");

            }
        }
        public void FindAttractionsForAge()
        {
            Console.WriteLine("=== ПОДБОР АТТРАКЦИОНОВ ПО ВОЗРАСТУ ===");
            
            Console.Write("Введите возраст: ");
            if (int.TryParse(Console.ReadLine(), out int age))
            {
                var attractions = manager.FindAttractionsByAge(age);

                if (attractions.Count > 0)
                {
                    Console.WriteLine($"Найдено {attractions.Count} подходящих аттракционов:");
                    foreach (var attraction in attractions)
                    {
                        Console.WriteLine($"{attraction.Id}. {attraction.Name} - {attraction.Type}, {attraction.Price} руб.");

                    }
                }
                else
                {
                    Console.WriteLine("Нет подходящих аттракционов для этого возраста");
                }
            }
        }

        public void BuyTicket()
        {
            Console.WriteLine("=== ПОКУПКА БИЛЕТА ===");
            
            Console.Write("Введите телефон посетителя: ");
            string phone = Console.ReadLine();

            VisitAttraction visitor = manager.FindVisitorByPhone(phone);
            if (visitor == null)
            {
                Console.WriteLine("Посетитель не найден. Сначала зарегистрируйтесь");
                return;
            }
            ShowAllAttractions();
            Console.Write("Введите код аттракциона: ");
            if (int.TryParse(Console.ReadLine(), out int attractionId))
            {
                Attraction attraction = manager.GetAttractionById(attractionId);
                if (attraction != null && attraction.IsWorking)
                {
                    bool success = manager.GetTicketBooth().SellTicket(visitor, attraction);

                    if (success)
                    {
                        Console.WriteLine($"Билет на {attraction.Name} успешно куплен!");
                        Console.WriteLine($"Цена: {attraction.Price} руб.");
                        visitor.ShowTickets();
                    }
                    else
                    {
                        Console.WriteLine("Не удалось купить билет.");
                    }
                }
                else
                {
                    Console.WriteLine("Аттракцион не найден или не работает");
                }
            }
        }
        
        public void BuyPass()
        {
            Console.WriteLine("=== ПОКУПКА АБОНЕМЕНТА ===");
            Console.WriteLine("1. Дневной абонемент (1000 руб.)");
            Console.WriteLine("2. Семейный абонемент (2500 руб.)");
            Console.WriteLine("3. Детский абонемент (500 руб.)");
            Console.Write("Выберите тип: ");
            
            string choice = Console.ReadLine();
            string passType = "";
            
            if (choice == "1") passType = "дневной";
            else if (choice == "2") passType = "семейный";
            else if (choice == "3") passType = "детский";
            
            if (!string.IsNullOrEmpty(passType))
            {
                Console.Write("Введите телефон посетителя: ");
                string phone = Console.ReadLine();
                
                Visitor visitor = manager.FindVisitorByPhone(phone);
                if (visitor == null)
                {
                    Console.WriteLine("Посетитель не найден. Сначала зарегистрируйтесь.");
                    return;
                }
                
                bool success = manager.GetTicketBooth().SellPass(visitor, passType, passPrice);

                if (success)
                {
                    Console.WriteLine($"Абонемент '{passType}' успешно куплен!");
                    visitor.ShowTickets();
                }
                else
                {
                    Console.WriteLine("Не удалось купить абонемент. ");
                }
            }
        }
        
        public void VisitAttraction()
        {
            Console.WriteLine("=== ПОСЕЩЕНИЕ АТТРАКЦИОНА ===");
            
            Console.Write("Введите телефон посетителя: ");
            string phone = Console.ReadLine();

            VisitAttraction visitor = manager.FindVisitorByPhone(phone);
            if (visitor == null)
            {
                Console.WriteLine("Посетитель не найден.");
                return;
            }

            visitor.ShowTickets();

            Console.Write("Введите код аттракциона: ");
            if (int.TryPass(Console.ReadLine(), out int attractionId))
            {
                attractionId attraction = manager.GetAttractionById(attractionId);
                if (attraction != null && attraction.IsWorking)
                {
                    if (visitor.UseTicket(attractionId))
                    {
                        manager.RecordRide(attraction);

                        Console.WriteLine($"Добро пожаловать на {attraction.Name}!");
                        Console.WriteLine($"Продолжительность: {attraction.DuretionMinutes} мин.");
                        Console.WriteLine($"Время ожидания: примерно 5-10 минут.");
                        Console.WriteLine($"Осталось билетов: {visitor.TicketCount}");
                    }
                    else
                    {
                        Console.WriteLine("У вас нет билета на этот аттракцион.");
                    }
                }
                else
                {
                    Console.WriteLine("Аттракцион не найден или не работает.");
                }
            }
        }
        
        public void ShowParkStats()
        {
            Console.WriteLine("=== СТАТИСТИКА ПАРКА ===");
            
            var stats = manager.GetParkStats();

            Console.WriteLine($"Посетителей сегодня: {stats.visitorsCount}");
            Console.WriteLine($"Работающих аттракционов: {stats.attractionsCount}");
            Console.WriteLine($"Выручка за день: {stats.estimatedRevenue} руб.");

            Console.WriteLine("\nПопулярные аттракционы:");
            var popular = manager.GetMostPopularAttractions(3);
            foreach (var attraction in popular)
            {
                Console.WriteLine($"- {attraction.Name}");
            }

        }
        // Готовый метод - главное меню
        public void ShowMainMenu()
        {
            bool running = true;
            
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== ПАРК АТТРАКЦИОНОВ 'РАДОСТЬ' ===");
                Console.WriteLine("1. Все аттракционы");
                Console.WriteLine("2. Подобрать по возрасту");
                Console.WriteLine("3. Купить билет");
                Console.WriteLine("4. Купить абонемент");
                Console.WriteLine("5. Посетить аттракцион");
                Console.WriteLine("6. Статистика парка");
                Console.WriteLine("7. Регистрация посетителя");
                Console.WriteLine("8. Найти посетителя");
                Console.WriteLine("9. Выход");
                Console.Write("Выберите: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        ShowAllAttractions();
                        break;
                    case "2":
                        FindAttractionsForAge();
                        break;
                    case "3":
                        BuyTicket();
                        break;
                    case "4":
                        BuyPass();
                        break;
                    case "5":
                        VisitAttraction();
                        break;
                    case "6":
                        ShowParkStats();
                        break;
                    case "7":
                        RegisterVisitor();
                        break;
                    case "8":
                        FindVisitor();
                        break;
                    case "9":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
                
                if (running)
                {
                    Console.WriteLine("\nНажмите Enter...");
                    Console.ReadLine();
                }
            }
        }
        
        // Метод регистрации посетителя
        private void RegisterVisitor()
        {
            Console.WriteLine("=== РЕГИСТРАЦИЯ ПОСЕТИТЕЛЯ ===");
            
            Console.Write("ФИО: ");
            string name = Console.ReadLine();
            
            Console.Write("Дата рождения (дд.мм.гггг): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime birthDate))
            {
                Console.Write("Телефон: ");
                string phone = Console.ReadLine();
                
                Visitor visitor = new Visitor 
                { 
                    FullName = name, 
                    BirthDate = birthDate, 
                    Phone = phone 
                };
                
                manager.AddVisitor(visitor);
                Console.WriteLine($"Посетитель зарегистрирован. ID: {visitor.Id}");
                visitor.ShowVisitorInfo();
            }
            else
            {
                Console.WriteLine("Неверный формат даты");
            }
        }
        
        // Метод поиска посетителя
        private void FindVisitor()
        {
            Console.Write("Введите телефон посетителя: ");
            string phone = Console.ReadLine();
            
            Visitor visitor = manager.FindVisitorByPhone(phone);
            if (visitor != null)
            {
                visitor.ShowVisitorInfo();
            }
            else
            {
                Console.WriteLine("Посетитель не найден");
            }
        }
    }
}