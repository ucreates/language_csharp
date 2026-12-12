using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Language;

public class GenericsTest
{
    [Test]
    public void GenericsTest1()
    {
        var generics = new GenericObject1<int>();
        generics.Add(1);
        Assert.That(generics.Count, Is.EqualTo(1));
        generics.Add(2);
        Assert.That(generics.Count, Is.EqualTo(2));
    }

    [Test]
    public void GenericsTest2()
    {
        var generics = new GenericObject2<string, int>();
        generics.Add("1", 1);
        Assert.That(generics.Count, Is.EqualTo(1));
        generics.Add("1", 2);
        Assert.That(generics.Count, Is.EqualTo(1));
        generics.Add("2", 2);
        Assert.That(generics.Count, Is.EqualTo(2));
    }

    [Test]
    public void GenericsTest3()
    {
        var generics = new GenericObject3<int>();
        Assert.That(generics.CompareTo(2, 2), Is.EqualTo(0));
    }

    [Test]
    public void GenericsTest4()
    {
        var generics = new GenericObject4<GenericsStruct>();
        var array = new GenericsStruct[] { };
        GenericObject4<GenericsStruct>.Resize(ref array, 2);
        Assert.That(array.Length, Is.EqualTo(2));
    }

    [Test]
    public void GenericsTest5()
    {
        var cb = new GenericObject5<DerivedGenericsObject>.Callback(GenericObject5<DerivedGenericsObject>.Execute);
        cb.Invoke(new DerivedGenericsObject());
    }

    [Test]
    public void GenericsTest6()
    {
        var generics = new DerivedGenericsObject();
        var result = generics.Execute<BaseGenericsObject>(1);
        Assert.That(result.GetType(), Is.EqualTo(typeof(BaseGenericsObject)));
    }

    public class GenericObject1<T> : IList<T>
    {
        private T[] _items;
        public int Count => _items.Length;
        public bool IsReadOnly { get; }

        public IEnumerator<T> GetEnumerator()
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return null;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(T item)
        {
            if (_items == null)
            {
                _items = new T[1];
                _items[0] = item;
            }
            else
            {
                var items = new T[_items.Length];
                Array.Copy(_items, items, _items.Length);
                _items = new T[_items.Length + 1];
                Array.Copy(items, _items, items.Length);
                _items[_items.Length - 1] = item;
                Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            }
        }

        public void Clear()
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public bool Contains(T item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return true;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public bool Remove(T item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return true;
        }

        public int IndexOf(T item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return 0;
        }

        public void Insert(int index, T item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public void RemoveAt(int index)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public T this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }

        public T? Get(int index)
        {
            return _items.Length == 0 ? default : _items[index];
        }
    }

    public class GenericObject2<K, V> : IDictionary<K, V>
    {
        private readonly Hashtable _hash = new();
        public int Count => _hash.Count;
        public bool IsReadOnly { get; }

        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return null;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(KeyValuePair<K, V> item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public void Clear()
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public bool Contains(KeyValuePair<K, V> item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return true;
        }

        public void CopyTo(KeyValuePair<K, V>[] array, int arrayIndex)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public bool Remove(KeyValuePair<K, V> item)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return true;
        }

        public void Add(K key, V value)
        {
            if (_hash.Contains(key.ToString())) return;
            _hash.Add(key.ToString(), value);
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }

        public bool ContainsKey(K key)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return true;
        }

        public bool Remove(K key)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return true;
        }

        public bool TryGetValue(K key, [MaybeNullWhen(false)] out V value)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            value = default;
            return true;
        }

        public V this[K key]
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public ICollection<K> Keys { get; }
        public ICollection<V> Values { get; }
    }

    public class GenericObject3<T> where T : IComparable<T>, new()
    {
        public int CompareTo(T x, T y)
        {
            return x.CompareTo(y);
        }
    }

    public class GenericObject4<T> where T : struct
    {
        public static void Resize<T>(ref T[] array, int newSize) where T : struct
        {
            var lArray = array;
            if (null == lArray) array = new T[newSize];

            if (lArray.Length != newSize)
            {
                var newArray = new T[newSize];
                Array.Copy(lArray, 0, newArray, 0, lArray.Length > newSize ? newSize : lArray.Length);
                array = newArray;
            }
        }
    }

    public class GenericObject5<T> where T : class
    {
        public delegate void Callback(T value);

        public static void Execute(T value)
        {
            Console.WriteLine($"{typeof(T).FullName}.{MethodBase.GetCurrentMethod()?.Name}");
        }
    }

    public struct GenericsStruct
    {
    }

    public class BaseGenericsObject
    {
        public virtual T Execute<T>(params object[] parmeterList) where T : class, new()
        {
            return null;
        }
    }

    public class DerivedGenericsObject : BaseGenericsObject
    {
        public override T Execute<T>(params object[] parmeterList)
        {
            Console.WriteLine($"{GetType().FullName}.{MethodBase.GetCurrentMethod()?.Name}");
            return new T();
        }
    }
}