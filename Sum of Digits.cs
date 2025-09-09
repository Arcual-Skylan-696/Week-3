using System;
class Program {
    static void Main() {
        int num = 1234567, sum = 0;
        while (num > 0) {
            int digit = num % 10;
            if (digit % 2 == 1) sum += digit;
            num /= 10;
        }
        Console.WriteLine(sum);
    }
}