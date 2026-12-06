namespace Language;

public class LambdaTest
{
    [Test]
    public void LambdaTest1()
    {
        var sample = new[] { "a", "b", "c" };
        var instance = new Lambda();
        instance.Execute(sample, delegate(string s) { return $"[{s}]"; });
    }

    [Test]
    public void LambdaTest2()
    {
        var instance1 = new Lambda();
        instance1.DefaultValue = 2;
        var instance2 = new Lambda();
        instance2.DefaultValue = 0;
        Console.WriteLine(instance1.Now);
        Console.WriteLine(instance1[1]);
        Console.WriteLine(instance1.Calc());
        if (instance1)
            Console.WriteLine("true");
        else
            Console.WriteLine("false");
        if (instance2)
            Console.WriteLine("true");
        else
            Console.WriteLine("false");
    }

    public class Lambda
    {
        public Lambda()
        {
            Console.WriteLine("constructor");
        }

        public int DefaultValue { get; set; }

        public DateTime Now => DateTime.Now;
        public int this[int index] => DefaultValue * index;

        public int Calc()
        {
            return DefaultValue * DefaultValue;
        }

        public static bool operator true(Lambda e)
        {
            return e.DefaultValue == 0;
        }

        public static bool operator false(Lambda e)
        {
            return e.DefaultValue != 0;
        }

        public void Execute(string[] data, Func<string, string> output)
        {
            foreach (var value in data) Console.WriteLine(output(value));
        }
    }
}