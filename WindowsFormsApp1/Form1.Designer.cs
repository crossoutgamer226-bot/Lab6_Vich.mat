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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.buttonCompute = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.checkP1 = new System.Windows.Forms.CheckBox();
            this.checkP2 = new System.Windows.Forms.CheckBox();
            this.checkP3 = new System.Windows.Forms.CheckBox();
            this.checkP4 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonCompute
            // 
            this.buttonCompute.Location = new System.Drawing.Point(12, 40);
            this.buttonCompute.Name = "buttonCompute";
            this.buttonCompute.Size = new System.Drawing.Size(159, 74);
            this.buttonCompute.TabIndex = 0;
            this.buttonCompute.Text = "Посчитать";
            this.buttonCompute.UseVisualStyleBackColor = true;
            this.buttonCompute.Click += new System.EventHandler(this.buttonCompute_Click);
            // 
            // chart1
            // 
            chartArea4.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart1.Legends.Add(legend4);
            this.chart1.Location = new System.Drawing.Point(177, 12);
            this.chart1.Name = "chart1";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(986, 624);
            this.chart1.TabIndex = 1;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // checkP1
            // 
            this.checkP1.AutoSize = true;
            this.checkP1.Location = new System.Drawing.Point(12, 162);
            this.checkP1.Name = "checkP1";
            this.checkP1.Size = new System.Drawing.Size(129, 20);
            this.checkP1.TabIndex = 2;
            this.checkP1.Text = "P\'(x) многочлен";
            this.checkP1.UseVisualStyleBackColor = true;
            this.checkP1.CheckedChanged += new System.EventHandler(this.checkP1_CheckedChanged);
            // 
            // checkP2
            // 
            this.checkP2.AutoSize = true;
            this.checkP2.Location = new System.Drawing.Point(12, 188);
            this.checkP2.Name = "checkP2";
            this.checkP2.Size = new System.Drawing.Size(132, 20);
            this.checkP2.TabIndex = 3;
            this.checkP2.Text = "P\'\'(x) многочлен";
            this.checkP2.UseVisualStyleBackColor = true;
            this.checkP2.CheckedChanged += new System.EventHandler(this.checkP2_CheckedChanged);
            // 
            // checkP3
            // 
            this.checkP3.AutoSize = true;
            this.checkP3.Location = new System.Drawing.Point(12, 214);
            this.checkP3.Name = "checkP3";
            this.checkP3.Size = new System.Drawing.Size(105, 20);
            this.checkP3.TabIndex = 4;
            this.checkP3.Text = "S\'(x) сплайн";
            this.checkP3.UseVisualStyleBackColor = true;
            this.checkP3.CheckedChanged += new System.EventHandler(this.checkP3_CheckedChanged);
            // 
            // checkP4
            // 
            this.checkP4.AutoSize = true;
            this.checkP4.Location = new System.Drawing.Point(12, 240);
            this.checkP4.Name = "checkP4";
            this.checkP4.Size = new System.Drawing.Size(108, 20);
            this.checkP4.TabIndex = 5;
            this.checkP4.Text = "S\'\'(x) сплайн";
            this.checkP4.UseVisualStyleBackColor = true;
            this.checkP4.CheckedChanged += new System.EventHandler(this.checkP4_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1175, 648);
            this.Controls.Add(this.checkP4);
            this.Controls.Add(this.checkP3);
            this.Controls.Add(this.checkP2);
            this.Controls.Add(this.checkP1);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.buttonCompute);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCompute;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.CheckBox checkP1;
        private System.Windows.Forms.CheckBox checkP2;
        private System.Windows.Forms.CheckBox checkP3;
        private System.Windows.Forms.CheckBox checkP4;
    }
}

