using System;

static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        //throw new NotImplementedException("Please implement the (static) AssemblyLine.SuccessRate() method");
        double successRate;
        if (speed > 0 && speed < 5)
        {
            successRate = 1;
        }
        else if (speed > 4 && speed < 9)
        {
            successRate = 0.9;
        }
        else if (speed == 9)
        {
            successRate = 0.8;
        }
        else if (speed == 10)
        {
            successRate = 0.77;
        }
        else
        {
            successRate = 0;
        }
        return successRate;
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        //throw new NotImplementedException("Please implement the (static) AssemblyLine.ProductionRatePerHour() method");
        int carsProduced = 221 * speed;
        double hourlyRate = carsProduced * AssemblyLine.SuccessRate(speed);
        return hourlyRate;
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        //throw new NotImplementedException("Please implement the (static) AssemblyLine.WorkingItemsPerMinute() method");
        double carsPerMinute = AssemblyLine.ProductionRatePerHour(speed) / 60;
        return (int)carsPerMinute;
    }
}
