using System;

class BinarySearchRecursiv
{
    public static bool BinarySearch(int[] arr, int valu, int left, int righte)
    {
        if (left > righte)
        {
            return false;
        }
        int mid = left + (righte - left) / 2;
        if (arr[mid] == valu)
        {
            return true;
        }
        if (arr[mid] < valu)
        {
            return BinarySearch(arr, valu, mid + 1, righte);
        }
        else
        {
            return BinarySearch(arr, valu, left, mid - 1);
        }
    }
}

class Program
{
    static void Main()
    {
        int[] sortedArray = { 2, 4, 6, 8, 10, 12, 14 };

        int[] testValues = { 4, 7, 10, 1, 14, 15 };

        foreach (int value in testValues)
        {
            bool found = BinarySearchRecursiv.BinarySearch(sortedArray, value, 0, sortedArray.Length - 1);
            Console.WriteLine($"Value {value} found: {found}");
        }
    }
}