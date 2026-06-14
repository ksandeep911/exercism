using System;

public static class DifferenceOfSquares
{
    public static int CalculateSquareOfSum(int max)
    {
        //throw new NotImplementedException("You need to implement this function.");
        int totalSum = 0;
        for (int i = 1; i <= max; i++)
        {
            totalSum += i;
        }
        return (int) Math.Pow(totalSum, 2);
    }

    public static int CalculateSumOfSquares(int max)
    {
        //throw new NotImplementedException("You need to implement this function.");
        int totalSum = 0;
        for (int i = 1; i <= max; i++)
        {
            totalSum += (int) Math.Pow(i, 2);
        }
        return totalSum;
    }

    public static int CalculateDifferenceOfSquares(int max)
    {
        //throw new NotImplementedException("You need to implement this function.");
        int squareOfSum = CalculateSquareOfSum(max);
        int sumOfSquares = CalculateSumOfSquares(max);
        int differenceOfSquares = squareOfSum - sumOfSquares;
        return differenceOfSquares;
    }
}