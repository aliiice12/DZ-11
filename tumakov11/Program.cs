using System;
using tumakov11.BankTransaction;
using tumakov11.Building;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 13.1");
            BankAccount alexeyAccount = Creator.CreateAccount("чековый", "Алексей Петров", 1000m);
            BankAccount olgaAccount = Creator.CreateAccount("депозитный", "Ольга Иванова", 500m);
            alexeyAccount.Transfer(olgaAccount, 300m);
            alexeyAccount.Holder = "Сергей Смирнов";
            Console.WriteLine($"Новый владелец чека: {alexeyAccount.Holder}, Баланс: {alexeyAccount.Balance}");
            Console.WriteLine($"Получатель Ольга Ивановна, Баланс: {olgaAccount.Balance}");

            Console.WriteLine("Упражнение 13.2");
            BankAccount myAccount = new("123456", "текущий", "Иван Иванов", 1000m);
            myAccount.AddTransaction(new BankTransaction(DateTime.Now, 500m, "Пополнение"));
            BankTransaction firstTransaction = myAccount[0];
            Console.WriteLine($"Первая транзакция: сумма {firstTransaction.Sum}, дата {firstTransaction.TransactionDate}");

            Console.WriteLine("Домашнее задание 13.1 ");
            try
            {
                var myBuilding = new Building(
                    height: 30.0,      
                    floors: 10,        
                    apartmentsTotal: 100,
                    entrances: 2);   

                myBuilding.PrintBuildingDetails();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }

            Console.WriteLine("Упражнение 14.1");
            var buildingsCollection = new BuildingsCollection();
            buildingsCollection[0] = new Building(height: 30.5, floors: 8, apartmentsTotal: 120, entrances: 3);
            buildingsCollection[1] = new Building(height: 45.0, floors: 12, apartmentsTotal: 180, entrances: 4);
            buildingsCollection.PrintAllBuildings();

            Console.WriteLine("Домашнее задание 13.2");
            var account = new BankAccount("RU123456789", "Current", "Иван Петров", 1000m);
            account.DumpToScreen(); 
            var otherAccount = new BankAccount("RU987654321", "Savings", "Анна Иванова", 500m);
            account.Transfer(otherAccount, 200m);

            Console.WriteLine("Домашнее задание 14.1 ");
            Type buildingType = typeof(Building);
            object[] attributes = buildingType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            if (attributes.Length > 0 && attributes[0] is DeveloperInfoAttribute info)
            {
                Console.WriteLine($"Разработчик: {info.DeveloperName}");
                Console.WriteLine($"Организация: {info.Organization}");
            }
            else
            {
                Console.WriteLine("Атрибут не найден");
            }
        }

    }
}