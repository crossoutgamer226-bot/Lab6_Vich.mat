using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BuildSpline();
        }

        // -----------------------------
        // 1. Узлы интерполяции (вариант 5)
        // -----------------------------
        double[] X = { 5, 7, 9, 11, 12 };
        double[] Y = { 3, -2, -2, 4, 15 };

        // -----------------------------
        // 2. Коэффициенты многочлена (вариант 5)
        // P(x) = 3180 -1433x +243.5x^2 -18x^3 +0.5x^4
        // -----------------------------
        double[] PolyA = { 3180, -1433, 243.5, -18, 0.5 };

        // -----------------------------
        // 3. Коэффициенты кубического сплайна
        // -----------------------------
        double[] Sa, Sb, Sc, Sd;

        // -----------------------------
        // 4. Построение натурального кубического сплайна
        // -----------------------------
        void BuildSpline()
        {
            int n = X.Length;

            Sa = new double[n - 1];
            Sb = new double[n - 1];
            Sc = new double[n];
            Sd = new double[n - 1];

            double[] h = new double[n - 1];
            for (int i = 0; i < n - 1; i++)
                h[i] = X[i + 1] - X[i];

            double[] alpha = new double[n];
            double[] beta = new double[n];

            alpha[0] = 0;
            beta[0] = 0;

            for (int i = 1; i < n - 1; i++)
            {
                double A = h[i - 1];
                double C = 2 * (h[i - 1] + h[i]);
                double B = h[i];
                double F = 6 * ((Y[i + 1] - Y[i]) / h[i] - (Y[i] - Y[i - 1]) / h[i - 1]);

                double z = A * alpha[i - 1] + C;
                alpha[i] = -B / z;
                beta[i] = (F - A * beta[i - 1]) / z;
            }

            Sc[n - 1] = 0;

            for (int i = n - 2; i >= 0; i--)
                Sc[i] = alpha[i] * Sc[i + 1] + beta[i];

            for (int i = 0; i < n - 1; i++)
            {
                Sa[i] = Y[i];
                Sb[i] = (Y[i + 1] - Y[i]) / h[i] - h[i] * (2 * Sc[i] + Sc[i + 1]) / 6;
                Sd[i] = (Sc[i + 1] - Sc[i]) / h[i];
                Sc[i] = Sc[i] / 2;
            }
        }

        // -----------------------------
        // 5. Интерполяционный многочлен
        // -----------------------------
        double Poly(double x)
        {
            double s = 0;
            for (int i = 0; i < PolyA.Length; i++)
                s += PolyA[i] * Math.Pow(x, i);
            return s;
        }

        double Poly1(double x)
        {
            double s = 0;
            for (int i = 1; i < PolyA.Length; i++)
                s += i * PolyA[i] * Math.Pow(x, i - 1);
            return s;
        }

        double Poly2(double x)
        {
            double s = 0;
            for (int i = 2; i < PolyA.Length; i++)
                s += i * (i - 1) * PolyA[i] * Math.Pow(x, i - 2);
            return s;
        }

        // -----------------------------
        // 6. Кубический сплайн
        // -----------------------------
        int FindInterval(double x)
        {
            for (int i = 0; i < X.Length - 1; i++)
                if (x >= X[i] && x <= X[i + 1])
                    return i;
            return X.Length - 2;
        }

        double Spline(double x)
        {
            int i = FindInterval(x);
            double dx = x - X[i];
            return Sa[i] + Sb[i] * dx + Sc[i] * dx * dx + Sd[i] * dx * dx * dx;
        }

        double Spline1(double x)
        {
            int i = FindInterval(x);
            double dx = x - X[i];
            return Sb[i] + 2 * Sc[i] * dx + 3 * Sd[i] * dx * dx;
        }

        double Spline2(double x)
        {
            int i = FindInterval(x);
            double dx = x - X[i];
            return 2 * Sc[i] + 6 * Sd[i] * dx;
        }

        // Пустые обработчики чекбоксов можно оставить
        private void checkP1_CheckedChanged(object sender, EventArgs e) { }
        private void checkP2_CheckedChanged(object sender, EventArgs e) { }
        private void checkP3_CheckedChanged(object sender, EventArgs e) { }
        private void checkP4_CheckedChanged(object sender, EventArgs e) { }

        // -----------------------------
        // 7. Построение графиков + погрешности
        // -----------------------------
        private void buttonCompute_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();

            double[] steps = { 0.1, 0.01, 0.001 };

            foreach (double step in steps)
            {
                List<double> errors = new List<double>();

                var p1 = checkP1.Checked ? chart1.Series.Add($"P'(x), h={step}") : null;
                var p2 = checkP2.Checked ? chart1.Series.Add($"P''(x), h={step}") : null;
                var s1 = checkP3.Checked ? chart1.Series.Add($"S'(x), h={step}") : null;
                var s2 = checkP4.Checked ? chart1.Series.Add($"S''(x), h={step}") : null;

                if (p1 != null) p1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                if (p2 != null) p2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                if (s1 != null) s1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                if (s2 != null) s2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

                for (double x = X[0]; x <= X[X.Length - 1]; x += step)
                {
                    if (p1 != null) p1.Points.AddXY(x, Poly1(x));
                    if (p2 != null) p2.Points.AddXY(x, Poly2(x));
                    if (s1 != null) s1.Points.AddXY(x, Spline1(x));
                    if (s2 != null) s2.Points.AddXY(x, Spline2(x));

                    if (p1 != null && s1 != null)
                    {
                        double exact = Poly1(x);
                        double approx = Spline1(x);
                        double err = Math.Abs(exact - approx);
                        errors.Add(err);
                    }
                }

                if (p1 != null && s1 != null && errors.Count > 0)
                {
                    double maxErr = errors.Max();
                    double avgErr = errors.Average();
                    MessageBox.Show($"h = {step}\nМакс. ошибка = {maxErr}\nСредняя ошибка = {avgErr}");
                }
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {
            // ничего не делаем
        }
    }
}
