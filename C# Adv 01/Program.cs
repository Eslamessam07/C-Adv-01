#region Q1
// Generic class:
// A class that works with different data types using <T>

// Why use generics:
// - Code reuse
// - Type safety
// - No casting needed
#endregion


#region Q2
//public class Container<T>
//{
//    private T item;

//    public void Add(T value)
//    {
//        item = value;
//    }

//    public T Get()
//    {
//        return item;
//    }
//}
#endregion


#region Q3
//public class Pair<TKey, TValue>
//{
//    public TKey Key { get; set; }
//    public TValue Value { get; set; }

//    public Pair(TKey key, TValue value)
//    {
//        Key = key;
//        Value = value;
//    }
//}
#endregion


#region Q4
//public static void Swap<T>(ref T a, ref T b)
//{
//    T temp = a;
//    a = b;
//    b = temp;
//}
#endregion


#region Q5
//public static T FindMax<T>(T a, T b) where T : IComparable<T>
//{
//    return a.CompareTo(b) > 0 ? a : b;
//}
#endregion


#region Q6
//public interface IRepository<T>
//{
//    void Add(T item);
//    T Get(int id);
//}
#endregion


#region Q7
//// struct constraint → value types only
//public class Example<T> where T : struct
//{
//    public T Value { get; set; }
//}
#endregion


#region Q8
//// class constraint → reference types only
//public class Example2<T> where T : class
//{
//    public T Data { get; set; }
//}
#endregion


#region Q9
//// new() constraint → must have parameterless constructor
//public class Factory<T> where T : new()
//{
//    public T Create()
//    {
//        return new T();
//    }
//}
#endregion


#region Q10
//// interface constraint
//public class Service<T> where T : IDisposable
//{
//    public void Use(T obj)
//    {
//        obj.Dispose();
//    }
//}
#endregion


#region Q11
//// base class constraint
//public class Animal { }

//public class Dog : Animal { }

//public class Zoo<T> where T : Animal
//{
//}
#endregion


#region Q12
//// multiple constraints
//public class Multi<T> where T : class, IDisposable, new()
//{
//}
#endregion


#region Q13
//// default keyword:
//// gives default value for type T
//// value types → 0
//// reference types → null

//T value = default;
#endregion


#region Q14
//public class SafeList<T>
//{
//    private List<T> list = new List<T>();

//    public void Add(T item) => list.Add(item);

//    public T Get(int index)
//    {
//        if (index >= 0 && index < list.Count)
//            return list[index];

//        return default;
//    }
//}
#endregion


#region Q15
//// Covariance (out):
//// allows returning more specific type

//public interface IProducer<out T>
//{
//    T GetItem();
//}
#endregion


#region Q16
//// Contravariance (in):
//// allows accepting more general type

//public interface IConsumer<in T>
//{
//    void Consume(T item);
//}
#endregion


#region Q17
// Covariance → output (return values)
// Contravariance → input (method parameters)
#endregion


#region Q18
//// Static members in generics:
//// each type has its own static value

//public class Counter<T>
//{
//    public static int Count;
//}
#endregion


#region Q19
//// Inherit from generic class
//public class Base<T>
//{
//    public T Value { get; set; }
//}

//public class Derived : Base<int>
//{
//}
#endregion


#region Q20
//public class Cache<TKey, TValue>
//{
//    private Dictionary<TKey, (TValue value, DateTime expire)> data
//        = new Dictionary<TKey, (TValue, DateTime)>();

//    public void Add(TKey key, TValue value, int seconds = 60)
//    {
//        data[key] = (value, DateTime.Now.AddSeconds(seconds));
//    }

//    public TValue Get(TKey key)
//    {
//        if (data.ContainsKey(key))
//        {
//            var item = data[key];

//            if (DateTime.Now <= item.expire)
//                return item.value;

//            data.Remove(key);
//        }

//        return default;
//    }

//    public void Remove(TKey key)
//    {
//        data.Remove(key);
//    }

//    public bool Contains(TKey key)
//    {
//        return data.ContainsKey(key);
//    }
//}

#endregion