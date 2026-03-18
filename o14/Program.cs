using o14;
internal class Program
{
    private static void Main(string[] args)
    {
        Player player = new Player();
        player.TakeDamage(5);
        player.Heal(10);
    }
}