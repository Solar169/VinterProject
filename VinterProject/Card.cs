public class Card
{
    public float x = 0;
    public float y = 0;

    public int z = 0;
    public void Use(Player target)
    {
        target.Points += x;
        target.Mult += y;
    }

    public void Invoke_Used(Player target)
    {
        target.Invokes -= z;
    }

    
}