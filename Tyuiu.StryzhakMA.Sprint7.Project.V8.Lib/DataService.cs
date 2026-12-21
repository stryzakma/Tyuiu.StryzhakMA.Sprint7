using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace Tyuiu.StryzhakMA.Sprint7.Project.V8.Lib
{
    public class DataService
    {
        public DataTable LoadData(string path)
        {
            DataTable dt = new DataTable();
            if (!File.Exists(path)) return dt;

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0) return dt;

            char sep = lines[0].Contains(";") ? ';' : ',';
            string[] headers = lines[0].Split(sep);
            foreach (string h in headers) dt.Columns.Add(h.Trim());

            for (int i = 1; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    string[] vals = lines[i].Split(sep);
                    dt.Rows.Add(vals);
                }
            }
            return dt;
        }

        public void SaveData(DataTable dt, string path)
        {
            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sw.Write(dt.Columns[i].ColumnName);
                    if (i < dt.Columns.Count - 1) sw.Write(";");
                }
                sw.WriteLine();

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sw.Write(row[i]?.ToString() ?? "");
                        if (i < dt.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();
                }
            }
        }

        
        public int GetCount(DataTable dt) => dt.Rows.Count;

        public double GetSum(DataTable dt, string colName)
        {
            double sum = 0;
            foreach (DataRow row in dt.Rows)
            {
                string valStr = row[colName]?.ToString()?.Replace(',', '.') ?? "0";
                if (double.TryParse(valStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double val))
                {
                    sum += val;
                }
            }
            return Math.Round(sum, 2);
        }

        public double GetAverage(DataTable dt, string colName)
        {
            if (dt.Rows.Count == 0) return 0;
            return Math.Round(GetSum(dt, colName) / dt.Rows.Count, 2);
        }

        public double GetMin(DataTable dt, string colName)
        {
            double min = double.MaxValue;
            foreach (DataRow row in dt.Rows)
            {
                string valStr = row[colName]?.ToString()?.Replace(',', '.') ?? "0";
                if (double.TryParse(valStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double val))
                {
                    if (val < min) min = val;
                }
            }
            return min == double.MaxValue ? 0 : min;
        }

        public double GetMax(DataTable dt, string colName)
        {
            double max = double.MinValue;
            foreach (DataRow row in dt.Rows)
            {
                string valStr = row[colName]?.ToString()?.Replace(',', '.') ?? "0";
                if (double.TryParse(valStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double val))
                {
                    if (val > max) max = val;
                }
            }
            return max == double.MinValue ? 0 : max;
        }
        public DataTable FilterData(DataTable dt, string colName, string value)
        {
            DataTable res = dt.Clone();
            foreach (DataRow row in dt.Rows)
            {
                string cell = row[colName]?.ToString() ?? "";
                if (cell.ToLower().Contains(value.ToLower()))
                    res.Rows.Add(row.ItemArray);
            }
            return res;
        }

        public DataTable SortData(DataTable dt, string colName, bool ascending = true)
        {
            DataTable res = dt.Clone();

            IEnumerable<DataRow> rows = dt.AsEnumerable()
                .OrderBy(r =>
                {
                    string valStr = r[colName]?.ToString()?.Replace(',', '.') ?? "0";
                    return double.TryParse(valStr, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : 0;
                });

            if (!ascending)
                rows = rows.Reverse();

            foreach (var r in rows)
                res.Rows.Add(r.ItemArray);

            return res;
        }

        public DataTable GetBrandStats(DataTable dt)
        {
            DataTable stats = new DataTable();
            stats.Columns.Add("Марка");
            stats.Columns.Add("Количество");

            var groups = dt.AsEnumerable().GroupBy(r => r["Марка"]?.ToString() ?? "Неизвестно");
            foreach (var g in groups)
            {
                stats.Rows.Add(g.Key, g.Count());
            }
            return stats;
        }
    }
}