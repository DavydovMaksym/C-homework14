namespace C_homework14
{
    class Firm
    {
        public string Name { get; set; }
        public DateTime FoundationDate { get; set; }
        public string BusinessProfile { get; set; }
        public string DirectorFullName { get; set; }
        public int Employees { get; set; }
        public string Address { get; set; }
    }

    class Program
    {
        static void Main()
        {
            Firm[] firms =
            {
            new Firm
            {
                Name = "White Food Company",
                FoundationDate = new DateTime(2020, 5, 10),
                BusinessProfile = "Marketing",
                DirectorFullName = "John White",
                Employees = 150,
                Address = "London"
            },
            new Firm
            {
                Name = "Tech IT Solutions",
                FoundationDate = new DateTime(2023, 1, 20),
                BusinessProfile = "IT",
                DirectorFullName = "Adam Black",
                Employees = 80,
                Address = "New York"
            },
            new Firm
            {
                Name = "Green Market Group",
                FoundationDate = new DateTime(2018, 9, 3),
                BusinessProfile = "Marketing",
                DirectorFullName = "Oliver Brown",
                Employees = 320,
                Address = "London"
            },
            new Firm
            {
                Name = "White & Black Services",
                FoundationDate = new DateTime(2024, 2, 15),
                BusinessProfile = "IT",
                DirectorFullName = "Michael Black",
                Employees = 50,
                Address = "Berlin"
            }
        };

            var allFirms =
                from f in firms
                select f;

            var containsFood =
                from f in firms
                where f.Name.Contains("Food", StringComparison.OrdinalIgnoreCase)
                select f;

            var marketing =
                from f in firms
                where f.BusinessProfile.Equals("Marketing", StringComparison.OrdinalIgnoreCase)
                select f;

            var marketingOrIT =
                from f in firms
                where f.BusinessProfile.Equals("Marketing", StringComparison.OrdinalIgnoreCase)
                   || f.BusinessProfile.Equals("IT", StringComparison.OrdinalIgnoreCase)
                select f;

            var moreThan100 =
                from f in firms
                where f.Employees > 100
                select f;

            var between100and300 =
                from f in firms
                where f.Employees >= 100 && f.Employees <= 300
                select f;

            var locatedInLondon =
                from f in firms
                where f.Address.Equals("London", StringComparison.OrdinalIgnoreCase)
                select f;

            var directorWhite =
                from f in firms
                let surname = f.DirectorFullName.Split(' ').Last()
                where surname == "White"
                select f;

            var olderThan2Years =
                from f in firms
                where (DateTime.Now - f.FoundationDate).TotalDays > 365 * 2
                select f;

            var exactly123days =
                from f in firms
                where (DateTime.Now - f.FoundationDate).TotalDays >= 123
                select f;

            var directorBlackNameContainsWhite =
                from f in firms
                let surname = f.DirectorFullName.Split(' ').Last()
                where surname == "Black"
                   && f.Name.Contains("White", StringComparison.OrdinalIgnoreCase)
                select f;


            Print("Firms that work in Marketing or IT:", marketingOrIT);
        }

        static void Print(string title, IEnumerable<Firm> list)
        {
            Console.WriteLine("\n" + title);
            foreach (var f in list)
            {
                Console.WriteLine($"{f.Name} | {f.BusinessProfile} | {f.DirectorFullName} | {f.Address} | {f.Employees} employees");
            }
        }
    }
}
