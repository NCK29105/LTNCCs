using System;

class BaseConverter
{
    // Hàm chuyển đổi hệ cơ số
    public static string ConvertBase(string input, int fromBase, int toBase)
    {
        // B1: đổi input -> số thập phân
        int decimalValue = Convert.ToInt32(input, fromBase);

        // B2: đổi từ thập phân sang hệ mong muốn
        return Convert.ToString(decimalValue, toBase).ToUpper();
    }
}

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("===== CHUONG TRINH CHUYEN ĐOI HE CO SO =====");
            Console.WriteLine("1. Nhap tu Binary (2)");
            Console.WriteLine("2. Nhap tu Decimal (10)");
            Console.WriteLine("3. Nhap tu Hexadecimal (16)");
            Console.Write("Chon he co so đau vao (1-3, 0 đe thoat): ");
            int choiceIn;
            if (!int.TryParse(Console.ReadLine(), out choiceIn) || choiceIn == 0) break;

            Console.WriteLine("1. Xuat ra Binary (2)");
            Console.WriteLine("2. Xuat ra Decimal (10)");
            Console.WriteLine("3. Xuat ra Hexadecimal (16)");
            Console.Write("Chon he co so đau ra (1-3): ");
            int choiceOut;
            if (!int.TryParse(Console.ReadLine(), out choiceOut)) continue;

            // Xác định base tương ứng
            int fromBase = choiceIn == 1 ? 2 : (choiceIn == 2 ? 10 : 16);
            int toBase = choiceOut == 1 ? 2 : (choiceOut == 2 ? 10 : 16);

            Console.Write("Nhap gia tri can chuyen đoi: ");
            string input = Console.ReadLine() ?? "";

            try
            {
                string result = BaseConverter.ConvertBase(input, fromBase, toBase);
                Console.WriteLine($"=> Ket qua: {input} (Base {fromBase}) = {result} (Base {toBase})");
            }
            catch
            {
                Console.WriteLine(" Loi: Gia tri nhap khong hop le cho he co so đa chon.");
            }

            Console.WriteLine("\n-------------------------------------------\n");
        }

        Console.WriteLine("Chuong trinh ket thuc!");
    }
}
