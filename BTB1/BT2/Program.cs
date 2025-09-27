using System;

class ArrayProcessor
{
    private int[] arr = Array.Empty<int>();

    public int Length
    {
        get { return arr.Length; }
    }

    // Nhập mảng
    public void Input()
    {
        Console.Write("Nhap so phan tu cua mang: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = int.Parse(Console.ReadLine() ?? "0");
        }
    }

    // Hiển thị mảng
    public void Display()
    {
        Console.WriteLine("Mang hien tai: " + string.Join(" ", arr));
    }

    // Bubble Sort
    public void BubbleSort()
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    // Quick Sort
    public void QuickSort(int left, int right)
    {
        int i = left, j = right;
        int pivot = arr[(left + right) / 2];

        while (i <= j)
        {
            while (arr[i] < pivot) i++;
            while (arr[j] > pivot) j--;
            if (i <= j)
            {
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
                i++;
                j--;
            }
        }

        if (left < j)
            QuickSort(left, j);
        if (i < right)
            QuickSort(i, right);
    }

    // Linear Search
    public int LinearSearch(int key)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == key)
                return i;
        }
        return -1;
    }

    // Binary Search
    public int BinarySearch(int key)
    {
        int left = 0, right = arr.Length - 1;
        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (arr[mid] == key) return mid;
            if (arr[mid] < key) left = mid + 1;
            else right = mid - 1;
        }
        return -1;
    }
}

class Program
{
    static void Main()
    {
        ArrayProcessor ap = new ArrayProcessor();
        int choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Nhap mang");
            Console.WriteLine("2. Hien thi mang");
            Console.WriteLine("3. Sap xep Bubble Sort");
            Console.WriteLine("4. Sap xep Quick Sort");
            Console.WriteLine("5. Tim kiem tuyen tinh (Linear Search)");
            Console.WriteLine("6. Tim kiem nhi phân (Binary Search)");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");
            choice = int.Parse(Console.ReadLine() ?? "0");

            switch (choice)
            {
                case 1:
                    ap.Input();
                    break;
                case 2:
                    ap.Display();
                    break;
                case 3:
                    ap.BubbleSort();
                    Console.WriteLine("Đa sap xep bang Bubble Sort.");
                    ap.Display();
                    break;
                case 4:
                    ap.QuickSort(0, ap.Length - 1);
                    Console.WriteLine("Đa sap xep bang Quick Sort.");
                    ap.Display();
                    break;
                case 5:
                    Console.Write("Nhap so can tim: ");
                    int key1 = int.Parse(Console.ReadLine() ?? "0");
                    int pos1 = ap.LinearSearch(key1);
                    if (pos1 == -1) Console.WriteLine("Khong tim thay!");
                    else Console.WriteLine($"Tim thay tai vi tri {pos1}");
                    break;
                case 6:
                    Console.Write("Nhap so can tim: ");
                    int key2 = int.Parse(Console.ReadLine() ?? "0");
                    int pos2 = ap.BinarySearch(key2);
                    if (pos2 == -1) Console.WriteLine("Khong tim thay!");
                    else Console.WriteLine($"Tim thay tai vi tri {pos2}");
                    break;
                case 0:
                    Console.WriteLine("Thoat chuong trinh.");
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le.");
                    break;
            }
        } while (choice != 0);
    }
}
