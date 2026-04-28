using System;

class Program
{
    // Вариант 5 → v = 5
    const float v = 5f;

    // Функция f(x) = v * x^2
    static float F(float x)
    {
        return v * x * x;
    }

    // Точная производная f'(x) = 10x
    static float ExactDerivative(float x)
    {
        return 10f * x;
    }

    // Правая разностная производная
    static float RightDiff(float x, float h)
    {
        return (F(x + h) - F(x)) / h;
    }

    static void Main()
    {
        // Точки, в которых считаем производную
        float[] xs = new float[]
        {
            1e-2f,   // 10^-2
            1e-1f,   // 10^-1
            1f,      // 1
            10f,     // 10
            1e2f     // 10^2
        };

        // Шаги h: 10^-1 ... 10^-8
        float[] hs = new float[]
        {
            1e-1f,
            1e-2f,
            1e-3f,
            1e-4f,
            1e-5f,
            1e-6f,
            1e-7f,
            1e-8f
        };

        Console.WriteLine("Численное дифференцирование (правая разность, float)");
        Console.WriteLine("f(x) = 5x^2, f'(x) = 10x\n");

        foreach (float x in xs)
        {
            Console.WriteLine($"Точка x = {x}");
            Console.WriteLine("h\t\tapprox\t\t exact\t\t absError\t relError");

            float exact = ExactDerivative(x);

            foreach (float h in hs)
            {
                float approx = RightDiff(x, h);
                float absError = MathF.Abs(approx - exact);
                float relError = exact != 0f ? absError / MathF.Abs(exact) : 0f;

                Console.WriteLine(
                    $"{h:E1}\t{approx:E7}\t{exact:E7}\t{absError:E7}\t{relError:E7}");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Готово.");
    }
}
