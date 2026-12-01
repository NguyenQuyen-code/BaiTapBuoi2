namespace Buoi2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
          { new Student{Id=1,Name="An",Age=18},
            new Student{Id=2,Name="Tai",Age=20},
            new Student{Id=3,Name="Huy",Age=19},
            new Student{Id=4,Name="Anh",Age=15},
            new Student{Id=5,Name="Binh",Age=21},
            new Student{Id=6,Name="Ngoc",Age=17}

            };
            Console.WriteLine("a. Danh sach hoc sinh:");
            students.ForEach(s=>Console.WriteLine($"{s.Id},{s.Name},{s.Age}"));
            //b in danh sach hs tuoi tu 15 den 18
            Console.WriteLine("\nb. Hoc sinh tu 15 den 18 tuoi:");
            var b = students.Where(s=>s.Age >= 15 && s.Age <= 18);
            foreach (var s in b)
                Console.WriteLine(s);
            //c hs co ten bat dau bang chu "A"
            Console.WriteLine("\nc. Hoc sinh co ten bat dau bang A:");
            var c = students.Where(s => s.Name.StartsWith("A"));
            foreach(var s in c)
                Console.WriteLine(s);
            //Tong tuoi hs
            Console.WriteLine("\nd. Tong tuoi hoc sinh:");
            Console.WriteLine(students.Sum(s => s.Age));
            //e MAX tuoi
            Console.WriteLine("\ne. Hoc sinh lon tuoi nhat:");
            int maxtuoi =students.Max(s => s.Age);
            var e = students.Where(s => s.Age == maxtuoi);
            foreach (var s in e)
                Console.WriteLine(s);
            //f sap xep tang dan theo tuoi
            Console.WriteLine("\nf. Danh sach sau khi sap xep:");
            var f = students.OrderBy(s => s.Age);
            foreach (var s in f)
                Console.WriteLine(s);

        }
        
    }
}
