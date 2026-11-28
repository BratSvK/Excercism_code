class RemoteControlCar
{
    private const int MetersPerDrive = 20;
    private const int BatteryDrainPerDrive = 1;

    private int _drivenMeters;
    private double _batteryLife;

    public RemoteControlCar()
    {
        _drivenMeters = 0;
        _batteryLife = 100.0;
    }

    private bool IsBatteryEmpty => _batteryLife <= 0.0;

    public string DistanceDisplay() => $"Driven {_drivenMeters} meters";

    public string BatteryDisplay() => IsBatteryEmpty ? "Battery empty" : $"Battery at {_batteryLife}%";

    public void Drive()
    {
        if (IsBatteryEmpty)
        {
            return;
        }

        _batteryLife -= BatteryDrainPerDrive;
        _drivenMeters += MetersPerDrive;
    }

    public static RemoteControlCar Buy() => new();
}
