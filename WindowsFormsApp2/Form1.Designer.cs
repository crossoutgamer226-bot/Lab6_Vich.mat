namespace WindowsFormsApp2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxControls = new System.Windows.Forms.GroupBox();
            this.dataGridErrors = new System.Windows.Forms.DataGridView();
            this.btnCompute = new System.Windows.Forms.Button();
            this.txtH3 = new System.Windows.Forms.TextBox();
            this.txtH2 = new System.Windows.Forms.TextBox();
            this.txtH1 = new System.Windows.Forms.TextBox();
            this.labelH = new System.Windows.Forms.Label();
            this.labelObject = new System.Windows.Forms.Label();
            this.cmbObject = new System.Windows.Forms.ComboBox();
            this.labelDerivative = new System.Windows.Forms.Label();
            this.cmbDerivative = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBoxControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridErrors)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(240, 684);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // chart1
            // 
            chartArea6.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea6);
            this.chart1.Dock = System.Windows.Forms.DockStyle.Top;
            legend6.Name = "Legend1";
            this.chart1.Legends.Add(legend6);
            this.chart1.Location = new System.Drawing.Point(240, 0);
            this.chart1.Name = "chart1";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chart1.Series.Add(series6);
            this.chart1.Size = new System.Drawing.Size(1083, 456);
            this.chart1.TabIndex = 1;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // groupBoxControls
            // 
            this.groupBoxControls.Controls.Add(this.cmbDerivative);
            this.groupBoxControls.Controls.Add(this.labelDerivative);
            this.groupBoxControls.Controls.Add(this.dataGridErrors);
            this.groupBoxControls.Controls.Add(this.btnCompute);
            this.groupBoxControls.Controls.Add(this.txtH3);
            this.groupBoxControls.Controls.Add(this.txtH2);
            this.groupBoxControls.Controls.Add(this.txtH1);
            this.groupBoxControls.Controls.Add(this.labelH);
            this.groupBoxControls.Controls.Add(this.labelObject);
            this.groupBoxControls.Controls.Add(this.cmbObject);
            this.groupBoxControls.Location = new System.Drawing.Point(246, 462);
            this.groupBoxControls.Name = "groupBoxControls";
            this.groupBoxControls.Size = new System.Drawing.Size(870, 210);
            this.groupBoxControls.TabIndex = 2;
            this.groupBoxControls.TabStop = false;
            this.groupBoxControls.Text = "Настройки";
            this.groupBoxControls.Enter += new System.EventHandler(this.groupBoxControls_Enter);
            // 
            // dataGridErrors
            // 
            this.dataGridErrors.AllowUserToAddRows = false;
            this.dataGridErrors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridErrors.Location = new System.Drawing.Point(176, 50);
            this.dataGridErrors.Name = "dataGridErrors";
            this.dataGridErrors.RowHeadersVisible = false;
            this.dataGridErrors.Size = new System.Drawing.Size(502, 150);
            this.dataGridErrors.TabIndex = 7;
            this.dataGridErrors.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridErrors_CellContentClick);
            // 
            // btnCompute
            // 
            this.btnCompute.Location = new System.Drawing.Point(699, 19);
            this.btnCompute.Name = "btnCompute";
            this.btnCompute.Size = new System.Drawing.Size(133, 48);
            this.btnCompute.TabIndex = 6;
            this.btnCompute.Text = "Посчитать и построить";
            this.btnCompute.UseVisualStyleBackColor = true;
            this.btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            // 
            // txtH3
            // 
            this.txtH3.Location = new System.Drawing.Point(70, 102);
            this.txtH3.Name = "txtH3";
            this.txtH3.Size = new System.Drawing.Size(100, 20);
            this.txtH3.TabIndex = 5;
            this.txtH3.Text = "0.001";
            this.txtH3.TextChanged += new System.EventHandler(this.txtH3_TextChanged);
            // 
            // txtH2
            // 
            this.txtH2.Location = new System.Drawing.Point(70, 76);
            this.txtH2.Name = "txtH2";
            this.txtH2.Size = new System.Drawing.Size(100, 20);
            this.txtH2.TabIndex = 4;
            this.txtH2.Text = "0.01";
            this.txtH2.TextChanged += new System.EventHandler(this.txtH2_TextChanged);
            // 
            // txtH1
            // 
            this.txtH1.Location = new System.Drawing.Point(70, 50);
            this.txtH1.Name = "txtH1";
            this.txtH1.Size = new System.Drawing.Size(100, 20);
            this.txtH1.TabIndex = 3;
            this.txtH1.Text = "0.1";
            this.txtH1.TextChanged += new System.EventHandler(this.txtH1_TextChanged);
            // 
            // labelH
            // 
            this.labelH.AutoSize = true;
            this.labelH.Location = new System.Drawing.Point(16, 79);
            this.labelH.Name = "labelH";
            this.labelH.Size = new System.Drawing.Size(39, 13);
            this.labelH.TabIndex = 2;
            this.labelH.Text = "Шаг h:";
            this.labelH.Click += new System.EventHandler(this.labelH_Click);
            // 
            // labelObject
            // 
            this.labelObject.AutoSize = true;
            this.labelObject.Location = new System.Drawing.Point(16, 19);
            this.labelObject.Name = "labelObject";
            this.labelObject.Size = new System.Drawing.Size(48, 13);
            this.labelObject.TabIndex = 1;
            this.labelObject.Text = "Объект:";
            this.labelObject.Click += new System.EventHandler(this.labelObject_Click);
            // 
            // cmbObject
            // 
            this.cmbObject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbObject.FormattingEnabled = true;
            this.cmbObject.Location = new System.Drawing.Point(70, 16);
            this.cmbObject.Name = "cmbObject";
            this.cmbObject.Size = new System.Drawing.Size(200, 21);
            this.cmbObject.TabIndex = 0;
            this.cmbObject.SelectedIndexChanged += new System.EventHandler(this.cmbObject_SelectedIndexChanged);
            // 
            // labelDerivative
            // 
            this.labelDerivative.AutoSize = true;
            this.labelDerivative.Location = new System.Drawing.Point(700, 79);
            this.labelDerivative.Name = "labelDerivative";
            this.labelDerivative.Size = new System.Drawing.Size(78, 13);
            this.labelDerivative.TabIndex = 8;
            this.labelDerivative.Text = "Производная:";
            this.labelDerivative.Click += new System.EventHandler(this.labelDerivative_Click);
            // 
            // cmbDerivative
            // 
            this.cmbDerivative.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDerivative.FormattingEnabled = true;
            this.cmbDerivative.Location = new System.Drawing.Point(703, 95);
            this.cmbDerivative.Name = "cmbDerivative";
            this.cmbDerivative.Size = new System.Drawing.Size(150, 21);
            this.cmbDerivative.TabIndex = 9;
            this.cmbDerivative.SelectedIndexChanged += new System.EventHandler(this.cmbDerivative_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1323, 684);
            this.Controls.Add(this.groupBoxControls);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBoxControls.ResumeLayout(false);
            this.groupBoxControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridErrors)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.GroupBox groupBoxControls;
        private System.Windows.Forms.TextBox txtH3;
        private System.Windows.Forms.TextBox txtH2;
        private System.Windows.Forms.TextBox txtH1;
        private System.Windows.Forms.Label labelH;
        private System.Windows.Forms.Label labelObject;
        private System.Windows.Forms.ComboBox cmbObject;
        private System.Windows.Forms.DataGridView dataGridErrors;
        private System.Windows.Forms.Button btnCompute;
        private System.Windows.Forms.Label labelDerivative;
        private System.Windows.Forms.ComboBox cmbDerivative;
    }
}

