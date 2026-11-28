static class AssemblyLine
{
    const int _productionPerHour = 221;
    
    public static double SuccessRate(int speed)
    {
        double rate = 0;

        if (speed <= 0)
        {
            rate = 0;
        }
        else if (speed < 5)
        {
            rate = 1.0;
        }
        else if (speed >= 5 && speed < 9)
        {
            rate = 0.9;
        }
        else if (speed == 9)
        {
            rate = 0.8;
        }
        else if (speed == 10)
        {
            rate = 0.77;
        }

        return rate;
    }

    //public static double SuccessRateBetter(int speed)
    //{
    //    int[][] ranges =
    //    [
    //        [1, 2, 3, 4],
    //        [5, 6, 7, 8],
    //        [9],
    //        [10]
    //    ];

    //    double[] rates = [1, 0.9, 0.8, 0.77];

    //    int rangeIndex = 0;
    //    for (int i = 0; i < rates.Length; i++)
    //    {
    //        int maxRange = ranges[i].Max();
    //        if (speed > maxRange)
    //        {
    //            continue;
    //        }

    //        rangeIndex = i;
    //        break;
    //    }

    //    return speed == 0 ? 0 : rates[rangeIndex];
    //}

    public static double ProductionRatePerHour(int speed) => _productionPerHour * speed * SuccessRate(speed);

    public static int WorkingItemsPerMinute(int speed) => (int)ProductionRatePerHour(speed) / 60;
}
