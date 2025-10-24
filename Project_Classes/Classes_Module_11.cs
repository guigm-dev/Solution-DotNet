namespace Modulo11
{
    public class TrabalhandoComDatas
    {
        //Propriedades
        //...

        //Método(s) construtor(es)
        //...

        //Método(s)
        public void AulaDateTime()
        {
            var date1 = new DateTime(2025, 7, 28, 11, 4, 30);
            var date2 = DateTime.Parse("2025/7/28 11:4:30");
            var date3 = DateTime.Now;
            var date4 = DateTime.Today;

            Console.WriteLine(date1);
            Console.WriteLine(date2);
            Console.WriteLine(date3);
            Console.WriteLine(date4);

            Console.WriteLine(date1.ToString("yyyy-MM-dd hh:mm:ss"));

            var dateOffset1 = new DateTimeOffset(DateTime.Now, new TimeSpan(-3, 0, 0));
            Console.WriteLine(dateOffset1.LocalDateTime);
            Console.WriteLine(dateOffset1.UtcDateTime);

            Console.WriteLine(DateTimeOffset.UtcNow);
        }

        public void AulaSubtraindoDatas()
        {
            var date1 = DateTime.Now;
            var date2 = DateTime.Parse("2025-01-20");

            //var diff = date1 - date2;
            var diff = date1.Subtract(date2);
            Console.WriteLine((int)diff.TotalDays);
            Console.WriteLine((int)diff.TotalHours);
        }

        public void AulaAdicionandoDiasMesesAnos()
        {
            var date1 = DateTime.Now;
            Console.WriteLine(date1.AddDays(3));
            Console.WriteLine(date1.AddMonths(1));
            Console.WriteLine(date1.AddYears(2));
        }

        public void AulaAdicionandoHorasMinutosSegundos()
        {
            var date1 = DateTime.Now;
            Console.WriteLine(date1);
            Console.WriteLine(date1.AddHours(1));
            Console.WriteLine(date1.AddMinutes(10));
            Console.WriteLine(date1.AddSeconds(30));
        }

        public void AulaDiaDaSemana()
        {
            var date1 = DateTime.Now;
            Console.WriteLine(date1);
            Console.WriteLine(date1.DayOfWeek);
        }

        public void AulaDateOnly()
        {
            var date1 = new DateOnly(2025, 7, 29);
            //var date1 = DateOnly.Parse("29/07/2025");
            //var date1 = DateOnly.Parse("29/07/2025 18:43:30");
            Console.WriteLine(date1);
        }
        
        public void AulaTimeOnly()
        {
            //var time1 = new TimeOnly(18,43,30);
            var time1 = TimeOnly.Parse("18:43:30");
            //var time1 = TimeOnly.Parse("29/07/2025 18:43:30");
            Console.WriteLine(time1);
        }
    }
}