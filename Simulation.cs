using WebApplication3.Models;

namespace WebApplication3
{
    public class Simulation
    {
        private const int MaxEnergy = 200;
        private const int MaxResource = 100;
        private const int MaxCycles = 10;
        private const int Wear = 12;

        public Station Station { get; } = new();
        public List<string> Events { get; } = new();

        public List<Modul> Moduls { get; } = new()
        {
            new Modul { Id = 1, Name = "Генератор энергии", Description = "Вырабатывает энергию", Energy = 80 },
            new Modul { Id = 2, Name = "Система производства кислорода", Description = "Производит кислород", Energy = 20, Production = 15 },
            new Modul { Id = 3, Name = "Система очистки воды", Description = "Производит воду", Energy = 20, Production = 15 },
            new Modul { Id = 4, Name = "Модуль производства продовольствия", Description = "Производит еду", Energy = 15, Production = 14 },
            new Modul { Id = 5, Name = "Ремонтный модуль", Description = "Позволяет ремонтировать модули", Energy = 10 }
        };

        public void Log(string message) => Events.Add($"Цикл {Station.GameCycle}: {message}");

        public List<string> NextCycle()
        {
            Station.GameCycle++;
            var start = Events.Count;
            var generatorFactor = RandomEvent();

            var generator = Moduls[0];
            var generated = generator.Status == "Active" ? generator.Energy * generator.State / 100 * generatorFactor / 100 : 0;
            Station.Energy = Math.Min(MaxEnergy, Station.Energy + generated);
            Log($"Выработано энергии: {generated}");

            var worked = new List<Modul>();
            if (generator.Status == "Active") worked.Add(generator);

            foreach (var modul in Moduls.Skip(1).Where(m => m.Status == "Active"))
            {
                if (Station.Energy < modul.Energy)
                {
                    Log($"{modul.Name}: не хватило энергии");
                    continue;
                }

                Station.Energy -= modul.Energy;
                worked.Add(modul);
                var amount = modul.Production * modul.State / 100;

                if (modul.Id == 2) Station.Oxygen += amount;
                if (modul.Id == 3) Station.Water += amount;
                if (modul.Id == 4) Station.Food += amount;
            }

            Station.Oxygen = Math.Clamp(Station.Oxygen - Station.Persons * 2, 0, MaxResource);
            Station.Water = Math.Clamp(Station.Water - Station.Persons * 2, 0, MaxResource);
            Station.Food = Math.Clamp(Station.Food - Station.Persons * 2, 0, MaxResource);

            foreach (var modul in worked) Damage(modul, Wear);

            if (Station.Oxygen == 0 || Station.Water == 0 || Station.Food == 0)
                Station.Status = "Failed";
            else if (Station.GameCycle >= MaxCycles)
                Station.Status = "Completed";

            Log($"Итог: энергия {Station.Energy}, кислород {Station.Oxygen}, вода {Station.Water}, еда {Station.Food}, статус {Station.Status}");

            return Events.Skip(start).ToList();
        }

        private void Damage(Modul modul, int value)
        {
            if (modul.State == 0) return;

            modul.State = Math.Max(0, modul.State - value);

            if (modul.State == 0)
            {
                modul.Status = "Broken";
                Log($"{modul.Name} полностью вышел из строя");
            }
        }

        private int RandomEvent()
        {
            if (Random.Shared.Next(100) >= 45) return 100;

            var value = Random.Shared.Next(8, 16);

            switch (Random.Shared.Next(4))
            {
                case 0:
                    var modul = Moduls[Random.Shared.Next(4)];
                    var damage = Random.Shared.Next(20, 41);
                    Log($"Метеорит повредил модуль «{modul.Name}» на {damage}");
                    Damage(modul, damage);
                    return 100;
                case 1:
                    Station.Oxygen = Math.Max(0, Station.Oxygen - value);
                    Log($"Утечка кислорода: -{value}");
                    return 100;
                case 2:
                    Station.Water = Math.Max(0, Station.Water - value);
                    Log($"Прорыв трубы, потеряно воды: {value}");
                    return 100;
                default:
                    Log("Солнечная буря: генератор в этом цикле работает на 50%");
                    return 50;
            }
        }
    }
}
