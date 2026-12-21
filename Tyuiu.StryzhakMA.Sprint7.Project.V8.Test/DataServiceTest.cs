using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;
using System.IO;
using System.Text;
using Tyuiu.StryzhakMA.Sprint7.Project.V8.Lib;

namespace Tyuiu.StryzhakMA.Sprint7.Project.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private DataService ds = new DataService();

        [TestMethod]
        public void ValidLoadAndStatistics()
        {
            string tempPath = Path.GetTempFileName();
            string content = "НомернойЗнак;Марка;Состояние;Местонахождение;Скорость;Грузоподъемность;РасходТоплива;Водитель;Стаж;Оклад;Расстояние;МассаГруза\n" +
                             "А123ВС;Volvo;Исправен;Москва;65;20;30;Иванов И.И.;10;80000;500;15\n" +
                             "В456ЕК;MAN;В ремонте;Тверь;50;18;28;Петров П.П.;5;60000;300;12";
            File.WriteAllText(tempPath, content, Encoding.UTF8);

            DataTable dt = ds.LoadData(tempPath);

            Assert.HasCount(2, dt.Rows);
            Assert.HasCount(12, dt.Columns);

            Assert.AreEqual(115, ds.GetSum(dt, "Скорость"));
            Assert.AreEqual(57.5, ds.GetAverage(dt, "Скорость"));
            Assert.AreEqual(50, ds.GetMin(dt, "Скорость"));
            Assert.AreEqual(65, ds.GetMax(dt, "Скорость"));
            Assert.AreEqual(2, ds.GetCount(dt));

            File.Delete(tempPath);
        }

        [TestMethod]
        public void ValidFilterAndSort()
        {
            string tempPath = Path.GetTempFileName();
            string content = "НомернойЗнак;Марка;Состояние;Местонахождение;Скорость;Грузоподъемность;РасходТоплива;Водитель;Стаж;Оклад;Расстояние;МассаГруза\n" +
                             "А123ВС;Volvo;Исправен;Москва;65;20;30;Иванов И.И.;10;80000;500;15\n" +
                             "В456ЕК;MAN;В ремонте;Тверь;50;18;28;Петров П.П.;5;60000;300;12";
            File.WriteAllText(tempPath, content, Encoding.UTF8);

            DataTable dt = ds.LoadData(tempPath);

            DataTable filtered = ds.FilterData(dt, "Марка", "Volvo");
            Assert.HasCount(1, filtered.Rows);

            DataTable sorted = ds.SortData(dt, "Скорость", false);
            Assert.AreEqual("65", sorted.Rows[0]["Скорость"].ToString());

            File.Delete(tempPath);
        }
    }
}