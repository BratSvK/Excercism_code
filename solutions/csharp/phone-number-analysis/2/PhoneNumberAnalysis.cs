using System;

public static class PhoneNumber
{
    private const int NYDigists = 212;
    private const int FakeDigigts = 555;
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        var segments = phoneNumber.Split('-');
        var isNewYork = segments[0].Equals(NYDigists.ToString());
        var isFake = segments[1].Equals(FakeDigigts.ToString());

        return (isNewYork, isFake, segments[2]);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
    }
}
