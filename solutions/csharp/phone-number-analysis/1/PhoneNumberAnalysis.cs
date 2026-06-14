using System;

public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        //throw new NotImplementedException($"Please implement the (static) PhoneNumber.Analyze() method");
        string newYork = phoneNumber.Substring(0, 3);
        bool IsNewYork = (Convert.ToInt32(newYork) == 212);
        string fakeNumber = phoneNumber.Substring(4, 3);
        bool IsFake = (Convert.ToInt32(fakeNumber) == 555);
        string LocalNumber = phoneNumber.Substring(8, 4);
        return (IsNewYork, IsFake, LocalNumber);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        //throw new NotImplementedException($"Please implement the (static) PhoneNumber.IsFake() method");
        return phoneNumberInfo.IsFake;
    }
}
