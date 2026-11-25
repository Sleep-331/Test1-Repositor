using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int hp = 10;
        int attack = 5;
        int enemyHp = 20;
        int choice;

        do
        {
            Console.WriteLine("=== POSTAĆ ===");
            Console.WriteLine($"HP: {hp}");
            Console.WriteLine($"Atak: {attack}\n");

            Console.WriteLine("=== PRZECIWNIK ===");
            Console.WriteLine($"HP: {enemyHp}\n");

            Console.WriteLine("1 - Leczenie");
            Console.WriteLine("2 - Trening");
            Console.WriteLine("3 - Atak na przeciwnika");
            Console.WriteLine("0 - Zakończ program");
            Console.Write("> ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out choice))
            {
                if (choice == 1)
                {
                    hp++;
                    Console.WriteLine($"Leczenie! HP zwiększone do {hp}.\n");
                }
                else if (choice == 2)
                {
                    attack++;
                    Console.WriteLine($"Trening! Atak zwiększony do {attack}.\n");
                }
                else if (choice == 3)
                {
                    enemyHp = enemyHp - attack;
                    Console.WriteLine("Atakujesz przeciwnika!");

                    if (enemyHp <= 0)
                    {
                        Console.WriteLine("Przeciwnik został pokonany!\n");
                    }
                    else
                    {
                        Console.WriteLine($"Przeciwnik posiada jeszcze {enemyHp} HP.\n");
                    }
                }
                else if (choice == 0)
                {
                    Console.WriteLine("Koniec programu.");
                }
                else
                {
                    Console.WriteLine("Nieprawidłowa komenda!\n");
                }
            }
            else
            {
                Console.WriteLine("Nieprawidłowa komenda!\n");
            }
        } while (choice != 0);
    }
}