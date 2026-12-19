namespace Language;

public class DictionaryTest
{
    /// <summary>
    ///     LINQ/クエリ構文
    /// </summary>
    [Test]
    public void Query1Test()
    {
        var dict = new Dictionary<int, int> { [0] = 0, [1] = 1, [2] = 2 };
        var result = from element in dict where element.Key == 2 select element;
        foreach (var i in result) Console.WriteLine($"{i}");
    }

    /// <summary>
    ///     LINQ/クエリ構文/Where句テスト(数値)
    /// </summary>
    [Test]
    public void QueryWhereStatement1Test()
    {
        var dict = TestProductDictionary.CreateInstanceDictionary();
        var result = from element in dict where element.Value.Price < 150 select element;
        foreach (var i in result) Console.WriteLine($"{i.Key}/{i.Value.Name}");
    }

    /// <summary>
    ///     LINQ/クエリ構文/Where句テスト(文字列)
    /// </summary>
    [Test]
    public void QueryWhereStatement2Test()
    {
        var dict = TestProductDictionary.CreateInstanceDictionary();
        // 指定した値を含む
        var result = from element in dict where element.Value.Name.Contains('3') select element;
        foreach (var i in result) Console.WriteLine($"{i.Key}/{i.Value.Name}");
        // 指定した値を含まない
        result = from element in dict where !element.Value.Name.Contains('3') select element;
        foreach (var i in result) Console.WriteLine($"{i.Key}/{i.Value.Name}");
    }

    /// <summary>
    ///     LINQ/クエリ構文/Where句テスト(範囲)
    /// </summary>
    [Test]
    public void QueryWhereStatement3Test()
    {
        var dict = TestProductDictionary.CreateInstanceDictionary();
        var result = from element in dict where 10 < element.Value.Price && element.Value.Price < 200 select element;
        foreach (var i in result) Console.WriteLine($"{i.Key}/{i.Value.Name}");
    }

    /// <summary>
    ///     LINQ/クエリ構文/遅延実行
    /// </summary>
    [Test]
    public void QueryDelayedExecute1Test()
    {
        // データ取得
        var dict = TestProductDictionary.CreateInstanceDictionary();
        // クエリ発行
        var resultList = from element in dict select element.Value.Name;
        // データを直接変更
        dict[0].Name = "Product100";
        // クエリ結果出力:データ直接変更後の値が出力される。
        foreach (var result in resultList) Console.WriteLine(result);
    }

    /// <summary>
    ///     LINQ/クエリ構文/即時実行
    /// </summary>
    [Test]
    public void QueryImmediateExecute1Test()
    {
        // データ取得
        var dict = TestProductDictionary.CreateInstanceDictionary();
        // クエリ発行
        var resultList = (from element in dict select element.Value.Name).ToArray();
        // データを直接変更
        dict[0].Name = "Product100";
        // クエリ結果出力:オリジナルの値が出力される。
        foreach (var result in resultList) Console.WriteLine(result);
    }

    /// <summary>
    ///     LINQ/クエリ構文/GroupBy/単数
    /// </summary>
    [Test]
    public void QueryGroupByStatement1Test()
    {
        var dict = TestProductDictionary.CreateInstanceDictionary();
        var result = from element in dict group element.Value by element.Value.Price;
        foreach (var i in result)
        {
            Console.WriteLine($"{i.Key}");
            foreach (var element in i) Console.WriteLine($"{element.Price}");
        }
    }

    /// <summary>
    ///     LINQ/クエリ構文/GroupBy/複数
    /// </summary>
    [Test]
    public void QueryGroupByStatement2Test()
    {
        var dict = TestProductDictionary.CreateInstanceDictionary();
        var result = from element in dict
            group element by new
            {
                element.Value.Name, element.Value.Price
            };
        foreach (var i in result) Console.WriteLine($"{i.Key.Name},{i.Key.Price}");
    }

    public class TestProductDictionary
    {
        public static Dictionary<int, TestProduct> CreateInstanceDictionary()
        {
            var result = new Dictionary<int, TestProduct>
            {
                [0] = new()
                {
                    Name = "Product1",
                    Price = 100,
                    Code = 1,
                    PurchaseData = DateTime.Now - TimeSpan.FromDays(60)
                },
                [1] = new()
                {
                    Name = "Product2",
                    Price = 200,
                    Code = 2,
                    PurchaseData = DateTime.Now - TimeSpan.FromDays(30)
                },
                [2] = new()
                {
                    Name = "Product3",
                    Price = 300,
                    Code = 3,
                    PurchaseData = DateTime.Now
                }
            };
            return result;
        }
    }
}