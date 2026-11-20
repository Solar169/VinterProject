public class Card
{
    public void Use(Player target)
    {
        target.Points += 10;
        target.Mult += 1.1f;
    }

}