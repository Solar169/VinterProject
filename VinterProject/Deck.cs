using System.Runtime.CompilerServices;

public class Deck
{
    public int DeckSize = 10;

    public List<int> DeckOrder = [];
    // 1 = sun, 2 = star, 3 = death

    public void NewDeck()
    {
        int i;
        for (i = 0; i < DeckSize; i++)
        {



            int newCard = Random.Shared.Next(1,4);

            DeckOrder.Add(newCard);

            if (newCard == 1)
            {
                Console.WriteLine("added the sun card");
            }

            else if (newCard == 2)
            {
                // Star c1 = new Star();
                Console.WriteLine("added the star card");
            }

            else if (newCard == 3)
            {
                // Death c2 = new Death();
                Console.WriteLine("added the death card");
            }

        }
    }

}