using System.Collections.Generic;

namespace Logic
{
    public class Module : EducationalElement
    {
        public override string ToString()
        {
            return Name;
        }
        public AvgScore ComputeAverage(IEnumerable<Exam> exams)
        {
            var moduleExams = new List<Exam>();
            foreach (var e in exams)
            {
                if (e.Module.Equals(this) && !e.IsAbsent)
                    moduleExams.Add(e);
            }

            if (moduleExams.Count == 0)
                return null; 

            float total = 0;
            float totalCoef = 0;

            foreach (var exam in moduleExams)
            {
                total += exam.Score * exam.Coef;
                totalCoef += exam.Coef;
            }

            float avg = total / totalCoef;

            return new AvgScore(avg, this);
        }

    }
}