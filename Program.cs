
using System;

namespace Lab9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ComputerFacade computer = new ComputerFacade();

            Console.WriteLine("=== Демонстрация работы компьютера ===");
            computer.TurnOn();

            Console.WriteLine("\n--- Работа с программами ---");
            computer.StartProgram("Блокнот");
            computer.StartProgram("Калькулятор");

            Console.WriteLine("\n--- Выключение компьютера ---");
            computer.TurnOff();

            Console.ReadKey();
        }
    }

    class PowerSupply
    {
        public void SupplyPower()
        {
            Console.WriteLine("Блок питания: подача напряжения");
        }

        public void CutPower()
        {
            Console.WriteLine("Блок питания: отключение напряжения");
        }
    }

    class CPU
    {
        public void Initialize()
        {
            Console.WriteLine("Процессор: инициализация");
        }

        public void ExecuteBIOS()
        {
            Console.WriteLine("Процессор: выполнение BIOS");
        }

        public void LoadOS()
        {
            Console.WriteLine("Процессор: загрузка операционной системы");
        }

        public void ExecuteProgram(string programName)
        {
            Console.WriteLine($"Процессор: выполнение программы '{programName}'");
        }

        public void Shutdown()
        {
            Console.WriteLine("Процессор: завершение работы");
        }
    }

    class Memory
    {
        public void LoadBIOS()
        {
            Console.WriteLine("Память: загрузка BIOS");
        }

        public void LoadOS()
        {
            Console.WriteLine("Память: загрузка ОС в оперативную память");
        }

        public void LoadProgram(string programName)
        {
            Console.WriteLine($"Память: загрузка программы '{programName}' в RAM");
        }

        public void Clear()
        {
            Console.WriteLine("Память: очистка оперативной памяти");
        }
    }

    class HardDrive
    {
        public void ReadBootSector()
        {
            Console.WriteLine("Жесткий диск: чтение загрузочного сектора");
        }

        public void ReadOSFiles()
        {
            Console.WriteLine("Жесткий диск: чтение файлов ОС");
        }

        public void ReadProgram(string programName)
        {
            Console.WriteLine($"Жесткий диск: чтение файлов программы '{programName}'");
        }
    }

    class OperatingSystem
    {
        public void Boot()
        {
            Console.WriteLine("ОС: запуск системы");
        }

        public void InitializeServices()
        {
            Console.WriteLine("ОС: инициализация служб");
        }

        public void StartProgram(string programName)
        {
            Console.WriteLine($"ОС: запуск программы '{programName}'");
        }

        public void Shutdown()
        {
            Console.WriteLine("ОС: завершение работы");
        }
    }

    class ComputerFacade
    {
        private PowerSupply _powerSupply;
        private CPU _cpu;
        private Memory _memory;
        private HardDrive _hardDrive;
        private OperatingSystem _os;

        public ComputerFacade()
        {
            _powerSupply = new PowerSupply();
            _cpu = new CPU();
            _memory = new Memory();
            _hardDrive = new HardDrive();
            _os = new OperatingSystem();
        }

        public void TurnOn()
        {
            Console.WriteLine(">>> ВКЛЮЧЕНИЕ КОМПЬЮТЕРА <<<");
            _powerSupply.SupplyPower();
            _cpu.Initialize();
            _cpu.ExecuteBIOS();
            _memory.LoadBIOS();
            _hardDrive.ReadBootSector();
            _hardDrive.ReadOSFiles();
            _memory.LoadOS();
            _cpu.LoadOS();
            _os.Boot();
            _os.InitializeServices();
            Console.WriteLine("Компьютер готов к работе!");
        }

        public void StartProgram(string programName)
        {
            Console.WriteLine($">>> ЗАПУСК ПРОГРАММЫ: {programName} <<<");
            _hardDrive.ReadProgram(programName);
            _memory.LoadProgram(programName);
            _cpu.ExecuteProgram(programName);
            _os.StartProgram(programName);
            Console.WriteLine($"Программа '{programName}' запущена!");
        }

        public void TurnOff()
        {
            Console.WriteLine(">>> ВЫКЛЮЧЕНИЕ КОМПЬЮТЕРА <<<");
            _os.Shutdown();
            _cpu.Shutdown();
            _memory.Clear();
            _powerSupply.CutPower();
            Console.WriteLine("Компьютер выключен!");
        }
    }
}