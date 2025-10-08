using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace bezraboten_aktior
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 reklama = 100 leva
            //vzemi naj kusiq period (tezi po 60 minuti)
            //demek ourvite 60
            //tezi 60 = 100lv
            //pravish sushtoto dokato denq/niza/ svurshi
            //trqbva da zveme vsuzmojno nai mnogo pari

            List<Filming> filmings = new List<Filming>();
            Random random = new Random();
            filmings.Add(new Filming(random.Next(9,19),10));
            filmings.Add(new Filming(10,11));
            filmings.Add(new Filming(11,14));
            filmings.Add(new Filming(12,14));
            filmings.Add(new Filming(9,12));
            filmings.Add(new Filming(14,15));
            filmings.Add(new Filming(15,17));
            filmings.Add(new Filming(15,18));
            filmings.Add(new Filming(17,18));
            filmings.Add(new Filming(13,17));
            filmings.Add(new Filming(9,11));
            filmings.Add(new Filming(13,18));
            filmings.Add(new Filming(9,18));

            //for (int i = 0; i < filmings.Count; i++)
            //{
            //    //first take the ones with time period 1 then 2 then 3 etc.
            //}
            var result = MaxEarningsSchedule(filmings);

            Console.WriteLine("Filmings for the day:");
            foreach (var j in result.selected)
                Console.WriteLine($"From {j.Start} to {j.End}");

            Console.WriteLine($"Total earnings: {result.totalMoney}lv");
        }
        public static (List<Filming> selected, int totalMoney) MaxEarningsSchedule(List<Filming> jobs)
        {
            var sorted = jobs.OrderBy(j => j.End).ToList();

            List<Filming> selected = new List<Filming>();
            int currentEnd = int.MinValue;

            foreach (var job in sorted)
            {
                if (job.Start >= currentEnd)
                {
                    selected.Add(job);
                    currentEnd = job.End;
                }
            }

            int totalMoney = selected.Count * 100;
            return (selected, totalMoney);
        }
    }
    //имаме един актьор, който си има график със снимки за реклами за деня. всяка реклама, за която отиде на снимки, му носи 100лв. минималната продължителност на снимки е един асторномически час. едни снимки могат и да отнемат цял ден, но пак ще му донесат същия доход. създай алчен алгоритъм, който измисля график на актьора, така че да изкара възможно най-много пари за деня.
}

