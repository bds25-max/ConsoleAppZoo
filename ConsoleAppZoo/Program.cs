using ConsoleAppZoo;

static void Lifezoo(string[] args)
{
    Animals[] zoo = new Animals[4];

    zoo[0] = new Beaver("Бобёр");
    zoo[1] = new Duck("Утка");
    zoo[2] = new Elephant("Слон");
    zoo[3] = new Crocodile("Крокодил");

    Worker worker = new Worker();

    Console.WriteLine("1 - покормить");
    Console.WriteLine("2 - напугать");
    Console.WriteLine("3 - прогулка");

    int choice = int.Parse(Console.ReadLine());

    if (choice == 1)
    {
        worker.FeedAll(zoo);
    }
    else if (choice == 2)
    {
        worker.ScareAll(zoo);
    }
    else if (choice == 3)
    {
        worker.WalkAll(zoo);
    }
}
Lifezoo(args);