using Lab3;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        const int size = 40000;
        int[] array = generateRandomArray(size);

        Thread bubbleThread = new Thread(() => Sort("Buble", BubbleSort, array));
        Thread shellThread = new Thread(() => Sort("Shell", ShellSort, array));
        Thread quickThread = new Thread(() => Sort("Quick", QuickSortWrapper, array));

        bubbleThread.Start();
        shellThread.Start();
        quickThread.Start();

        bubbleThread.Join();
        shellThread.Join();
        quickThread.Join();

        Console.WriteLine("Sorting finished. Check TimeResult.txt");

        static int[] generateRandomArray(int size)
        {
            Random rand = new Random();

            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = rand.Next(-5000, 5000);
            }

            return arr;
        }

        static void Sort(string name, Action<int[]> sortMethod, int[] source)
        {
            int[] arr = (int[])source.Clone();

            Stopwatch sw = Stopwatch.StartNew();
            sortMethod(arr);
            sw.Stop();

            string result = $"{name} sort: {sw.ElapsedMilliseconds} ms";
            Console.WriteLine(result);
            TimeLogger.Instance.Write(result);
        }

        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    }
                }
            }
        }

        static void ShellSort(int[] arr)
        {
            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                        arr[j] = arr[j - gap];
                    arr[j] = temp;
                }
            }
        }

        static void QuickSortWrapper(int[] arr)
        {
            QuickSort(arr, 0, arr.Length - 1);
        }

        static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSort(arr, low, pi - 1);
                QuickSort(arr, pi + 1, high);
            }
        }

        static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }

            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
            return i + 1;
        }
    }
}