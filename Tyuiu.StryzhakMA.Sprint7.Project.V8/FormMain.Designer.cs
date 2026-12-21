namespace Tyuiu.StryzhakMA.Sprint7.Project.V8
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            menuStripMain_SMA = new MenuStrip();
            ToolStripMenuItemFile_SMA = new ToolStripMenuItem();
            ToolStripMenuItemOpen_SMA = new ToolStripMenuItem();
            ToolStripMenuItemSave_SMA = new ToolStripMenuItem();
            ToolStripMenuItemExit_SMA = new ToolStripMenuItem();
            ToolStripMenuItemData_SMA = new ToolStripMenuItem();
            ToolStripMenuItemFilter_SMA = new ToolStripMenuItem();
            ToolStripMenuItemSort_SMA = new ToolStripMenuItem();
            ToolStripMenuItemStats_SMA = new ToolStripMenuItem();
            ToolStripMenuItemHelp_SMA = new ToolStripMenuItem();
            ToolStripMenuItemAbout_SMA = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButtonOpen_SMA = new ToolStripButton();
            toolStripButtonSave_SMA = new ToolStripButton();
            toolStripButtonFilter_SMA = new ToolStripButton();
            toolStripButtonSort_SMA = new ToolStripButton();
            toolStripButtonDone_SMA = new ToolStripButton();
            toolStripButtonInfo_SMA = new ToolStripButton();
            groupBox1 = new GroupBox();
            textBoxFilter_SMA = new TextBox();
            label1 = new Label();
            dataGridViewData_SMA = new DataGridView();
            groupBox2 = new GroupBox();
            textBoxOutPutResult_SMA = new TextBox();
            groupBox3 = new GroupBox();
            chartData_SMA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            menuStripMain_SMA.SuspendLayout();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData_SMA).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartData_SMA).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain_SMA
            // 
            menuStripMain_SMA.ImageScalingSize = new Size(24, 24);
            menuStripMain_SMA.Items.AddRange(new ToolStripItem[] { ToolStripMenuItemFile_SMA, ToolStripMenuItemData_SMA, ToolStripMenuItemHelp_SMA });
            menuStripMain_SMA.Location = new Point(0, 0);
            menuStripMain_SMA.Name = "menuStripMain_SMA";
            menuStripMain_SMA.Size = new Size(1367, 33);
            menuStripMain_SMA.TabIndex = 0;
            menuStripMain_SMA.Text = "menuStrip1";
            // 
            // ToolStripMenuItemFile_SMA
            // 
            ToolStripMenuItemFile_SMA.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItemOpen_SMA, ToolStripMenuItemSave_SMA, ToolStripMenuItemExit_SMA });
            ToolStripMenuItemFile_SMA.Name = "ToolStripMenuItemFile_SMA";
            ToolStripMenuItemFile_SMA.Size = new Size(69, 29);
            ToolStripMenuItemFile_SMA.Text = "Файл";
            ToolStripMenuItemFile_SMA.ToolTipText = "Работа с файлами";
            // 
            // ToolStripMenuItemOpen_SMA
            // 
            ToolStripMenuItemOpen_SMA.Name = "ToolStripMenuItemOpen_SMA";
            ToolStripMenuItemOpen_SMA.Size = new Size(200, 34);
            ToolStripMenuItemOpen_SMA.Text = "Открыть";
            ToolStripMenuItemOpen_SMA.ToolTipText = "Открыть CSV файл со списком автомобилей";
            // 
            // ToolStripMenuItemSave_SMA
            // 
            ToolStripMenuItemSave_SMA.Name = "ToolStripMenuItemSave_SMA";
            ToolStripMenuItemSave_SMA.Size = new Size(200, 34);
            ToolStripMenuItemSave_SMA.Text = "Сохранить";
            ToolStripMenuItemSave_SMA.ToolTipText = "Сохранить данные в CSV файл";
            // 
            // ToolStripMenuItemExit_SMA
            // 
            ToolStripMenuItemExit_SMA.Name = "ToolStripMenuItemExit_SMA";
            ToolStripMenuItemExit_SMA.Size = new Size(200, 34);
            ToolStripMenuItemExit_SMA.Text = "Выход";
            ToolStripMenuItemExit_SMA.ToolTipText = "Закрыть программу";
            // 
            // ToolStripMenuItemData_SMA
            // 
            ToolStripMenuItemData_SMA.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItemFilter_SMA, ToolStripMenuItemSort_SMA, ToolStripMenuItemStats_SMA });
            ToolStripMenuItemData_SMA.Name = "ToolStripMenuItemData_SMA";
            ToolStripMenuItemData_SMA.Size = new Size(91, 29);
            ToolStripMenuItemData_SMA.Text = "Данные";
            ToolStripMenuItemData_SMA.ToolTipText = "Операции с данными";
            // 
            // ToolStripMenuItemFilter_SMA
            // 
            ToolStripMenuItemFilter_SMA.Name = "ToolStripMenuItemFilter_SMA";
            ToolStripMenuItemFilter_SMA.Size = new Size(214, 34);
            ToolStripMenuItemFilter_SMA.Text = "Фильтр";
            ToolStripMenuItemFilter_SMA.ToolTipText = "Отфильтровать по марке автомобиля";
            // 
            // ToolStripMenuItemSort_SMA
            // 
            ToolStripMenuItemSort_SMA.Name = "ToolStripMenuItemSort_SMA";
            ToolStripMenuItemSort_SMA.Size = new Size(214, 34);
            ToolStripMenuItemSort_SMA.Text = "Сортировка";
            ToolStripMenuItemSort_SMA.ToolTipText = "Сортировать по скорости";
            // 
            // ToolStripMenuItemStats_SMA
            // 
            ToolStripMenuItemStats_SMA.Name = "ToolStripMenuItemStats_SMA";
            ToolStripMenuItemStats_SMA.Size = new Size(214, 34);
            ToolStripMenuItemStats_SMA.Text = "Статистика";
            ToolStripMenuItemStats_SMA.ToolTipText = "Показать статистику и построить диаграмму";
            // 
            // ToolStripMenuItemHelp_SMA
            // 
            ToolStripMenuItemHelp_SMA.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItemAbout_SMA });
            ToolStripMenuItemHelp_SMA.Name = "ToolStripMenuItemHelp_SMA";
            ToolStripMenuItemHelp_SMA.Size = new Size(97, 29);
            ToolStripMenuItemHelp_SMA.Text = "Справка";
            ToolStripMenuItemHelp_SMA.ToolTipText = "Справка о программе";
            // 
            // ToolStripMenuItemAbout_SMA
            // 
            ToolStripMenuItemAbout_SMA.Name = "ToolStripMenuItemAbout_SMA";
            ToolStripMenuItemAbout_SMA.Size = new Size(227, 34);
            ToolStripMenuItemAbout_SMA.Text = "О программе";
            ToolStripMenuItemAbout_SMA.ToolTipText = "Информация о программе и авторе";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButtonOpen_SMA, toolStripButtonSave_SMA, toolStripButtonFilter_SMA, toolStripButtonSort_SMA, toolStripButtonDone_SMA, toolStripButtonInfo_SMA });
            toolStrip1.Location = new Point(0, 33);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1367, 34);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButtonOpen_SMA
            // 
            toolStripButtonOpen_SMA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_SMA.Image = (Image)resources.GetObject("toolStripButtonOpen_SMA.Image");
            toolStripButtonOpen_SMA.ImageTransparentColor = Color.Magenta;
            toolStripButtonOpen_SMA.Name = "toolStripButtonOpen_SMA";
            toolStripButtonOpen_SMA.Size = new Size(86, 29);
            toolStripButtonOpen_SMA.Text = "Открыть";
            toolStripButtonOpen_SMA.ToolTipText = "Открыть CSV файл со списком автомобилей";
            toolStripButtonOpen_SMA.Click += toolStripButtonOpen_SMA_Click;
            // 
            // toolStripButtonSave_SMA
            // 
            toolStripButtonSave_SMA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_SMA.Image = (Image)resources.GetObject("toolStripButtonSave_SMA.Image");
            toolStripButtonSave_SMA.ImageTransparentColor = Color.Magenta;
            toolStripButtonSave_SMA.Name = "toolStripButtonSave_SMA";
            toolStripButtonSave_SMA.Size = new Size(102, 29);
            toolStripButtonSave_SMA.Text = "Сохранить";
            toolStripButtonSave_SMA.ToolTipText = "Сохранить текущие данные в CSV файл ";
            toolStripButtonSave_SMA.Click += toolStripButtonSave_SMA_Click;
            // 
            // toolStripButtonFilter_SMA
            // 
            toolStripButtonFilter_SMA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonFilter_SMA.Image = (Image)resources.GetObject("toolStripButtonFilter_SMA.Image");
            toolStripButtonFilter_SMA.ImageTransparentColor = Color.Magenta;
            toolStripButtonFilter_SMA.Name = "toolStripButtonFilter_SMA";
            toolStripButtonFilter_SMA.Size = new Size(75, 29);
            toolStripButtonFilter_SMA.Text = "Фильтр";
            toolStripButtonFilter_SMA.ToolTipText = "Отфильтровать список по марке автомобиля";
            toolStripButtonFilter_SMA.Click += toolStripButtonFilter_SMA_Click;
            // 
            // toolStripButtonSort_SMA
            // 
            toolStripButtonSort_SMA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSort_SMA.Image = (Image)resources.GetObject("toolStripButtonSort_SMA.Image");
            toolStripButtonSort_SMA.ImageTransparentColor = Color.Magenta;
            toolStripButtonSort_SMA.Name = "toolStripButtonSort_SMA";
            toolStripButtonSort_SMA.Size = new Size(116, 29);
            toolStripButtonSort_SMA.Text = "Сортировка";
            toolStripButtonSort_SMA.ToolTipText = "Отсортировать по скорости";
            toolStripButtonSort_SMA.Click += toolStripButtonSort_SMA_Click;
            // 
            // toolStripButtonDone_SMA
            // 
            toolStripButtonDone_SMA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDone_SMA.Image = (Image)resources.GetObject("toolStripButtonDone_SMA.Image");
            toolStripButtonDone_SMA.ImageTransparentColor = Color.Magenta;
            toolStripButtonDone_SMA.Name = "toolStripButtonDone_SMA";
            toolStripButtonDone_SMA.Size = new Size(103, 29);
            toolStripButtonDone_SMA.Text = "Статистика";
            toolStripButtonDone_SMA.ToolTipText = "Показать статистику и построить гистограмму";
            toolStripButtonDone_SMA.Click += toolStripButtonDone_SMA_Click;
            // 
            // toolStripButtonInfo_SMA
            // 
            toolStripButtonInfo_SMA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonInfo_SMA.Image = (Image)resources.GetObject("toolStripButtonInfo_SMA.Image");
            toolStripButtonInfo_SMA.ImageTransparentColor = Color.Magenta;
            toolStripButtonInfo_SMA.Name = "toolStripButtonInfo_SMA";
            toolStripButtonInfo_SMA.Size = new Size(85, 29);
            toolStripButtonInfo_SMA.Text = "Справка";
            toolStripButtonInfo_SMA.ToolTipText = "Информация о программе и авторе";
            toolStripButtonInfo_SMA.Click += toolStripButtonInfo_SMA_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxFilter_SMA);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dataGridViewData_SMA);
            groupBox1.Location = new Point(12, 70);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(917, 538);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Список автомобилей";
            // 
            // textBoxFilter_SMA
            // 
            textBoxFilter_SMA.Location = new Point(201, 46);
            textBoxFilter_SMA.Name = "textBoxFilter_SMA";
            textBoxFilter_SMA.Size = new Size(221, 31);
            textBoxFilter_SMA.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 46);
            label1.Name = "label1";
            label1.Size = new Size(157, 25);
            label1.TabIndex = 1;
            label1.Text = "Фильтр по марке:";
            // 
            // dataGridViewData_SMA
            // 
            dataGridViewData_SMA.AllowUserToAddRows = false;
            dataGridViewData_SMA.AllowUserToDeleteRows = false;
            dataGridViewData_SMA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewData_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData_SMA.Location = new Point(0, 87);
            dataGridViewData_SMA.Name = "dataGridViewData_SMA";
            dataGridViewData_SMA.ReadOnly = true;
            dataGridViewData_SMA.RowHeadersVisible = false;
            dataGridViewData_SMA.RowHeadersWidth = 62;
            dataGridViewData_SMA.Size = new Size(917, 445);
            dataGridViewData_SMA.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxOutPutResult_SMA);
            groupBox2.Location = new Point(935, 70);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(420, 163);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Статистика";
            // 
            // textBoxOutPutResult_SMA
            // 
            textBoxOutPutResult_SMA.Location = new Point(16, 30);
            textBoxOutPutResult_SMA.Multiline = true;
            textBoxOutPutResult_SMA.Name = "textBoxOutPutResult_SMA";
            textBoxOutPutResult_SMA.ReadOnly = true;
            textBoxOutPutResult_SMA.ScrollBars = ScrollBars.Vertical;
            textBoxOutPutResult_SMA.Size = new Size(404, 117);
            textBoxOutPutResult_SMA.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chartData_SMA);
            groupBox3.Location = new Point(935, 227);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(432, 375);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Гистограмма по маркам";
            // 
            // chartData_SMA
            // 
            chartData_SMA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea2.Name = "ChartArea1";
            chartData_SMA.ChartAreas.Add(chartArea2);
            chartData_SMA.Location = new Point(16, 30);
            chartData_SMA.Name = "chartData_SMA";
            series2.ChartArea = "ChartArea1";
            series2.Name = "Series1";
            chartData_SMA.Series.Add(series2);
            chartData_SMA.Size = new Size(410, 339);
            chartData_SMA.TabIndex = 0;
            chartData_SMA.Text = "chart1";
            title2.Name = "Title1";
            title2.Text = "Количество машин по маркам";
            chartData_SMA.Titles.Add(title2);
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1367, 644);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStripMain_SMA);
            MainMenuStrip = menuStripMain_SMA;
            MinimumSize = new Size(900, 600);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 7 | Вариант 8 | Стрыжак М. А.";
            menuStripMain_SMA.ResumeLayout(false);
            menuStripMain_SMA.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData_SMA).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartData_SMA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain_SMA;
        private ToolStripMenuItem ToolStripMenuItemFile_SMA;
        private ToolStripMenuItem ToolStripMenuItemOpen_SMA;
        private ToolStripMenuItem ToolStripMenuItemSave_SMA;
        private ToolStripMenuItem ToolStripMenuItemExit_SMA;
        private ToolStripMenuItem ToolStripMenuItemData_SMA;
        private ToolStripMenuItem ToolStripMenuItemFilter_SMA;
        private ToolStripMenuItem ToolStripMenuItemSort_SMA;
        private ToolStripMenuItem ToolStripMenuItemStats_SMA;
        private ToolStripMenuItem ToolStripMenuItemHelp_SMA;
        private ToolStripMenuItem ToolStripMenuItemAbout_SMA;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButtonOpen_SMA;
        private ToolStripButton toolStripButtonSave_SMA;
        private ToolStripButton toolStripButtonFilter_SMA;
        private ToolStripButton toolStripButtonSort_SMA;
        private ToolStripButton toolStripButtonDone_SMA;
        private ToolStripButton toolStripButtonInfo_SMA;
        private GroupBox groupBox1;
        private DataGridView dataGridViewData_SMA;
        private GroupBox groupBox2;
        private TextBox textBoxOutPutResult_SMA;
        private GroupBox groupBox3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartData_SMA;
        private TextBox textBoxFilter_SMA;
        private Label label1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
