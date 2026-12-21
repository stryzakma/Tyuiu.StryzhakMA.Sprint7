using System.Data;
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
                    textBoxFilter_SMA.Text = "";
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

            chartData_SMA.Series[0].Points.Clear();
            DataTable stats = ds.GetBrandStats(source);
            foreach (DataRow row in stats.Rows)
            {
                chartData_SMA.Series[0].Points.AddXY(row["Марка"].ToString(), Convert.ToInt32(row["Количество"]));
            }
        }

        private void toolStripButtonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт 7 | Вариант 8 | Автотранспортное предприятие\n" +
                           "Загрузка данных из CSV, фильтр по марке, сортировка по скорости, " +
                           "статистика и гистограмма по маркам.\nВыполнила: Стрыжак М.А.",
                           "О программе");
        }
    }
}
