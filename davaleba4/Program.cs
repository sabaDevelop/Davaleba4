namespace davaleba4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            //#1
            Console.Write("sheiyvane radiusi: ");
            int r = int.Parse(Console.ReadLine());

            int sxvaoba = 2 * r * r;

            Console.WriteLine($"pasuxi {sxvaoba}");
            */

            /*
            //#2
            string[] symbols = { "@", "a", "@", "@", "@", "@" };

            bool mogeba = true;

            for (int i = 1; i < symbols.Length; i++)
            {
                if (symbols[i] != symbols[0])
                {
                    mogeba = false;
                    break;
                }
            }

            if (mogeba)
                Console.WriteLine("Yes");
            else
                Console.WriteLine("No");
            */

            /*
            //#3
            Console.WriteLine("mogeba");
            int mogeba = int.Parse(Console.ReadLine());
            Console.WriteLine("fre");
            int fre = int.Parse(Console.ReadLine());
            Console.WriteLine("wageba");
            int wageba = int.Parse(Console.ReadLine());

            int pasuxi = (mogeba * 3) + (fre * 1) + (wageba * 0);
            Console.WriteLine($"pasuxi: {pasuxi}");
            */

            /*
            //#4
            int[] hours = new int[7];

            Console.WriteLine("sheiyvanet saati");
            for (int i = 0; i < 7; i++)
            {
                hours[i] = int.Parse(Console.ReadLine());
            }

            int totalSalary = 0;

            for (int i = 0; i < 7; i++)
            {
                int daySalary = 0;

                if (hours[i] <= 8)
                {
                    daySalary = hours[i] * 10;
                }
                else
                {
                    int overtime = hours[i] - 8;
                    daySalary = (8 * 10) + (overtime * 15);
                }

                // თუ შაბათი 5 ან კვირაა 6, ვამრავლებ 2ზე
                if (i == 5 || i == 6)
                {
                    daySalary *= 2;
                }

                totalSalary += daySalary;
            }

            Console.WriteLine("salary: " + totalSalary);
            */

            /*
            //#5
            List<int> nums = new List<int>();
            while (nums.Count < 7)
            {
                Console.WriteLine("sheiyvanet ricxvi");
                int num = int.Parse(Console.ReadLine());
                nums.Add(num);
            }
            var progress = 0;
            for (int i = 0; i < nums.Count - 1; i++)
            {
                if (nums[i] < nums[i + 1])
                {
                    progress++;
                }
            }
            Console.WriteLine(progress);
            */

            /*
            //#6
            List<string> words = new List<string>();
            while (words.Count < 7)
            {
                Console.WriteLine("sheiyvanet sityva");
                string sityva = Console.ReadLine();
                words.Add(sityva);
            }
            Console.WriteLine("sheiyvanet raodenoba");
            int num = int.Parse(Console.ReadLine());
            List<string> lastWords = new List<string>();
            for (int i = 0; i < words.Count; i++)
            {
                if (words[i].Length == num)
                {
                    lastWords.Add(words[i]);
                }
            }
            foreach (string j in lastWords)
            {
                Console.WriteLine(j);
            }
            */
        }
    }
}
