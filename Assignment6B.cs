using System;

namespace Assignment6B
{
    class Program
    {
        public static string determineSeason(int month, int day)
        {
            string Season = "";
            if (month >= 3 && month <= 6 && day >= 19 && day <= 19)
            {
                Season = "It is Spring!";
                return Season;
            }
            //summer months
            else if (month >= 6 && month <= 9 && day >= 20 && day <= 21)
            {
                Season = "It is Summer!";
                return Season;
            }
            //fall months
            else if (month >= 9 && month <= 12)
            {
                if( month == 12 && day <= 20)
                {
                    Season = "It is Fall!";
                    return Season;
                }

                if( month == 9 && day >= 22)
                {
                    Season = "It is Fall!";
                    return Season;
                }
                Season = "It is Fall!";
                return Season;
            }

            else if (month == 12  || month >= 1 && month <= 3)
            {
                if(month == 12 && day >= 21)
                {
                    Season = "It is Winter!";
                    return Season;
                }

                if (month == 3 && day > 19)
                {
                    Season = "It is Winter!";
                    return Season;
                }
                Season = "It is Winter!";
                return Season;
            }



            return Season;
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a month: ");
            int month = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a day: ");
            int day = Convert.ToInt32(Console.ReadLine());
            string final = determineSeason(month, day);
            Console.WriteLine(final);
        }
    }
}
