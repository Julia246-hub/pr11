using System;
using System.Threading;

namespace AnimalFeeding
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаём 7 животных
            for (int i = 1; i <= 7; i++)
            {
                Animal animal = new Animal(i);
            }

            // Ждём, пока все животные не закончат есть
            // Чтобы программа не закрылась сразу, добавим ожидание:
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }

    class Animal
    {
        // Семафор: максимум 4 животных одновременно на поляне
        static Semaphore sem = new Semaphore(4, 4);

        // Счетчик насытившихся животных 
        static int fedCount = 0;
        static object locker = new object(); // для синхронизации доступа к fedCount

        Thread myThread;
        int hunger = 3; // сколько порций нужно съесть (степень сытости)
        int id;         // номер животного

        public Animal(int id)
        {
            this.id = id;
            myThread = new Thread(Eat);
            myThread.Name = $"Животное {id}";
            myThread.Start();
        }

        public void Eat()
        {
            while (hunger > 0)
            {
                // Ждём разрешения войти на поляну
                sem.WaitOne();

                Console.WriteLine($"{Thread.CurrentThread.Name} заходит на поляну. Осталось съесть: {hunger} порций.");

                // Симуляция еды (животное ест одну порцию)
                Thread.Sleep(800);  // время на приём одной порции
                hunger--;

                Console.WriteLine($"{Thread.CurrentThread.Name} съело порцию. Теперь голод: {hunger}. Покидает поляну.");

                // Освобождаем место на поляне
                sem.Release();

                // Если животное ещё голодно, оно подождёт немного перед новой попыткой зайти
                if (hunger > 0)
                    Thread.Sleep(500);
            }

            // Животное насытилось
            Console.WriteLine($"{Thread.CurrentThread.Name} полностью наелось и ушло навсегда.");

            // Увеличиваем счётчик насытившихся (безопасно, через lock)
            lock (locker)
            {
                fedCount++;
                if (fedCount == 7)
                {
                    Console.WriteLine("\n*** Все животные наелись! ***\n");
                }
            }
        }
    }
}