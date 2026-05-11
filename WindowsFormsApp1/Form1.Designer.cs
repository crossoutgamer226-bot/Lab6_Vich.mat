namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnPlot = new System.Windows.Forms.Button();
            this.chkPoly = new System.Windows.Forms.CheckBox();
            this.chkSpline = new System.Windows.Forms.CheckBox();
            this.chkAnalytic = new System.Windows.Forms.CheckBox();
            this.chkNumeric = new System.Windows.Forms.CheckBox();
            this.txtH = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblErrors = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colX,
            this.colY});
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(243, 200);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // colX
            // 
            this.colX.HeaderText = "X";
            this.colX.Name = "colX";
            // 
            // colY
            // 
            this.colY.HeaderText = "Y";
            this.colY.Name = "colY";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(264, 0);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(600, 400);
            this.chart1.TabIndex = 1;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click_1);
            // 
            // btnPlot
            // 
            this.btnPlot.Location = new System.Drawing.Point(12, 206);
            this.btnPlot.Name = "btnPlot";
            this.btnPlot.Size = new System.Drawing.Size(120, 40);
            this.btnPlot.TabIndex = 2;
            this.btnPlot.Text = "Построить";
            this.btnPlot.UseVisualStyleBackColor = true;
            this.btnPlot.Click += new System.EventHandler(this.btnPlot_Click);
            // 
            // chkPoly
            // 
            this.chkPoly.AutoSize = true;
            this.chkPoly.Location = new System.Drawing.Point(12, 252);
            this.chkPoly.Name = "chkPoly";
            this.chkPoly.Size = new System.Drawing.Size(123, 17);
            this.chkPoly.TabIndex = 3;
            this.chkPoly.Text = "Интерп. многочлен";
            this.chkPoly.UseVisualStyleBackColor = true;
            this.chkPoly.CheckedChanged += new System.EventHandler(this.chkPoly_CheckedChanged);
            // 
            // chkSpline
            // 
            this.chkSpline.AutoSize = true;
            this.chkSpline.Location = new System.Drawing.Point(12, 275);
            this.chkSpline.Name = "chkSpline";
            this.chkSpline.Size = new System.Drawing.Size(63, 17);
            this.chkSpline.TabIndex = 4;
            this.chkSpline.Text = "Сплайн";
            this.chkSpline.UseVisualStyleBackColor = true;
            this.chkSpline.CheckedChanged += new System.EventHandler(this.chkSpline_CheckedChanged);
            // 
            // chkAnalytic
            // 
            this.chkAnalytic.AutoSize = true;
            this.chkAnalytic.Location = new System.Drawing.Point(12, 298);
            this.chkAnalytic.Name = "chkAnalytic";
            this.chkAnalytic.Size = new System.Drawing.Size(174, 17);
            this.chkAnalytic.TabIndex = 5;
            this.chkAnalytic.Text = "Аналитические производные";
            this.chkAnalytic.UseVisualStyleBackColor = true;
            this.chkAnalytic.CheckedChanged += new System.EventHandler(this.chkAnalytic_CheckedChanged);
            // 
            // chkNumeric
            // 
            this.chkNumeric.AutoSize = true;
            this.chkNumeric.Location = new System.Drawing.Point(12, 321);
            this.chkNumeric.Name = "chkNumeric";
            this.chkNumeric.Size = new System.Drawing.Size(155, 17);
            this.chkNumeric.TabIndex = 6;
            this.chkNumeric.Text = "Численные производные";
            this.chkNumeric.UseVisualStyleBackColor = true;
            this.chkNumeric.CheckedChanged += new System.EventHandler(this.chkNumeric_CheckedChanged);
            // 
            // txtH
            // 
            this.txtH.Location = new System.Drawing.Point(178, 217);
            this.txtH.Name = "txtH";
            this.txtH.Size = new System.Drawing.Size(80, 20);
            this.txtH.TabIndex = 7;
            this.txtH.Text = "0.01";
            this.txtH.TextChanged += new System.EventHandler(this.txtH_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(133, 220);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Шаг h:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblErrors
            // 
            this.lblErrors.AutoSize = true;
            this.lblErrors.Location = new System.Drawing.Point(12, 341);
            this.lblErrors.Name = "lblErrors";
            this.lblErrors.Size = new System.Drawing.Size(110, 13);
            this.lblErrors.TabIndex = 9;
            this.lblErrors.Text = "Ошибки будут здесь";
            this.lblErrors.Click += new System.EventHandler(this.lblErrors_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(881, 526);
            this.Controls.Add(this.lblErrors);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtH);
            this.Controls.Add(this.chkNumeric);
            this.Controls.Add(this.chkAnalytic);
            this.Controls.Add(this.chkSpline);
            this.Controls.Add(this.chkPoly);
            this.Controls.Add(this.btnPlot);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.CheckBox chkPoly;
        private System.Windows.Forms.CheckBox chkSpline;
        private System.Windows.Forms.CheckBox chkAnalytic;
        private System.Windows.Forms.CheckBox chkNumeric;
        private System.Windows.Forms.TextBox txtH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblErrors;
    }
}

