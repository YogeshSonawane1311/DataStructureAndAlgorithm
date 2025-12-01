using System;
using DataStructureAndAlgorithm;
using SortingAlgo;
class Program : ArrayOperation
{
    static void Main(string[] args)
    {
        int[] arr = { 21, 2, 34, 4, 2 };
        //int size;
        //size = Convert.ToInt32(Console.ReadLine());
        //int[] arr = SetArrayValue(size);
        //BubbleSort obj = new BubbleSort(arr);
        //SelectionSort obj = new SelectionSort(arr);
        //InsertionSort obj = new InsertionSort(arr);

        MergeSort obj = new MergeSort(arr);
        //QuickSort obj = new QuickSort(arr);
        //RadixSort obj = new RadixSort(arr);
        //CountingSort obj = new CountingSort(arr);
        //SearchingAlogrithm search = new SearchingAlogrithm();
        //int index = search.LinearSearch(arr, 41);
        //Console.WriteLine(index);
        //int b = search.BinarySearch(arr,68);
        //Console.WriteLine(b);
        PrintArr(arr);
    }
}