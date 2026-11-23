using System.Security.Cryptography;

Player p1 = new Player();
Deck d1 = new Deck();
d1.NewDeck();


for (int i = 0; i < d1.DeckSize; i++)
{
    
    Console.WriteLine(d1.DeckOrder[i]);
    if (i == 1)
    {
        
    }
}



// Console.WriteLine(p1.Score);
// Console.WriteLine(p1.Points);
// Console.WriteLine(p1.Mult);

Console.ReadLine();

// Sun c1 = new Sun();
// Star c2 = new Star();
// Death c3 = new Death();
// c3.Invoke();
// c3.Use(p1);
// c2.Use(p1);
// c1.Use(p1);