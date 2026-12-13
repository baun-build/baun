using Greeter;

foreach (string name in args.Length > 0 ? args : ["World"])
{
    Console.WriteLine(Greetings.For(name));
}
