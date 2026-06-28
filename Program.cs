using System;

namespace DocSoThanhChu
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Nhập vào một số nguyên không âm (tối đa 3 chữ số): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                if (number < 0 || number > 999)
                {
                    Console.WriteLine("out of ability");
                }
                else
                {
                    string result = DocSo(number);
                    Console.WriteLine($"Kết quả đọc: {result}");
                }
            }
            else
            {
                Console.WriteLine("Vui lòng nhập vào một số nguyên hợp lệ!");
            }
        }

        // Hàm xử lý đọc số
        static string DocSo(int number)
        {
            if (number < 10)
            {
                return DocHangDonVi(number);
            }
            else if (number < 20)
            {
                return DocSoTu10Den19(number);
            }
            else if (number < 100)
            {
                int hangChuc = number / 10;
                int hangDonVi = number % 10;
                if (hangDonVi == 0)
                {
                    return DocHangChuc(hangChuc);
                }
                return DocHangChuc(hangChuc) + " " + DocHangDonVi(hangDonVi);
            }
            else // Số có 3 chữ số (100 - 999)
            {
                int hangTram = number / 100;
                int phanConLai = number % 100;

                string strTram = DocHangDonVi(hangTram) + " hundred";

                if (phanConLai == 0)
                {
                    return strTram;
                }
                else if (phanConLai < 10)
                {
                    return strTram + " and " + DocHangDonVi(phanConLai);
                }
                else if (phanConLai < 20)
                {
                    return strTram + " and " + DocSoTu10Den19(phanConLai);
                }
                else
                {
                    int chuc = phanConLai / 10;
                    int donVi = phanConLai % 10;
                    if (donVi == 0)
                    {
                        return strTram + " and " + DocHangChuc(chuc);
                    }
                    return strTram + " and " + DocHangChuc(chuc) + " " + DocHangDonVi(donVi);
                }
            }
        }

        // Cấu trúc switch-case cho hàng đơn vị (0-9)
        static string DocHangDonVi(int n)
        {
            switch (n)
            {
                case 0: return "zero";
                case 1: return "one";
                case 2: return "two";
                case 3: return "three";
                case 4: return "four";
                case 5: return "five";
                case 6: return "six";
                case 7: return "seven";
                case 8: return "eight";
                case 9: return "nine";
                default: return "";
            }
        }

        // Cấu trúc switch-case cho các số từ 10 đến 19
        static string DocSoTu10Den19(int n)
        {
            switch (n)
            {
                case 10: return "ten";
                case 11: return "eleven";
                case 12: return "twelve";
                case 13: return "thirteen";
                case 14: return "fourteen";
                case 15: return "fifteen";
                case 16: return "sixteen";
                case 17: return "seventeen";
                case 18: return "eighteen";
                case 19: return "nineteen";
                default: return "";
            }
        }

        // Cấu trúc switch-case cho hàng chục (20-90)
        static string DocHangChuc(int n)
        {
            switch (n)
            {
                case 2: return "twenty";
                case 3: return "thirty";
                case 4: return "forty"; // Lưu ý: forty không có u
                case 5: return "fifty";
                case 6: return "sixty";
                case 7: return "seventy";
                case 8: return "eighty";
                case 9: return "ninety";
                default: return "";
            }
        }
    }
}