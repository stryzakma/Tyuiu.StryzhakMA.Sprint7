using System.Data;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.StryzhakMA.Sprint7.Project.V8.Lib;

namespace Tyuiu.StryzhakMA.Sprint7.Project.V8
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();
        private DataTable? currentTable = null;
        private DataTable? filteredTable = null;
        private string currentPath = "data.csv";
        public FormMain()
        {
            InitializeComponent();
        }

        private void toolStripButtonOpen_SMA_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentPath = openFileDialog1.FileName;
                try
                {
                    currentTable = ds.LoadData(currentPath);
                    filteredTable = null;
                    dataGridViewData_SMA.DataSource = currentTable;
                    dataGridViewData_SMA.ClearSelection();
                    dataGridViewData_SMA.CurrentCell = null;
                    textBoxNum_SMA.Text = "";
                    textBoxBrand_SMA.Text = "";
                    textBoxState_SMA.Text = "";
                    textBoxSpeed_SMA.Text = "";
                    textBoxDriver_SMA.Text = "";
                    textBoxSalary_SMA.Text = "";
                    textBoxFilter_SMA.Text = "";
                    textBoxLocation_SMA.Text = "";
                    textBoxCapacity_SMA.Text = "";
                    textBoxFuel_SMA.Text = "";
                    textBoxExperience_SMA.Text = "";
                    textBoxDistance_SMA.Text = "";
                    textBoxCargo_SMA.Text = "";
                    textBoxOutPutResult_SMA.Text = "";
                    chartData_SMA.Series[0].Points.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка");
                }
            }
        }

        private void toolStripButtonSave_SMA_Click(object sender, EventArgs e)
        {
            if (currentTable == null)
            {
                MessageBox.Show("Нет данных для сохранения!");
                return;
            }
            saveFileDialog1.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog1.FileName = "OutPutFileTask7.csv";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ds.SaveData(currentTable, saveFileDialog1.FileName);
                MessageBox.Show("Файл сохранен!", "Успех");
            }
        }

        private void toolStripButtonFilter_SMA_Click(object sender, EventArgs e)
        {
            if (currentTable == null) return;
            string filter = textBoxFilter_SMA.Text.Trim();
            if (string.IsNullOrEmpty(filter))
            {
                filteredTable = null;
                dataGridViewData_SMA.DataSource = currentTable;
                return;
            }
            filteredTable = ds.FilterData(currentTable, "Марка", filter);
            dataGridViewData_SMA.DataSource = filteredTable;
        }

        private void toolStripButtonSort_SMA_Click(object sender, EventArgs e)
        {
            if (currentTable == null) return;
            DataTable source = filteredTable ?? currentTable;
            DataTable sorted = ds.SortData(source, "Скорость", false);
            dataGridViewData_SMA.DataSource = sorted;
        }

        private void toolStripButtonDone_SMA_Click(object sender, EventArgs e)
        {
            if (currentTable == null) return;

            DataTable source = filteredTable ?? currentTable;

            int count = ds.GetCount(source);
            double sum = ds.GetSum(source, "Скорость");
            double avg = ds.GetAverage(source, "Скорость");
            double min = ds.GetMin(source, "Скорость");
            double max = ds.GetMax(source, "Скорость");

            textBoxOutPutResult_SMA.Text =
                "Количество записей: " + count + Environment.NewLine +
                "Сумма скорости: " + sum + Environment.NewLine +
                "Средняя скорость: " + avg + Environment.NewLine +
                "Минимальная скорость: " + min + Environment.NewLine +
                "Максимальная скорость: " + max;

            DataTable stats = ds.GetBrandDone(source);

            chartData_SMA.Series.Clear();
            chartData_SMA.Legends.Clear();

            var area = chartData_SMA.ChartAreas[0];
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Interval = 1;
            area.AxisX.Minimum = double.NaN;
            area.AxisX.Maximum = double.NaN;

            var series = new Series("Количество");
            series.ChartType = SeriesChartType.Column;
            series.ChartArea = area.Name;
            series.IsXValueIndexed = true;

            foreach (DataRow row in stats.Rows)
            {
                string brand = row["Марка"].ToString();
                int qty = Convert.ToInt32(row["Количество"]);
                series.Points.AddXY(brand, qty);
            }

            chartData_SMA.Series.Add(series);
        }

        private void toolStripButtonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 7 | Вариант 8 | Автотранспортное предприятие\n" +
                           "Загрузка данных из CSV, фильтр по марке, сортировка по скорости, " +
                           "статистика и гистограмма по маркам.\nВыполнила: Стрыжак М.А.",
                           "О программе");
        }

        private void dataGridViewData_SMA_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewData_SMA.CurrentRow == null) return;
            DataGridViewRow row = dataGridViewData_SMA.CurrentRow;

            textBoxNum_SMA.Text = row.Cells["НомернойЗнак"]?.Value?.ToString() ?? "";
            textBoxBrand_SMA.Text = row.Cells["Марка"]?.Value?.ToString() ?? "";
            textBoxState_SMA.Text = row.Cells["Состояние"]?.Value?.ToString() ?? "";
            textBoxLocation_SMA.Text = row.Cells["Местонахождение"]?.Value?.ToString() ?? "";
            textBoxSpeed_SMA.Text = row.Cells["Скорость"]?.Value?.ToString() ?? "";
            textBoxCapacity_SMA.Text = row.Cells["Грузоподъемность"]?.Value?.ToString() ?? "";
            textBoxFuel_SMA.Text = row.Cells["РасходТоплива"]?.Value?.ToString() ?? "";
            textBoxDriver_SMA.Text = row.Cells["Водитель"]?.Value?.ToString() ?? "";
            textBoxExperience_SMA.Text = row.Cells["Стаж"]?.Value?.ToString() ?? "";
            textBoxSalary_SMA.Text = row.Cells["Оклад"]?.Value?.ToString() ?? "";
            textBoxDistance_SMA.Text = row.Cells["Расстояние"]?.Value?.ToString() ?? "";
            textBoxCargo_SMA.Text = row.Cells["МассаГруза"]?.Value?.ToString() ?? "";
        }

        private void buttonAdd_SMA_Click(object sender, EventArgs e)
        {
            if (currentTable == null) return;

            DataRow newRow = currentTable.NewRow();
            newRow["НомернойЗнак"] = textBoxNum_SMA.Text;
            newRow["Марка"] = textBoxBrand_SMA.Text;
            newRow["Состояние"] = textBoxState_SMA.Text;
            newRow["Местонахождение"] = textBoxLocation_SMA.Text;
            newRow["Скорость"] = textBoxSpeed_SMA.Text;
            newRow["Грузоподъемность"] = textBoxCapacity_SMA.Text;
            newRow["РасходТоплива"] = textBoxFuel_SMA.Text;
            newRow["Водитель"] = textBoxDriver_SMA.Text;
            newRow["Стаж"] = textBoxExperience_SMA.Text;
            newRow["Оклад"] = textBoxSalary_SMA.Text;
            newRow["Расстояние"] = textBoxDistance_SMA.Text;
            newRow["МассаГруза"] = textBoxCargo_SMA.Text;

            currentTable.Rows.Add(newRow);
            dataGridViewData_SMA.DataSource = currentTable;
            dataGridViewData_SMA.ClearSelection();
            dataGridViewData_SMA.CurrentCell = null;
        }

        private void buttonUpdate_SMA_Click(object sender, EventArgs e)
        {
            if (dataGridViewData_SMA.CurrentRow == null || currentTable == null) return;
            int index = dataGridViewData_SMA.CurrentRow.Index;

            currentTable.Rows[index]["НомернойЗнак"] = textBoxNum_SMA.Text;
            currentTable.Rows[index]["Марка"] = textBoxBrand_SMA.Text;
            currentTable.Rows[index]["Состояние"] = textBoxState_SMA.Text;
            currentTable.Rows[index]["Местонахождение"] = textBoxLocation_SMA.Text;
            currentTable.Rows[index]["Скорость"] = textBoxSpeed_SMA.Text;
            currentTable.Rows[index]["Грузоподъемность"] = textBoxCapacity_SMA.Text;
            currentTable.Rows[index]["РасходТоплива"] = textBoxFuel_SMA.Text;
            currentTable.Rows[index]["Водитель"] = textBoxDriver_SMA.Text;
            currentTable.Rows[index]["Стаж"] = textBoxExperience_SMA.Text;
            currentTable.Rows[index]["Оклад"] = textBoxSalary_SMA.Text;
            currentTable.Rows[index]["Расстояние"] = textBoxDistance_SMA.Text;
            currentTable.Rows[index]["МассаГруза"] = textBoxCargo_SMA.Text;

            dataGridViewData_SMA.DataSource = currentTable;
        }

        private void buttonDelete_SMA_Click(object sender, EventArgs e)
        {
            if (dataGridViewData_SMA.CurrentRow == null || currentTable == null) return;
            int index = dataGridViewData_SMA.CurrentRow.Index;
            currentTable.Rows.RemoveAt(index);
            dataGridViewData_SMA.DataSource = currentTable;
        }
    }
}
