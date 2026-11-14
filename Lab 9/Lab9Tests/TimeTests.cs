using Lab9;

namespace Lab9Tests;

[TestClass]
public class TimeTests
{
    [TestMethod]
    public void SubtractStatic()
    {
        Time result = Time.Subtract(new Time(2, 10), new Time(1, 30));
        Assert.AreEqual(0, result.Hours);
        Assert.AreEqual(40, result.Minutes);
    }

    [TestMethod]
    public void SubtractInstance()
    {
        Time result = new Time(2, 10).Subtract(new Time(1, 30));
        Assert.AreEqual(0, result.Hours);
        Assert.AreEqual(40, result.Minutes);
    }

    [TestMethod]
    public void NegativeDifference()
    {
        Time result = Time.Subtract(new Time(0, 10), new Time(1, 0));
        Assert.AreEqual(0, result.Hours);
        Assert.AreEqual(0, result.Minutes);
    }

    [TestMethod]
    public void IncrementAndDecrement()
    {
        Time time = new Time(1, 59); time++;
        Assert.AreEqual(2, time.Hours);
        Assert.AreEqual(0, time.Minutes);
        time--;
        Assert.AreEqual(1, time.Hours);
        Assert.AreEqual(59, time.Minutes);
        time = new Time(0, 0); time--;
        Assert.AreEqual(0, time.Hours);
        Assert.AreEqual(0, time.Minutes);
    }

    [TestMethod]
    public void CastToIntAndBool()
    {
        Time time = new Time(2, 10);
        int minutes = time;
        Assert.AreEqual(130, minutes);
        Assert.IsTrue((bool)time);
        Assert.IsFalse((bool)new Time(0, 10));
        Assert.IsFalse((bool)new Time(2, 0));
    }

    [TestMethod]
    public void CompareTimes()
    {
        Time first = new Time(2, 10);
        Time second = new Time(1, 30);
        Time same = new Time(2, 10);
        Assert.IsTrue(first > second);
        Assert.IsTrue(second < first);
        Assert.IsFalse(first > same);
        Assert.IsFalse(first < same);
    }

    [TestMethod]
    public void MaximumRepresentableMinutes()
    {
        Time max = new Time(int.MaxValue / 60, int.MaxValue % 60);
        int minutes = max;
        Assert.AreEqual(int.MaxValue, minutes);
        try { max++; Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
    }

    [TestMethod]
    public void InvalidValues()
    {
        try { Time time = new Time(-1, 0); Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
        try { Time time = new Time(1, 60); Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
        try { Time time = new Time(int.MaxValue / 60, 8); Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
    }

    [TestMethod]
    public void Counters()
    {
        int before = Time.Count;
        Time time = new Time();
        Assert.AreEqual(before + 1, Time.Count);
        int arrays = TimeArray.Count;
        TimeArray empty = new TimeArray();
        Assert.AreEqual(arrays + 1, TimeArray.Count);
    }

    [TestMethod]
    public void ArrayAndMaximum()
    {
        TimeArray array = new TimeArray(new Time[] { new Time(1, 20), new Time(3, 10), new Time(2, 50) });
        Assert.AreEqual(3, array.Length);
        Assert.AreEqual(3, Program.FindMaximum(array).Hours);
        array[0] = new Time(4, 0);
        Assert.AreEqual(4, Program.FindMaximum(array).Hours);
        StringAssert.Contains(array.GetElements(), "4 ч. 00 мин.");
    }

    [TestMethod]
    public void ArrayBoundsAndEmpty()
    {
        TimeArray empty = new TimeArray();
        Assert.AreEqual("Массив пуст.", empty.GetElements());
        try { Program.FindMaximum(empty); Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
        try { Time time = empty[0]; Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
        try { empty[-1] = new Time(); Assert.Fail("Ожидалось исключение."); }
        catch (ArgumentException) { }
    }

    [TestMethod]
    public void RandomArray()
    {
        TimeArray array = new TimeArray(3, new Random(7));
        Assert.AreEqual(3, array.Length);
        Assert.IsTrue(array[0].Minutes >= 0 && array[0].Minutes <= 59);
    }

    [TestMethod]
    public void KeyboardArray()
    {
        TextReader input = Console.In;
        TextWriter output = Console.Out;
        try
        {
            Console.SetIn(new StringReader("1\n20\n3\n10\n"));
            Console.SetOut(new StringWriter());
            TimeArray array = new TimeArray(2, true);
            Assert.AreEqual(1, array[0].Hours);
            Assert.AreEqual(10, array[1].Minutes);
        }
        finally
        {
            Console.SetIn(input);
            Console.SetOut(output);
        }
    }
    [TestMethod]
    public void MenuOperationsAndArrays()
    {
        TextReader input = Console.In;
        TextWriter output = Console.Out;
        StringWriter result = new StringWriter();
        try
        {
            Console.SetIn(new StringReader("1\nx\n2\n70\n10\n1\n30\n2\n3\n2\n1\n20\n3\n10\n2\n1\n2\n2\n1\n0\n"));
            Console.SetOut(result);
            TimeUI.Run();
            StringAssert.Contains(result.ToString(), "0 ч. 40 мин.");
            StringAssert.Contains(result.ToString(), "Максимальное время: 3 ч. 10 мин.");
            StringAssert.Contains(result.ToString(), "Массив пуст.");
            StringAssert.Contains(result.ToString(), "Введите целое число");
        }
        finally { Console.SetIn(input); Console.SetOut(output); }
    }

    [TestMethod]
    public void EndOfInput()
    {
        TextReader input = Console.In;
        TextWriter output = Console.Out;
        StringWriter result = new StringWriter();
        try
        {
            Console.SetIn(new StringReader(""));
            Console.SetOut(result);
            TimeUI.Run();
            StringAssert.Contains(result.ToString(), "Ввод завершён.");
        }
        finally { Console.SetIn(input); Console.SetOut(output); }
    }

    [TestMethod]
    public void BuiltInTests()
    {
        TextWriter output = Console.Out;
        StringWriter result = new StringWriter();
        try
        {
            Console.SetOut(result);
            Tests.Run();
            StringAssert.Contains(result.ToString(), "ИТОГ: 28/28");
        }
        finally { Console.SetOut(output); }
    }
    [TestMethod]
    public void FullDemonstration()
    {
        TextReader input = Console.In;
        TextWriter output = Console.Out;
        StringWriter result = new StringWriter();
        try
        {
            Console.SetIn(new StringReader("3\n1\n20\n3\n10\n0\n"));
            Console.SetOut(result);
            TimeUI.Run();
            StringAssert.Contains(result.ToString(), "Часть 1. Класс Time");
            StringAssert.Contains(result.ToString(), "Часть 2. Операции");
            StringAssert.Contains(result.ToString(), "Часть 3. Массив времени");
            StringAssert.Contains(result.ToString(), "Ошибка индексатора");
            StringAssert.Contains(result.ToString(), "Максимальное время: 3 ч. 10 мин.");
        }
        finally { Console.SetIn(input); Console.SetOut(output); }
    }
}
