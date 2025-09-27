using System;

class MaTran
{
    private int[,] data;
    private int rows, cols;

    // Constructor
    public MaTran(int rows, int cols)
    {
        this.rows = rows;
        this.cols = cols;
        data = new int[rows, cols];
    }

    // Nhập số nguyên an toàn
    private int NhapSoNguyen(string msg)
    {
        int value;
        Console.Write(msg);
        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Gia tri khong hop le, nhap lai: ");
        }
        return value;
    }

    // Nhập ma trận
    public void Nhap()
    {
        Console.WriteLine($"Nhap ma tran {rows}x{cols}:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                data[i, j] = NhapSoNguyen($"[{i},{j}] = ");
            }
        }
    }

    // Hiển thị ma trận
    public void HienThi()
    {
        Console.WriteLine($"Ma tran {rows}x{cols}:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
                Console.Write(data[i, j] + "\t");
            Console.WriteLine();
        }
    }

    // Cộng hai ma trận
    public static MaTran? Cong(MaTran? A, MaTran? B)
    {
        if (A == null || B == null)
        {
            Console.WriteLine("Chua nhap ma tran A hoac B.");
            return null;
        }
        if (A.rows != B.rows || A.cols != B.cols)
        {
            Console.WriteLine("Khong the cong: kich thuoc khac nhau.");
            return null;
        }
        MaTran C = new MaTran(A.rows, A.cols);
        for (int i = 0; i < A.rows; i++)
            for (int j = 0; j < A.cols; j++)
                C.data[i, j] = A.data[i, j] + B.data[i, j];
        return C;
    }

    // Nhân hai ma trận
    public static MaTran? Nhan(MaTran? A, MaTran? B)
    {
        if (A == null || B == null)
        {
            Console.WriteLine("Chua nhap ma tran A hoac B.");
            return null;
        }
        if (A.cols != B.rows)
        {
            Console.WriteLine("Khong the nhan: so cot A khac so dong B.");
            return null;
        }
        MaTran C = new MaTran(A.rows, B.cols);
        for (int i = 0; i < A.rows; i++)
            for (int j = 0; j < B.cols; j++)
                for (int k = 0; k < A.cols; k++)
                    C.data[i, j] += A.data[i, k] * B.data[k, j];
        return C;
    }

    // Chuyển vị ma trận
    public MaTran ChuyenVi()
    {
        MaTran T = new MaTran(cols, rows);
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                T.data[j, i] = data[i, j];
        return T;
    }

    // Tìm max, min
    public void TimMaxMin(out int max, out int min)
    {
        max = data[0, 0];
        min = data[0, 0];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                if (data[i, j] > max) max = data[i, j];
                if (data[i, j] < min) min = data[i, j];
            }
    }

    // Kiểm tra đối xứng (ma trận vuông)
    public bool LaDoiXung()
    {
        if (rows != cols) return false;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                if (data[i, j] != data[j, i])
                    return false;
        return true;
    }

    // Tính định thức (áp dụng cho ma trận vuông nhỏ)
    public int DinhThuc()
    {
        if (rows != cols)
            throw new Exception("Khong phai ma tran vuong.");
        return TinhDet(data, rows);
    }

    private int TinhDet(int[,] mat, int n)
    {
        if (n == 1) return mat[0, 0];
        if (n == 2) return mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0];

        int det = 0;
        int[,] subMat = new int[n, n];
        for (int x = 0; x < n; x++)
        {
            GetSubMatrix(mat, subMat, 0, x, n);
            det += (x % 2 == 0 ? 1 : -1) * mat[0, x] * TinhDet(subMat, n - 1);
        }
        return det;
    }

    private void GetSubMatrix(int[,] mat, int[,] subMat, int row, int col, int n)
    {
        int subi = 0;
        for (int i = 1; i < n; i++)
        {
            int subj = 0;
            for (int j = 0; j < n; j++)
            {
                if (j == col) continue;
                subMat[subi, subj] = mat[i, j];
                subj++;
            }
            subi++;
        }
    }
}

class Program
{
    static int NhapSoNguyen(string msg)
    {
        int value;
        Console.Write(msg);
        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Gia tri khong hop le, nhap lai: ");
        }
        return value;
    }

    static void Main()
    {
        MaTran? A = null, B = null;
        while (true)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Nhap ma tran A");
            Console.WriteLine("2. Hien thi ma tran A");
            Console.WriteLine("3. Nhap ma tran B");
            Console.WriteLine("4. Hien thi ma tran B");
            Console.WriteLine("5. Cong A + B");
            Console.WriteLine("6. Nhan A x B");
            Console.WriteLine("7. Chuyen vi A");
            Console.WriteLine("8. Tim max/min cua A");
            Console.WriteLine("9. Kiem tra A đoi xung");
            Console.WriteLine("10. Đinh thuc cua A");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");

            int chon = NhapSoNguyen("");

            try
            {
                switch (chon)
                {
                    case 1:
                        int rA = NhapSoNguyen("Nhap so dong: ");
                        int cA = NhapSoNguyen("Nhap so cot: ");
                        A = new MaTran(rA, cA);
                        A.Nhap();
                        break;
                    case 2:
                        A?.HienThi();
                        break;
                    case 3:
                        int rB = NhapSoNguyen("Nhap so dong: ");
                        int cB = NhapSoNguyen("Nhap so cot: ");
                        B = new MaTran(rB, cB);
                        B.Nhap();
                        break;
                    case 4:
                        B?.HienThi();
                        break;
                    case 5:
                        MaTran? tong = MaTran.Cong(A, B);
                        tong?.HienThi();
                        break;
                    case 6:
                        MaTran? tich = MaTran.Nhan(A, B);
                        tich?.HienThi();
                        break;
                    case 7:
                        A?.ChuyenVi().HienThi();
                        break;
                    case 8:
                        if (A != null)
                        {
                            A.TimMaxMin(out int max, out int min);
                            Console.WriteLine($"Max = {max}, Min = {min}");
                        }
                        break;
                    case 9:
                        if (A != null)
                            Console.WriteLine(A.LaDoiXung() ? "A la ma tran đoi xung" : "A khong đoi xung");
                        break;
                    case 10:
                        if (A != null)
                            Console.WriteLine($"Đinh thuc = {A.DinhThuc()}");
                        break;
                    case 0:
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi: " + ex.Message);
            }
        }
    }
}
