Player p1 = new Player();
Card c1 = new Sun();
c1.Use(p1);

Console.WriteLine(p1.Score);
Console.WriteLine(p1.Points);
Console.WriteLine(p1.Mult);

Console.ReadLine();