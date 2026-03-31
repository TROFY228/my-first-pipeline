using Xunit;              // ← Фреймворк тестирования
using CalculatorLib;      // ← Импортируем наш калькулятор

namespace CalculatorTests;

public class CalculatorTests
{
    // Создаём экземпляр калькулятора один раз для всех тестов
    private readonly Calculator _calculator = new Calculator();

    // 🟢 Тест сложения
    [Fact]  // ← Атрибут: говорит xUnit, что это тест
    public void Add_TwoNumbers_ReturnsSum()
    {
        // Arrange — подготовка данных
        int a = 5, b = 3;

        // Act — выполнение тестируемого действия
        int result = _calculator.Add(a, b);

        // Assert — проверка результата
        Assert.Equal(8, result);  // Ожидаем 8, получаем result
    }

    // 🟢 Тест вычитания
    [Fact]
    public void Subtract_TwoNumbers_ReturnsDifference()
    {
        int a = 10, b = 4;
        int result = _calculator.Subtract(a, b);
        Assert.Equal(6, result);
    }

    // 🟢 Тест умножения
    [Fact]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        int a = 7, b = 6;
        int result = _calculator.Multiply(a, b);
        Assert.Equal(42, result);  // 😊 Ответ на главный вопрос жизни
    }

    // 🟢 Тест деления (обычный случай)
    [Fact]
    public void Divide_TwoNumbers_ReturnsQuotient()
    {
        int a = 20, b = 5;
        double result = _calculator.Divide(a, b);
        Assert.Equal(4.0, result);  // Сравниваем double с double
    }

    // 🔴 Тест деления на ноль (проверка исключения)
    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        int a = 10, b = 0;

        // Assert.Throws проверяет, что код внутри () выбрасывает указанное исключение
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(a, b));
    }
}