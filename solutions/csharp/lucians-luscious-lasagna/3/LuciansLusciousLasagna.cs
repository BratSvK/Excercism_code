public class Lasagna
{
    private const int OneLayerPreparingTime = 2;

    // TODO: define the 'ExpectedMinutesInOven()' method
    public  int ExpectedMinutesInOven() => 40;

    // TODO: define the 'RemainingMinutesInOven()' method
    public  int RemainingMinutesInOven(int actualCookingTime) => ExpectedMinutesInOven() - actualCookingTime;

    // TODO: define the 'PreparationTimeInMinutes()' method
    public  int PreparationTimeInMinutes(int layersCount) => layersCount * OneLayerPreparingTime;

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public  int ElapsedTimeInMinutes(int layersAdded, int actualCookingTime) => PreparationTimeInMinutes(layersAdded) + actualCookingTime;

}
