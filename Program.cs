namespace class_0602_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student p1 = new Student(60, 75);
            Student p2 = new Student(78, 68);
            
            Console.WriteLine( (p1.Mid + p2.Mid ) /2);
            Console.WriteLine( (p1.Final + p2.Final ) /2);

            Student savg = p1 + p2;
            Console.WriteLine(savg.Mid);
            Console.WriteLine(savg.Final);
        }
    }
}
