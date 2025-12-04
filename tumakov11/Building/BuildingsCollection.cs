namespace tumakov11.Building
{
    public class BuildingsCollection
    {
        private readonly Building[] _buildings = new Building[10];

        //Индексатор для доступа к зданиям по индексу
        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= _buildings.Length)
                    throw new IndexOutOfRangeException("Неверный индекс здания");

                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= _buildings.Length)
                    throw new IndexOutOfRangeException("Неверный индекс здания");

                _buildings[index] = value;
            }
        }

        //Метод для печати всех зданий
        public void PrintAllBuildings()
        {
            for (int i = 0; i < _buildings.Length; i++)
            {
                if (_buildings[i] != null)
                {
                    Console.WriteLine($"Здание #{i + 1}:");
                    _buildings[i].PrintBuildingDetails();
                }
            }
        }
    }
}
