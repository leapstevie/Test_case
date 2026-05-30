using Calculator;

Console.WriteLine("Hello, World!");
var calc = new Calculation();
var sumResult = calc.Sum(2, 4);
Console.WriteLine($"Sum Result: {sumResult}");
var minus = calc.Minus(4, 2);
Console.WriteLine($"Minus Result: {minus}");
var MultiplyResult = calc.Multiply(3, 4);
Console.WriteLine($"Multiply Result: {MultiplyResult}");
var DivideResult = calc.Divide(10, 2);
Console.WriteLine($"Divide Result: {DivideResult}");
