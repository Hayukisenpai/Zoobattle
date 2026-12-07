using System.Reflection;

namespace ZooBattle.Tests;

/// <summary>Đánh dấu một phương thức là ca kiểm thử.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class TestCaseAttribute : Attribute
{
    public TestCaseAttribute(string description) => Description = description;
    public string Description { get; }
}

/// <summary>Các hàm kiểm tra (assert) tối giản, không cần thư viện ngoài để chạy được offline.</summary>
public static class Assert
{
    public static void True(bool condition, string message = "Điều kiện phải đúng.")
    {
        if (!condition) throw new AssertionException(message);
    }

    public static void False(bool condition, string message = "Điều kiện phải sai.") => True(!condition, message);

    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new AssertionException($"Mong đợi <{expected}> nhưng nhận được <{actual}>.");
    }

    public static void Throws<TException>(Action action) where TException : Exception
    {
        try { action(); }
        catch (TException) { return; }
        catch (Exception ex) { throw new AssertionException($"Mong đợi {typeof(TException).Name} nhưng nhận {ex.GetType().Name}."); }
        throw new AssertionException($"Mong đợi ngoại lệ {typeof(TException).Name} nhưng không có lỗi nào.");
    }
}

public sealed class AssertionException : Exception
{
    public AssertionException(string message) : base(message) { }
}

public static class TestRunner
{
    public static int Main()
    {
        int passed = 0, failed = 0;
        var testClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.GetMethods().Any(m => m.GetCustomAttribute<TestCaseAttribute>() != null));

        foreach (Type type in testClasses)
        {
            Console.WriteLine($"\n[{type.Name}]");
            foreach (MethodInfo method in type.GetMethods().Where(m => m.GetCustomAttribute<TestCaseAttribute>() != null))
            {
                string description = method.GetCustomAttribute<TestCaseAttribute>()!.Description;
                try
                {
                    object instance = Activator.CreateInstance(type)!;
                    method.Invoke(instance, null);
                    Console.WriteLine($"  PASS  {description}");
                    passed++;
                }
                catch (TargetInvocationException ex)
                {
                    Console.WriteLine($"  FAIL  {description}\n        -> {ex.InnerException?.Message}");
                    failed++;
                }
            }
        }

        Console.WriteLine($"\nKết quả: {passed} đạt, {failed} lỗi, tổng {passed + failed} ca kiểm thử.");
        return failed == 0 ? 0 : 1;
    }
}
