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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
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
            groupBox4 = new GroupBox();
            textBoxCapacity_SMA = new TextBox();
            textBoxLocation_SMA = new TextBox();
            textBoxFuel_SMA = new TextBox();
            textBoxCargo_SMA = new TextBox();
            textBoxDistance_SMA = new TextBox();
            textBoxExperience_SMA = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            buttonAdd_SMA = new Button();
            buttonUpdate_SMA = new Button();
            buttonDelete_SMA = new Button();
            textBoxDriver_SMA = new TextBox();
            textBoxSalary_SMA = new TextBox();
            textBoxSpeed_SMA = new TextBox();
            textBoxState_SMA = new TextBox();
            textBoxBrand_SMA = new TextBox();
            textBoxNum_SMA = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            toolTip1 = new ToolTip(components);
            menuStripMain_SMA.SuspendLayout();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData_SMA).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartData_SMA).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain_SMA
            // 
            menuStripMain_SMA.ImageScalingSize = new Size(24, 24);
            menuStripMain_SMA.Items.AddRange(new ToolStripItem[] { ToolStripMenuItemFile_SMA, ToolStripMenuItemData_SMA, ToolStripMenuItemHelp_SMA });
            menuStripMain_SMA.Location = new Point(0, 0);
            menuStripMain_SMA.Name = "menuStripMain_SMA";
            menuStripMain_SMA.Size = new Size(1378, 33);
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
            toolStrip1.Size = new Size(1378, 34);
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
            groupBox1.Size = new Size(917, 327);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Список автомобилей";
            // 
            // textBoxFilter_SMA
            // 
            textBoxFilter_SMA.Location = new Point(200, 30);
            textBoxFilter_SMA.Name = "textBoxFilter_SMA";
            textBoxFilter_SMA.Size = new Size(221, 31);
            textBoxFilter_SMA.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 33);
            label1.Name = "label1";
            label1.Size = new Size(157, 25);
            label1.TabIndex = 1;
            label1.Text = "Фильтр по марке:";
            // 
            // dataGridViewData_SMA
            // 
            dataGridViewData_SMA.AllowUserToAddRows = false;
            dataGridViewData_SMA.AllowUserToDeleteRows = false;
            dataGridViewData_SMA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewData_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData_SMA.Location = new Point(0, 67);
            dataGridViewData_SMA.Name = "dataGridViewData_SMA";
            dataGridViewData_SMA.ReadOnly = true;
            dataGridViewData_SMA.RowHeadersVisible = false;
            dataGridViewData_SMA.RowHeadersWidth = 62;
            dataGridViewData_SMA.Size = new Size(917, 253);
            dataGridViewData_SMA.TabIndex = 0;
            dataGridViewData_SMA.SelectionChanged += dataGridViewData_SMA_SelectionChanged;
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
            groupBox3.Size = new Size(432, 381);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Гистограмма по маркам";
            // 
            // chartData_SMA
            // 
            chartData_SMA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartData_SMA.ChartAreas.Add(chartArea1);
            chartData_SMA.Location = new Point(16, 30);
            chartData_SMA.Name = "chartData_SMA";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            chartData_SMA.Series.Add(series1);
            chartData_SMA.Size = new Size(410, 345);
            chartData_SMA.TabIndex = 0;
            chartData_SMA.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "Количество машин по маркам";
            chartData_SMA.Titles.Add(title1);
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(textBoxCapacity_SMA);
            groupBox4.Controls.Add(textBoxLocation_SMA);
            groupBox4.Controls.Add(textBoxFuel_SMA);
            groupBox4.Controls.Add(textBoxCargo_SMA);
            groupBox4.Controls.Add(textBoxDistance_SMA);
            groupBox4.Controls.Add(textBoxExperience_SMA);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(buttonAdd_SMA);
            groupBox4.Controls.Add(buttonUpdate_SMA);
            groupBox4.Controls.Add(buttonDelete_SMA);
            groupBox4.Controls.Add(textBoxDriver_SMA);
            groupBox4.Controls.Add(textBoxSalary_SMA);
            groupBox4.Controls.Add(textBoxSpeed_SMA);
            groupBox4.Controls.Add(textBoxState_SMA);
            groupBox4.Controls.Add(textBoxBrand_SMA);
            groupBox4.Controls.Add(textBoxNum_SMA);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label5);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(label2);
            groupBox4.Location = new Point(12, 396);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(917, 206);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Редактирование";
            // 
            // textBoxCapacity_SMA
            // 
            textBoxCapacity_SMA.Location = new Point(692, 178);
            textBoxCapacity_SMA.Name = "textBoxCapacity_SMA";
            textBoxCapacity_SMA.Size = new Size(150, 31);
            textBoxCapacity_SMA.TabIndex = 20;
            // 
            // textBoxLocation_SMA
            // 
            textBoxLocation_SMA.Location = new Point(692, 131);
            textBoxLocation_SMA.Name = "textBoxLocation_SMA";
            textBoxLocation_SMA.Size = new Size(150, 31);
            textBoxLocation_SMA.TabIndex = 19;
            // 
            // textBoxFuel_SMA
            // 
            textBoxFuel_SMA.Location = new Point(410, 178);
            textBoxFuel_SMA.Name = "textBoxFuel_SMA";
            textBoxFuel_SMA.Size = new Size(93, 31);
            textBoxFuel_SMA.TabIndex = 18;
            // 
            // textBoxCargo_SMA
            // 
            textBoxCargo_SMA.Location = new Point(375, 132);
            textBoxCargo_SMA.Name = "textBoxCargo_SMA";
            textBoxCargo_SMA.Size = new Size(137, 31);
            textBoxCargo_SMA.TabIndex = 17;
            // 
            // textBoxDistance_SMA
            // 
            textBoxDistance_SMA.Location = new Point(121, 178);
            textBoxDistance_SMA.Name = "textBoxDistance_SMA";
            textBoxDistance_SMA.Size = new Size(131, 31);
            textBoxDistance_SMA.TabIndex = 16;
            // 
            // textBoxExperience_SMA
            // 
            textBoxExperience_SMA.Location = new Point(102, 132);
            textBoxExperience_SMA.Name = "textBoxExperience_SMA";
            textBoxExperience_SMA.Size = new Size(150, 31);
            textBoxExperience_SMA.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 132);
            label9.Name = "label9";
            label9.Size = new Size(52, 25);
            label9.TabIndex = 7;
            label9.Text = "Стаж";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 181);
            label10.Name = "label10";
            label10.Size = new Size(103, 25);
            label10.TabIndex = 8;
            label10.Text = "Расстояние";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(267, 132);
            label11.Name = "label11";
            label11.Size = new Size(111, 25);
            label11.TabIndex = 9;
            label11.Text = "Масса груза";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(267, 181);
            label12.Name = "label12";
            label12.Size = new Size(139, 25);
            label12.TabIndex = 10;
            label12.Text = "Расход топлива";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(518, 132);
            label13.Name = "label13";
            label13.Size = new Size(162, 25);
            label13.TabIndex = 11;
            label13.Text = "Местонахождение";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(518, 181);
            label14.Name = "label14";
            label14.Size = new Size(168, 25);
            label14.TabIndex = 12;
            label14.Text = "Грузоподъемность";
            // 
            // buttonAdd_SMA
            // 
            buttonAdd_SMA.Location = new Point(788, 18);
            buttonAdd_SMA.Name = "buttonAdd_SMA";
            buttonAdd_SMA.Size = new Size(112, 34);
            buttonAdd_SMA.TabIndex = 14;
            buttonAdd_SMA.Text = "Добавить";
            toolTip1.SetToolTip(buttonAdd_SMA, "Добавить новую запись в таблицу");
            buttonAdd_SMA.UseVisualStyleBackColor = true;
            buttonAdd_SMA.Click += buttonAdd_SMA_Click;
            // 
            // buttonUpdate_SMA
            // 
            buttonUpdate_SMA.Location = new Point(788, 58);
            buttonUpdate_SMA.Name = "buttonUpdate_SMA";
            buttonUpdate_SMA.Size = new Size(112, 34);
            buttonUpdate_SMA.TabIndex = 13;
            buttonUpdate_SMA.Text = "Изменить";
            toolTip1.SetToolTip(buttonUpdate_SMA, "Изменить данные в выбранной строке");
            buttonUpdate_SMA.UseVisualStyleBackColor = true;
            buttonUpdate_SMA.Click += buttonUpdate_SMA_Click;
            // 
            // buttonDelete_SMA
            // 
            buttonDelete_SMA.Location = new Point(788, 98);
            buttonDelete_SMA.Name = "buttonDelete_SMA";
            buttonDelete_SMA.Size = new Size(112, 34);
            buttonDelete_SMA.TabIndex = 12;
            buttonDelete_SMA.Text = "Удалить";
            toolTip1.SetToolTip(buttonDelete_SMA, "Удалить выбранную строку из таблицы");
            buttonDelete_SMA.UseVisualStyleBackColor = true;
            buttonDelete_SMA.Click += buttonDelete_SMA_Click;
            // 
            // textBoxDriver_SMA
            // 
            textBoxDriver_SMA.Location = new Point(611, 27);
            textBoxDriver_SMA.Name = "textBoxDriver_SMA";
            textBoxDriver_SMA.Size = new Size(150, 31);
            textBoxDriver_SMA.TabIndex = 11;
            // 
            // textBoxSalary_SMA
            // 
            textBoxSalary_SMA.Location = new Point(611, 77);
            textBoxSalary_SMA.Name = "textBoxSalary_SMA";
            textBoxSalary_SMA.Size = new Size(150, 31);
            textBoxSalary_SMA.TabIndex = 10;
            // 
            // textBoxSpeed_SMA
            // 
            textBoxSpeed_SMA.Location = new Point(371, 77);
            textBoxSpeed_SMA.Name = "textBoxSpeed_SMA";
            textBoxSpeed_SMA.Size = new Size(132, 31);
            textBoxSpeed_SMA.TabIndex = 9;
            // 
            // textBoxState_SMA
            // 
            textBoxState_SMA.Location = new Point(371, 27);
            textBoxState_SMA.Name = "textBoxState_SMA";
            textBoxState_SMA.Size = new Size(132, 31);
            textBoxState_SMA.TabIndex = 8;
            // 
            // textBoxBrand_SMA
            // 
            textBoxBrand_SMA.Location = new Point(121, 77);
            textBoxBrand_SMA.Name = "textBoxBrand_SMA";
            textBoxBrand_SMA.Size = new Size(131, 31);
            textBoxBrand_SMA.TabIndex = 7;
            // 
            // textBoxNum_SMA
            // 
            textBoxNum_SMA.Location = new Point(153, 27);
            textBoxNum_SMA.Name = "textBoxNum_SMA";
            textBoxNum_SMA.Size = new Size(99, 31);
            textBoxNum_SMA.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(518, 80);
            label7.Name = "label7";
            label7.Size = new Size(63, 25);
            label7.TabIndex = 5;
            label7.Text = "Оклад";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(518, 27);
            label6.Name = "label6";
            label6.Size = new Size(87, 25);
            label6.TabIndex = 4;
            label6.Text = "Водитель";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(267, 80);
            label5.Name = "label5";
            label5.Size = new Size(89, 25);
            label5.TabIndex = 3;
            label5.Text = "Скорость";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(267, 30);
            label4.Name = "label4";
            label4.Size = new Size(98, 25);
            label4.TabIndex = 2;
            label4.Text = "Состояние";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 80);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 1;
            label3.Text = "Марка";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 30);
            label2.Name = "label2";
            label2.Size = new Size(141, 25);
            label2.TabIndex = 0;
            label2.Text = "Номерной знак";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1378, 644);
            Controls.Add(groupBox4);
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
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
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
        private GroupBox groupBox4;
        private TextBox textBoxBrand_SMA;
        private TextBox textBoxNum_SMA;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBoxDriver_SMA;
        private TextBox textBoxSalary_SMA;
        private TextBox textBoxSpeed_SMA;
        private TextBox textBoxState_SMA;
        private Button buttonAdd_SMA;
        private Button buttonUpdate_SMA;
        private Button buttonDelete_SMA;
        private ToolTip toolTip1;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox textBoxCapacity_SMA;
        private TextBox textBoxLocation_SMA;
        private TextBox textBoxFuel_SMA;
        private TextBox textBoxCargo_SMA;
        private TextBox textBoxDistance_SMA;
        private TextBox textBoxExperience_SMA;
    }
}
