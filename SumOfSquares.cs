using System;
using System.Numerics;
using System.Runtime.CompilerServices;

public static class SumOfTwoSquares
{
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool IsSumOfTwoSquares(int n)
    {
        if (n < 0) return false;
        if (n == 0) return true;

        while ((n & 3) == 0) 
            n >>= 2;

        while ((n & 1) == 0)
            n >>= 1;

        for (int factor = 3; factor * factor <= n; factor += 2)
        {
            if (n % factor != 0) continue;

            int count = 0;
            while (n % factor == 0)
            {
                count++;
                n /= factor;
            }

            if ((factor & 3) == 3 && (count & 1) == 1)
                return false;
        }

        if (n > 1 && (n & 3) == 3)
            return false;

        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool IsSumOfTwoSquares(long n)
    {
        if (n < 0) return false;
        if (n == 0) return true;

        // Remove factors of 4
        while ((n & 3) == 0)
            n >>= 2;

        // Remove factors of 2
        while ((n & 1) == 0)
            n >>= 1;

        for (long factor = 3; factor * factor <= n; factor += 2)
        {
            if (n % factor != 0) continue;

            int count = 0;
            while (n % factor == 0)
            {
                count++;
                n /= factor;
            }

            if ((factor & 3) == 3 && (count & 1) == 1)
                return false;
        }

        if (n > 1 && (n & 3) == 3)
            return false;

        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool IsSumOfTwoSquaresFast(int n)
    {
        if (n < 0) return false;

        if (n <= 2) return true;

        while ((n & 3) == 0) n >>= 2;
        if (n == 1) return true;

        while ((n & 1) == 0) n >>= 1;

        if (n % 3 == 0)
        {
            int cnt = 0;
            while (n % 3 == 0) { n /= 3; cnt++; }
            if ((cnt & 1) == 1) return false;
        }

        int sqrt = (int)Math.Sqrt(n);
        for (int i = 5; i <= sqrt; i += 4)
        {
            if (n % i != 0) continue;
            int cnt = 0;
            while (n % i == 0) { n /= i; cnt++; }
            if ((i & 3) == 3 && (cnt & 1) == 1) return false;

            int j = i + 2;
            if (j > sqrt) break;
            if (n % j != 0) continue;
            cnt = 0;
            while (n % j == 0) { n /= j; cnt++; }
            if ((j & 3) == 3 && (cnt & 1) == 1) return false;
        }

        return n == 1 || (n & 3) != 3;
    }
}