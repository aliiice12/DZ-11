using System;
using tumakov11.Attribute;
namespace tumakov11.Building
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DeveloperInfoAttribute : System.Attribute
    {
        public string DeveloperName { get; }
        public string Organization { get; }

        public DeveloperInfoAttribute(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
        }
    }
    [DeveloperInfo(developerName: "Иван Петров", organization: "Строительная компания")]
    public class Building
    {
        private static long lastBuildingId = 100_000_000L;
        public long BuildingId { get; }
        public double Height { get; set; } //высота дома
        public int Floors { get; set; } //этажи
        public int ApartmentsTotal { get; set; } //квартиры 
        public int Entrances { get; set; } //подъезды
        public Building(double height, int floors, int apartmentsTotal, int entrances)
        {
            BuildingId = GenerateBuildingId();
            Height = height;
            Floors = floors;
            ApartmentsTotal = apartmentsTotal;
            Entrances = entrances;
        }

        //Генерация уникального ID
        private long GenerateBuildingId()
        {
            return Interlocked.Increment(ref lastBuildingId);
        }

        //Метод для расчета средней высоты этажа
        public double GetAverageFloorHeight()
        {
            if (Floors <= 0 || Height <= 0)
                throw new InvalidOperationException("Нельзя рассчитать высоту этажа");

            return Height / Floors;
        }

        //Метод для расчета числа квартир в подъезде
        public int GetApartmentsPerEntrance()
        {
            if (Entrances <= 0 || ApartmentsTotal <= 0)
                throw new InvalidOperationException("Недостаточно данных для расчета");

            return ApartmentsTotal / Entrances;
        }

        //Метод для расчета числа квартир на этаже
        public int GetApartmentsPerFloor()
        {
            var entranceApartments = GetApartmentsPerEntrance();
            if (Floors <= 0 || entranceApartments <= 0)
                throw new InvalidOperationException("Ошибка при расчете количества квартир на этаж");

            return entranceApartments / Floors;
        }
        public void PrintBuildingDetails()
        {
            Console.WriteLine($"Уникальный номер здания: {BuildingId}");
            Console.WriteLine($"Высота здания: {Height} м");
            Console.WriteLine($"Количество этажей: {Floors}");
            Console.WriteLine($"Всего квартир: {ApartmentsTotal}");
            Console.WriteLine($"Количество подъездов: {Entrances}");
            Console.WriteLine($"Средняя высота этажа: {GetAverageFloorHeight()} м");
            Console.WriteLine($"Квартиры в подъезде: {GetApartmentsPerEntrance()}");
            Console.WriteLine($"Квартира на этаже: {GetApartmentsPerFloor()}");
        }

        
    }
}
