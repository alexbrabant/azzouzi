using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestAvgScore
    {
        [Fact]
        public void TestName()
        {
            Module m = new Module() { Name = "Test", Coef = 2 };
            AvgScore avg = new AvgScore(10, m);
            Assert.Equal("Test", avg.Element.Name);
            Assert.Equal(10, (double)avg.Average, 3);
        }
        [Fact]
        public void TestComputeUnit()
        {
            Module m1 = new Module() { Name = "Maths" };
            Module m2 = new Module() { Name = "Physique" };

            Unit u = new Unit() { Name = "Scientifique", Coef = 2 };

            ModUnit mu1 = new ModUnit() { Module = m1, Unit = u, Coef = 2 };
            ModUnit mu2 = new ModUnit() { Module = m2, Unit = u, Coef = 1 };
            u.AddModUnit(mu1);
            u.AddModUnit(mu2);

            List<Exam> exams = new List<Exam>()
        {
            new Exam() { Module = m1, Score = 10, Coef = 1, IsAbsent = false },
            new Exam() { Module = m1, Score = 14, Coef = 2, IsAbsent = false },
            new Exam() { Module = m2, Score = 15, Coef = 1, IsAbsent = false }
        };

            var result = u.ComputeAverages(exams);

            var avgM1 = result.First(a => a.Element == m1).Average;
            Assert.Equal(12.666f, avgM1, 0.01f);

            var avgM2 = result.First(a => a.Element == m2).Average;
            Assert.Equal(15f, avgM2, 0.01f);
        }
    }
}
