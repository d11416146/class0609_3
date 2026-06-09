namespace class0609_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDel hander = new MyDel(Class1.Add);
            hander(10, 20);
            Console.WriteLine(Class1.str    );
        }
    }
}
