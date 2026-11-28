internal class Lasagna
{
    private const int OneLayerPreparingTime = 2;

    // TODO: define the 'ExpectedMinutesInOven()' method
    public static int ExpectedMinutesInOven() => 40;

    // TODO: define the 'RemainingMinutesInOven()' method
    public static int RemainingMinutesInOven(int actualCookingTime) => ExpectedMinutesInOven() - actualCookingTime;

    // TODO: define the 'PreparationTimeInMinutes()' method
    public static int PreparationTimeInMinutes(int layersCount) => layersCount * OneLayerPreparingTime;

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public static int ElapsedTimeInMinutes(int layersAdded, int actualCookingTime) => PreparationTimeInMinutes(layersAdded) + actualCookingTime;

}
