using System;

public class Program
{
    public static void Main(string[] args)
    {
        int[] toSort = {10, 13, 4, 22, 5, 16};
        SortAscending(toSort);
    }

    public static void SortAscending(int[] sortArray)
    {
        int placeholder;
        bool sorted = false;
        while (sorted == false)
        {
            sorted = true;
            for (int i = 0; i < ArrayLength(sortArray) - 1; i++)
            {
                if (sortArray[i] > sortArray[i + 1])
                {
                    placeholder = sortArray[i];
                    sortArray[i] = sortArray[i + 1];
                    sortArray[i + 1] =placeholder;
                    sorted = false;
                }
            }
        }
        for (int i = 0; i < ArrayLength(sortArray); i++)
        {
            Console.WriteLine(sortArray[i]);
        }
    }

    public static int ArrayLength(int[] sortArray)
    {
        int sum = 0;
        foreach (int n in sortArray)
        {
            sum++;
        }
        return sum;
    }
}