using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        List<double> X = new List<double>();
        List<double> Y = new List<double>();

        public Form1()
        {
            InitializeComponent();
            InitUI();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }
        private void groupBoxControls_Enter(object sender, EventArgs e) { }
        private void cmbObject_SelectedIndexChanged(object sender, EventArgs e) { }
        private void labelObject_Click(object sender, EventArgs e) { }
        private void labelH_Click(object sender, EventArgs e) { }
        private void txtH1_TextChanged(object sender, EventArgs e) { }
        private void txtH2_TextChanged(object sender, EventArgs e) { }
        private void txtH3_TextChanged(object sender, EventArgs e) { }
        private void dataGridErrors_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        void InitUI()
        {
            InitNodesTable();
            InitErrorGrid();
            FillDefaultPoints();

            cmbObject.Items.Add("Интерполяционный многочлен");
            cmbObject.Items.Add("Кубический сплайн");
            cmbObject.SelectedIndex = 0;

            cmbDerivative.Items.Add("1-я производная");
            cmbDerivative.Items.Add("2-я производная");
            cmbDerivative.SelectedIndex = 0;

            txtH1.Text = "0.2";
            txtH2.Text = "0.03";
            txtH3.Text = "0.002";
        }

        void InitNodesTable()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("colX", "X");
            dataGridView1.Columns.Add("colY", "Y");
        }

        void InitErrorGrid()
        {
            dataGridErrors.Columns.Clear();
            dataGridErrors.Columns.Add("colH", "h");
            dataGridErrors.Columns.Add("colMax1", "max |err| (1-я)");
            dataGridErrors.Columns.Add("colMean1", "mean |err| (1-я)");
            dataGridErrors.Columns.Add("colMax2", "max |err| (2-я)");
            dataGridErrors.Columns.Add("colMean2", "mean |err| (2-я)");
        }

        void FillDefaultPoints()
        {
            dataGridView1.Rows.Clear();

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

        double ParseH(string s)
        {
            double v;
            if (!double.TryParse(
                s.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out v))
            {
                MessageBox.Show($"Некорректный шаг h: {s}. Использую значение 0.01");
                return 0.01;
            }
            return v;
        }

        double NumDeriv1(Func<double, double> f, double x, double h)
        {
            return (f(x + h) - f(x - h)) / (2.0 * h);
        }

        double NumDeriv2(Func<double, double> f, double x, double h)
        {
            return (f(x + h) - 2.0 * f(x) + f(x - h)) / (h * h);
        }

        double[] InterpolationPolynomial()
        {
            int n = X.Count;
            double[,] A = new double[n, n];
            double[] b = new double[n];

            for (int i = 0; i < n; i++)
            {
                double val = 1;
                for (int j = 0; j < n; j++)
                {
                    A[i, j] = val;
                    val *= X[i];
                }
                b[i] = Y[i];
            }

            return GaussSolve(A, b);
        }

        double[] GaussSolve(double[,] A, double[] b)
        {
            int n = b.Length;

            for (int k = 0; k < n; k++)
            {
                int max = k;
                for (int i = k + 1; i < n; i++)
                    if (Math.Abs(A[i, k]) > Math.Abs(A[max, k]))
                        max = i;

                for (int j = 0; j < n; j++)
                {
                    double tmp = A[k, j];
                    A[k, j] = A[max, j];
                    A[max, j] = tmp;
                }

                {
                    double tmp = b[k];
                    b[k] = b[max];
                    b[max] = tmp;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double factor = A[i, k] / A[k, k];
                    for (int j = k; j < n; j++)
                        A[i, j] -= factor * A[k, j];
                    b[i] -= factor * b[k];
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                    sum += A[i, j] * x[j];
                x[i] = (b[i] - sum) / A[i, i];
            }

            return x;
        }

        double PolyEval(double[] a, double x)
        {
            double s = 0, p = 1;
            for (int i = 0; i < a.Length; i++)
            {
                s += a[i] * p;
                p *= x;
            }
            return s;
        }

        double PolyDeriv1(double[] a, double x)
        {
            return a[1] + 2 * a[2] * x + 3 * a[3] * x * x + 4 * a[4] * x * x * x;
        }

        double PolyDeriv2(double[] a, double x)
        {
            return 2 * a[2] + 6 * a[3] * x + 12 * a[4] * x * x;
        }

        public class CubicSpline
        {
            double[] x, a, b, c, d;

            CubicSpline(double[] x, double[] a, double[] b, double[] c, double[] d)
            {
                this.x = x; this.a = a; this.b = b; this.c = c; this.d = d;
            }

            public static CubicSpline Build(double[] X, double[] F)
            {
                int n = X.Length - 1;
                double[] h = new double[n + 1];
                for (int i = 1; i <= n; i++)
                    h[i] = X[i] - X[i - 1];

                double[] c = new double[n + 1];
                c[0] = 0; c[n] = 0;

                if (n > 1)
                {
                    int m = n - 1;
                    double[] A = new double[m];
                    double[] B = new double[m];
                    double[] C = new double[m];
                    double[] D = new double[m];

                    for (int i = 2; i <= n; i++)
                    {
                        int k = i - 2;
                        A[k] = h[i - 1];
                        B[k] = 2 * (h[i - 1] + h[i]);
                        C[k] = h[i];
                        D[k] = 3 * ((F[i] - F[i - 1]) / h[i] - (F[i - 1] - F[i - 2]) / h[i - 1]);
                    }

                    double[] alpha = new double[m];
                    double[] beta = new double[m];

                    alpha[0] = -C[0] / B[0];
                    beta[0] = D[0] / B[0];

                    for (int i = 1; i < m; i++)
                    {
                        double denom = B[i] + A[i] * alpha[i - 1];
                        alpha[i] = -C[i] / denom;
                        beta[i] = (D[i] - A[i] * beta[i - 1]) / denom;
                    }

                    c[n - 1] = beta[m - 1];
                    for (int i = m - 2; i >= 0; i--)
                        c[i + 1] = alpha[i] * c[i + 2] + beta[i];
                }

                double[] a = new double[n];
                double[] b = new double[n];
                double[] d = new double[n];

                for (int i = 1; i <= n; i++)
                {
                    a[i - 1] = F[i - 1];
                    b[i - 1] = (F[i] - F[i - 1]) / h[i] - (c[i] + 2 * c[i - 1]) * h[i] / 3;
                    d[i - 1] = (c[i] - c[i - 1]) / (3 * h[i]);
                }

                double[] cSeg = new double[n];
                for (int i = 0; i < n; i++)
                    cSeg[i] = c[i];

                return new CubicSpline(X, a, b, cSeg, d);
            }

            int FindSegment(double xq)
            {
                int n = x.Length - 1;
                if (xq <= x[0]) return 0;
                if (xq >= x[n]) return n - 1;

                for (int i = 0; i < n; i++)
                    if (xq >= x[i] && xq <= x[i + 1])
                        return i;

                return n - 1;
            }

            public double Evaluate(double xq)
            {
                int i = FindSegment(xq);
                double t = xq - x[i];
                return a[i] + b[i] * t + c[i] * t * t + d[i] * t * t * t;
            }

            public double Deriv1(double xq)
            {
                int i = FindSegment(xq);
                double t = xq - x[i];
                return b[i] + 2 * c[i] * t + 3 * d[i] * t * t;
            }

            public double Deriv2(double xq)
            {
                int i = FindSegment(xq);
                double t = xq - x[i];
                return 2 * c[i] + 6 * d[i] * t;
            }
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            ReadTable();
            dataGridErrors.Rows.Clear();
            chart1.Series.Clear();

            double[] hValues =
            {
                ParseH(txtH1.Text),
                ParseH(txtH2.Text),
                ParseH(txtH3.Text)
            };

            string obj = cmbObject.SelectedItem.ToString();

            Func<double, double> fA = null;
            Func<double, double> fA1 = null;
            Func<double, double> fA2 = null;

            if (obj == "Интерполяционный многочлен")
            {
                var a = InterpolationPolynomial();
                fA = x => PolyEval(a, x);
                fA1 = x => PolyDeriv1(a, x);
                fA2 = x => PolyDeriv2(a, x);
            }
            else
            {
                var spline = CubicSpline.Build(X.ToArray(), Y.ToArray());
                fA = x => spline.Evaluate(x);
                fA1 = x => spline.Deriv1(x);
                fA2 = x => spline.Deriv2(x);
            }

            double xmin = X.Min();
            double xmax = X.Max();

            bool first = cmbDerivative.SelectedIndex == 0;

            // === Аналитическая производная (LightGreen, 7) ===
            var sA = chart1.Series.Add(first ? "Аналитическая 1-я" : "Аналитическая 2-я");
            sA.ChartType = SeriesChartType.Line;
            sA.Color = System.Drawing.Color.LightGreen;
            sA.BorderWidth = 7;

            int N = 300;
            var gridA = Enumerable.Range(0, N)
                .Select(i => xmin + i * (xmax - xmin) / (N - 1))
                .ToList();

            foreach (double x in gridA)
            {
                double ya = first ? fA1(x) : fA2(x);
                sA.Points.AddXY(x, ya);
            }

            var numStyles = new (System.Drawing.Color color, int width)[]
            {
                (System.Drawing.Color.Gold, 6),
                (System.Drawing.Color.Red, 5),
                (System.Drawing.Color.MediumVioletRed, 4)
            };

            int colorIndex = 0;

            foreach (double h in hValues)
            {
                var style = numStyles[colorIndex % numStyles.Length];

                var sN = chart1.Series.Add(first ? $"Численная 1-я (h={h})" : $"Численная 2-я (h={h})");
                sN.ChartType = SeriesChartType.Line;
                sN.Color = style.color;
                sN.BorderWidth = style.width;
                sN.BorderDashStyle = ChartDashStyle.DashDotDot;

                colorIndex++;

                double maxErr = 0;
                double sumErr = 0;
                int count = 0;

                var grid = Enumerable.Range(0, N)
                    .Select(i => xmin + h + i * (xmax - xmin - 2 * h) / (N - 1))
                    .ToList();

                foreach (double x in grid)
                {
                    double ya = first ? fA1(x) : fA2(x);
                    double yn = first ? NumDeriv1(fA, x, h) : NumDeriv2(fA, x, h);

                    double err = Math.Abs(ya - yn);
                    maxErr = Math.Max(maxErr, err);
                    sumErr += err;
                    count++;

                    sN.Points.AddXY(x, yn);
                }

                double meanErr = sumErr / count;

                if (first)
                    dataGridErrors.Rows.Add(h, maxErr, meanErr, "-", "-");
                else
                    dataGridErrors.Rows.Add(h, "-", "-", maxErr, meanErr);
            }
        }

        private void labelDerivative_Click(object sender, EventArgs e) { }
        private void cmbDerivative_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
