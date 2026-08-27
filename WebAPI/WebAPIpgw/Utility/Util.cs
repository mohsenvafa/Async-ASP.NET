namespace WebAPIpgw.Utility;

public static class Util
{
    private static readonly Random random = new();
    private static int _delayMin = 500;
    private static int _delayMax = 1500;

    public static void Initialize(int delayMin, int delayMax)
    {
        _delayMin = delayMin;
        _delayMax = delayMax;
    }

    public static int GetDelay()
    {
        return random.Next(_delayMin, _delayMax);
    }
}