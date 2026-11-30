Player p1 = new Player();
Deck d1 = new Deck();
int x = 1;
while (x ==1)
{
    d1.NewDeck();
    for (int i = 0; i < d1.DeckSize; i++)
{
    Console.WriteLine(d1.DeckOrder[i]);
    if (d1.DeckOrder[i] == 1)
    {
        
        Sun c1 = new Sun();
        c1.Use(p1);
    }
    else if (d1.DeckOrder[i] == 2)
    {
        Star c1 = new Star();
        c1.Use(p1);
    }
    else if (d1.DeckOrder[i] == 3)
    {
        Death c1 = new Death();
        c1.Use(p1);
    }
    

}
Console.ReadLine();
x++;
}
Console.WriteLine(p1.Score);
Console.WriteLine(p1.Points);
Console.WriteLine(p1.Mult);



// d1.NewDeck();
// for (int i = 0; i < d1.DeckSize; i++)
// {
    
//     Console.WriteLine(d1.DeckOrder[i]);
//     // if (i == 1)
//     // {
        
//     // }
// }



// Console.WriteLine(p1.Score);
// Console.WriteLine(p1.Points);
// Console.WriteLine(p1.Mult);

// Sun c1 = new Sun();
// Star c2 = new Star();
// Death c3 = new Death();
// c3.Invoke();
// c3.Use(p1);
// c2.Use(p1);
// c1.Use(p1);
Console.ReadLine();