using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ERP.App_Code
{
    public class AmountInWords
    {
        public string DecimalToWords(decimal d)
        {
            //Grab a string form of your decimal value ("12.34")
            var formatted = d.ToString();

            if (formatted.Contains("."))
            {
                //If it contains a decimal point, split it into both sides of the decimal
                string[] sides = formatted.Split('.');

                //Process each side and append them with "and", "dot" or "point" etc.

                if (Int32.Parse(sides[1]) == 0)
                {
                    return NumberToWords(Int32.Parse(sides[0]));
                }
                else
                {
                    return NumberToWords(Int32.Parse(sides[0])) + " Point " + NumberToWords(Int32.Parse(sides[1].Substring(0,2))) + " Paisa";
                }
                
            }
            else
            {
                //Else process as normal
                return NumberToWords(Convert.ToInt32(d));
            }
        }
        public string NumberToWords(int number)
        {
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + NumberToWords(Math.Abs(number));

            string words = "";

            if ((number / 100000) > 0)
            {
                if ((number / 100000) == 1)
                {
                    words += NumberToWords(number / 100000) + " Lack ";
                }
                else
                {
                    words += NumberToWords(number / 100000) + " Lack ";
                }

                number %= 100000;
            }

            if ((number / 1000) > 0)
            {
                if ((number / 1000) == 1)
                {
                    words += NumberToWords(number / 1000) + " Thousand ";
                }
                else
                {
                    words += NumberToWords(number / 1000) + " Thousand ";
                }

                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                if ((number / 100) == 1)
                {
                    words += NumberToWords(number / 100) + " Hundred ";
                }
                else
                {
                    words += NumberToWords(number / 100) + " Hundred ";
                }

                number %= 100;
            }

            if (number > 0)
            {
                if (words != "")
                    words += "and ";

                var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += "-" + unitsMap[number % 10];
                }
            }

            return words;
        }
    }
}