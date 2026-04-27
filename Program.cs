using advanced_c__1.Models;

namespace advanced_c__1;

internal class Program
{
    static void Main(string[] args)
    {
        // Q1: What is a generic class? Why use generics?

        // generic class is class that is paramtarized with one or more type placeholder
        // <T> The actual type is supplied at compile time when you instantiate or call it

        // Type safty => the compiler catches type mismatches at compile time instead of runtime
        // Code reuse => write one class/method that works for int , string , MyClass , etc
        // Performance — avoids boxing/unboxing overhead compared to object-based collections


        // Q2: Write a generic class Container<T> with Add and Get methods
        var box = new Container<int>();
        box.Add(555);
        Console.WriteLine(box.Get());

        var strBox = new Container<string>();
        strBox.Add("Welcome");
        Console.WriteLine(strBox.Get());


        // Q3:What are multiple type parameters? Write Pair<TKey, TValue>
        // class that is paramtarized with two type placeholder
        // <TKey,TValue> The actual type is supplied at compile time when you instantiate or call it
        var pair = new Pair<int, string>(1, "One");
        Console.WriteLine(pair);

        // Q4: What is a generic method? Write Swap<T> method
        // A generic method is a method declared with type parameters
        // allowing it to be used with different types while maintaining type safety
        int x = 10, y = 20;
        Swap(ref x, ref y);
        Console.WriteLine($"{x}, {y}");

        // Q5: Write a generic method FindMax<T> that finds maximum value
        int[] nums = { 3, 7, 1, 9, 2 };
        string[] words = { "banana", "apple", "cherry" };

        Console.WriteLine(FindMax(nums));
        Console.WriteLine(FindMax(words));

        // Q6: What is a generic interface? Write IRepository<T>
        // A generic interface defines a contract for classes to implement, using placeholders for the data types they handle

        // Q7: What is the 'struct' constraint? Write an example
        // Constraints limit the types that can be used as arguments for a type parameter
        // Restricts T to value types (int, double, structs, etc.)
        // Guarantees non-null and enables default(T) to be zero/false

        //    public class Calculator<T> where T : struct
        //    {
        //    // T is guaranteed to be a value type not refernce type
        //    }

        // Q8: What is the 'class' constraint? Write an example
        // The class constraint specifies that the type argument must be a reference type (like a class, interface, or delegate)

        //  public class DataHandler<T> where T : class
        //  {
        //  public void Process(T item)
        //  {
        //        if (item == null) { /* Allowed because T is a reference type */ }
        //  }
        //  }
        //  }


        // Q9: What is the 'new()' constraint? Write an example
        // Requires T to have a public parameterless constructor, allowing new T() inside the class

        /*
                 public class Factory<T> where T : new()
                {
                    public T Create() => new T();
                }

                public class Dog
                {
                    public string Name { get; set; } = "Rex";
                }
         */

        // Q10:  What is the interface constraint? Write an example
        // Restricts T to types that implement a specific interface
        /*
        public interface IPrintable
        {
            void Print();
        }

        public class Printer<T> where T : IPrintable
        {
            public void PrintItem(T item) => item.Print();
        }

        public class Report : IPrintable
        {
            public void Print() => Console.WriteLine("Printing report...");
        }
         */

        // Q11: What is the base class constraint? Write an example
        // Restricts T to a specific base class or its descendants
        /*
         public class Animal
        {
            public virtual void Speak() => Console.WriteLine("...");
        }

        public class AnimalTrainer<T> where T : Animal
        {
            public void MakeSpeak(T animal) => animal.Speak();
        }

        public class Dog : Animal
        {
            public override void Speak() => Console.WriteLine("Woof!");
        }
         */

        // Q12: How do you apply multiple constraints? Write an example
        // You list multiple constraints separated by commas
        // If a primary constraint (like class or a base class) is used, it must come first
        /*
         public interface ILogger
        {
            void Log(string msg);
        }

        // T must be a class, implement ILogger, and have a parameterless constructor

        public class Service<T> where T : class, ILogger, new()
        {
            private T _logger = new T();

            public void Run(string msg) => _logger.Log(msg);
        }

        public class ConsoleLogger : ILogger
        {
            public void Log(string msg) => Console.WriteLine($"[LOG] {msg}");
        }
         */

        // Q13: What does the 'default' keyword do in generics?
        // if ref type default is null 
        // if value type like number is 0 , false for bool


        // Q14: Write a SafeList<T> that returns default when the index is invalid.
        var list = new SafeList<int>();
        list.Add(10);
        list.Add(20);
        Console.WriteLine(list.Get(1));  
        Console.WriteLine(list.Get(99));

        // Q15: What is covariance? Explain the 'out' keyword
        // Covariance (out) means a generic type can be used where a base type is expected
        // It is read-only — you can only output T

        /*
         public interface IProducer<out T>
        {
            T Produce();
        }

        public class CatProducer : IProducer<Cat>
        {
            public Cat Produce() => new Cat();
        }

        // Covariance: IProducer<Cat> => IProducer<Animal>
        IProducer<Animal> producer = new CatProducer(); // valid because of 'out'
        Animal a = producer.Produce();
         */


        // Q16: What is contravariance? Explain the 'in' keyword
        // Contravariance (in) means a generic type parameterized with a base type can be assigned where a derived type is expected.
        // It is write-only — you can only input T

        /*
         public interface IConsumer<in T>
        {
            void Consume(T item);
        }

        public class AnimalConsumer : IConsumer<Animal>
        {
            public void Consume(Animal a) => Console.WriteLine($"Consuming {a.GetType().Name}");
        }

        // Contravariance: IConsumer<Animal> → IConsumer<Cat>
        IConsumer<Cat> consumer = new AnimalConsumer(); // valid because of 'in'
        consumer.Consume(new Cat());
                    */

        // Q17: What is the difference between covariance and contravariance?
        // Covariance is about pulling out data (results) => IEnumerable<out T>
        // while contravariance is about passing in data (arguments) => IComparer<in T>

        // Q18: How do static members work in generic types?
        // Each closed generic type (e.g., Counter<int> vs Counter<string>) gets its own copy of static members

        // Q19: How can you inherit from a generic class?
        // You can inherit by either providing a concrete type or by keeping the child class generic as well
        // Option 1: Provide concrete type
        //public class IntList : List<int> { }
        // Option 2: Keep it generic
        //public class CustomList<T> : List<T> { }

        // Q20: Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support

        var cache = new Cache<string, int>(defaultTtl: TimeSpan.FromSeconds(2));

        cache.Add("score", 100);
        cache.Add("bonus", 50, ttl: TimeSpan.FromSeconds(1));

        Console.WriteLine(cache.Get("score"));      
        Console.WriteLine(cache.Contains("bonus")); 

        Thread.Sleep(1900);

        Console.WriteLine(cache.Contains("bonus")); 
        Console.WriteLine(cache.Get("score"));      

        cache.Remove("score");
        Console.WriteLine(cache.Contains("score")); 
    }
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
    public static T FindMax<T>(T[] items) where T : IComparable<T>
    {
        if (items == null || items.Length == 0)
            throw new ArgumentException("Array is empty.");
        T max = items[0];
        foreach (T item in items)
            if (item.CompareTo(max) > 0)
                max = item;
        return max;
    }
}
