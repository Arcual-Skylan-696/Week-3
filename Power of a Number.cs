using System;
class Program {
    static void Main() {
        int baseNum = 2, exponent = 5, result = 1;
        for (int i = 1; i <= exponent; i++) {
            result *= baseNum;
        }
        Console.WriteLine(result);
    }
}