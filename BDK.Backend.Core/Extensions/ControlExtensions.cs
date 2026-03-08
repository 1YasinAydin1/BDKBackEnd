using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDK.Backend.Core.Extensions
{
    public static class ControlExtensions
    {
        public static bool TcNoControl(string tcKimlikNo)
        {
            if (string.IsNullOrEmpty(tcKimlikNo))
            {
                return true;
            }

            bool returnvalue = false;
            if (tcKimlikNo.Length == 11)
            {
                long ATCNO, BTCNO, TcNo;
                long C1, C2, C3, C4, C5, C6, C7, C8, C9, Q1, Q2;

                TcNo = long.Parse(tcKimlikNo);

                ATCNO = TcNo / 100;
                BTCNO = TcNo / 100;

                C1 = ATCNO % 10; ATCNO /= 10;
                C2 = ATCNO % 10; ATCNO /= 10;
                C3 = ATCNO % 10; ATCNO /= 10;
                C4 = ATCNO % 10; ATCNO /= 10;
                C5 = ATCNO % 10; ATCNO /= 10;
                C6 = ATCNO % 10; ATCNO /= 10;
                C7 = ATCNO % 10; ATCNO /= 10;
                C8 = ATCNO % 10; ATCNO /= 10;
                C9 = ATCNO % 10;

                Q1 = ((10 - ((((C1 + C3 + C5 + C7 + C9) * 3) + (C2 + C4 + C6 + C8)) % 10)) % 10);
                Q2 = ((10 - (((((C2 + C4 + C6 + C8) + Q1) * 3) + (C1 + C3 + C5 + C7 + C9)) % 10)) % 10);

                returnvalue = ((BTCNO * 100) + (Q1 * 10) + Q2 == TcNo);
            }
            return returnvalue;
        }

        public static bool VknControl(string vkn)
        {
            try
            {
                if (string.IsNullOrEmpty(vkn))
                {
                    return true;
                }
                StringBuilder vknCompletion = new StringBuilder();
                for (int i = 0; i < 10 - vkn.Length; i++)
                {
                    vknCompletion.Append("0");
                }
                vkn = vknCompletion + vkn;
                var x = new int[9];
                var y = new int[9];

                for (int i = 0; i < 9; i++)
                {
                    x[i] = (int.Parse(vkn[i].ToString()) + 9 - i) % 10;

                    y[i] = (x[i] * (int)Math.Pow(2, 9 - i)) % 9;

                    if (x[i] != 0 && y[i] == 0)
                    {
                        y[i] = 9;
                    }
                }

                return ((10 - (y.Sum() % 10)) % 10) == int.Parse(vkn[9].ToString());
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
