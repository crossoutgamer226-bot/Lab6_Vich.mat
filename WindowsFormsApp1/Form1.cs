using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        List<double> X = new List<double>();
        List<double> Y = new List<double>();

        double[] polyCoeffs;
        CubicSpline spline;

        public Form1()
        {
            InitializeComponent();
            FillDefaultPoints();
        }

        // ============================
        // 1. Таблица X,Y
        // ============================
        void FillDefaultPoints()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("colX", "X");
            dataGridView1.Columns.Add("colY", "Y");

            double[] X0 = { 5, 7, 9, 11, 12 };
            double[] Y0 = { 3, -2, -2, 4, 15 };

            for (int i = 0; i < X0.Length; i++)
                dataGridView1.Rows.Add(X0[i], Y0[i]);
        }

        void ReadTable()
        {
            X.Clear();
            Y.Clear();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value == null || row.Cells[1].Value == null)
                    continue;

                X.Add(Convert.ToDouble(row.Cells[0].Value));
                Y.Add(Convert.ToDouble(row.Cells[1].Value));
            }
        }

        // ============================
        // 2. Кнопка "Построить"
        // ============================
        private void btnPlot_Click(object sender, EventArgs e)
        {
            ReadTable();
            chart1.Series.Clear();

            double h = double.Parse(txtH.Text.Replace(",", "."));

            // Интерполяционный многочлен
            if (chkPoly.Checked)
            {
                polyCoeffs = InterpolationPolynomial();
                PlotPolynomial();
            }

            // Сплайн
            if (chkSpline.Checked)
            {
                spline = CubicSpline.Build(X.ToArray(), Y.ToArray());
                PlotSpline();
            }

            // Аналитические производные
            if (chkAnalytic.Checked)
            {
                if (polyCoeffs != null) PlotAnalyticPolyDerivatives();
                if (spline != null) PlotAnalyticSplineDerivatives();
            }

            // Численные производные
            if (chkNumeric.Checked)
            {
                if (polyCoeffs != null) PlotNumericPolyDerivatives(h);
                if (spline != null) PlotNumericSplineDerivatives(h);
            }

            ComputeErrors(h);
        }

        // ============================
        // 3. Построение графиков
        // ============================

        void PlotPolynomial()
        {
            var s = chart1.Series.Add("P(x)");
            s.ChartType = SeriesChartType.Line;

            double xmin = X.Min();
            double xmax = X.Max();

            for (double x = xmin; x <= xmax; x += 0.01)
                s.Points.AddXY(x, PolyEval(polyCoeffs, x));
        }

        void PlotSpline()
        {
            var s = chart1.Series.Add("S(x)");
            s.ChartType = SeriesChartType.Line;

            double xmin = X.Min();
            double xmax = X.Max();

            for (double x = xmin; x <= xmax; x += 0.01)
                s.Points.AddXY(x, spline.Evaluate(x));
        }

        void PlotAnalyticPolyDerivatives()
        {
            var s1 = chart1.Series.Add("P'(x) аналитическая");
            s1.ChartType = SeriesChartType.Line;

            var s2 = chart1.Series.Add("P''(x) аналитическая");
            s2.ChartType = SeriesChartType.Line;

            double xmin = X.Min();
            double xmax = X.Max();

            for (double x = xmin; x <= xmax; x += 0.01)
            {
                s1.Points.AddXY(x, PolyDer1(x));
                s2.Points.AddXY(x, PolyDer2(x));
            }
        }

        void PlotAnalyticSplineDerivatives()
        {
            var s1 = chart1.Series.Add("S'(x) аналитическая");
            s1.ChartType = SeriesChartType.Line;

            var s2 = chart1.Series.Add("S''(x) аналитическая");
            s2.ChartType = SeriesChartType.Line;

            double xmin = X.Min();
            double xmax = X.Max();

            for (double x = xmin; x <= xmax; x += 0.01)
            {
                s1.Points.AddXY(x, spline.EvaluateDer1(x));
                s2.Points.AddXY(x, spline.EvaluateDer2(x));
            }
        }

        void PlotNumericPolyDerivatives(double h)
        {
            var s1 = chart1.Series.Add("P'(x) численная");
            s1.ChartType = SeriesChartType.Line;

            var s2 = chart1.Series.Add("P''(x) численная");
            s2.ChartType = SeriesChartType.Line;

            double xmin = X.Min();
            double xmax = X.Max();

            for (double x = xmin + h; x <= xmax - h; x += 0.01)
            {
                s1.Points.AddXY(x, Der1Numeric(xx => PolyEval(polyCoeffs, xx), x, h));
                s2.Points.AddXY(x, Der2Numeric(xx => PolyEval(polyCoeffs, xx), x, h));
            }
        }

        void PlotNumericSplineDerivatives(double h)
        {
            var s1 = chart1.Series.Add("S'(x) численная");
            s1.ChartType = SeriesChartType.Line;

            var s2 = chart1.Series.Add("S''(x) численная");
            s2.ChartType = SeriesChartType.Line;

            double xmin = X.Min();
            double xmax = X.Max();

            for (double x = xmin + h; x <= xmax - h; x += 0.01)
            {
                s1.Points.AddXY(x, Der1Numeric(spline.Evaluate, x, h));
                s2.Points.AddXY(x, Der2Numeric(spline.Evaluate, x, h));
            }
        }

        // ============================
        // 4. Численные производные
        // ============================

        double Der1Numeric(Func<double, double> f, double x, double h)
            => (f(x + h) - f(x - h)) / (2 * h);

        double Der2Numeric(Func<double, double> f, double x, double h)
            => (f(x + h) - 2 * f(x) + f(x - h)) / (h * h);

        // ============================
        // 5. Ошибки
        // ============================

        void ComputeErrors(double h)
        {
            double xmin = X.Min();
            double xmax = X.Max();

            List<double> errors = new List<double>();

            if (polyCoeffs != null)
            {
                for (double x = xmin + h; x <= xmax - h; x += 0.01)
                {
                    double exact = PolyDer1(x);
                    double numeric = Der1Numeric(xx => PolyEval(polyCoeffs, xx), x, h);
                    errors.Add(Math.Abs(exact - numeric));
                }
            }

            if (errors.Count > 0)
                lblErrors.Text = $"Max = {errors.Max():F6}, Mean = {errors.Average():F6}";
        }

        // ============================
        // 6. Функции из лабы 3
        // ============================

        double[] InterpolationPolynomial()
        {
            int n = X.Count;
            float[,] A = new float[n, n];
            float[] b = new float[n];

            for (int i = 0; i < n; i++)
            {
                float val = 1f;
                for (int j = 0; j < n; j++)
                {
                    A[i, j] = val;
                    val *= (float)X[i];
                }
                b[i] = (float)Y[i];
            }

            float[] res = GaussMethod.SelectByLine(A, b);
            double[] result = new double[n];
            for (int i = 0; i < n; i++) result[i] = res[i];
            return result;
        }

        double PolyEval(double[] a, double x)
        {
            double s = 0;
            double p = 1;
            for (int i = 0; i < a.Length; i++)
            {
                s += a[i] * p;
                p *= x;
            }
            return s;
        }

        // ============================
        // 7. Аналитические производные многочлена
        // ============================

        double PolyDer1(double x)
        {
            return polyCoeffs[1]
                 + 2 * polyCoeffs[2] * x
                 + 3 * polyCoeffs[3] * x * x
                 + 4 * polyCoeffs[4] * x * x * x;
        }

        double PolyDer2(double x)
        {
            return 2 * polyCoeffs[2]
                 + 6 * polyCoeffs[3] * x
                 + 12 * polyCoeffs[4] * x * x;
        }
    }
}
