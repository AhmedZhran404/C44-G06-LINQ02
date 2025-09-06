using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class IntExtensions
    {

        public static int Reverse(this int Number)
        {
            /// int ReversedNumber = 0;
            /// while (Number > 0)
            /// {
            ///     int Remainder = Number % 10;
            ///     ReversedNumber = (ReversedNumber * 10) + Remainder;
            ///     Number /= 10;
            /// }
            /// return ReversedNumber;

            string StrNumber = Number.ToString();

            List<char> CharList = StrNumber.Reverse().ToList();

            string ReversedStrNumber = string.Concat(CharList);

            return int.Parse(ReversedStrNumber);

        }

    }

}
