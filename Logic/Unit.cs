using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Unit : EducationalElement
    {
        [DataMember] private List<ModUnit> modUnits = new List<ModUnit>();
        public ModUnit[] ListModUnits()
        {
            return modUnits.ToArray();
        }
        public void AddModUnit(ModUnit r)
        {
            modUnits.Add(r);
        }
        public void RemoveModUnit(ModUnit r)
        {
            modUnits.Remove(r);
        }
        public AvgScore[] ComputeAverages(IEnumerable<Exam> exams)
        {
            List<AvgScore> avgScores = new List<AvgScore>();

            foreach (var mu in modUnits)
            {
                AvgScore score = mu.Module.ComputeAverage(exams);

                if (score != null)
                {
                    float weightedAvg = score.Average;
                    float coef = mu.Coef;

                    AvgScore avg = new AvgScore(weightedAvg, mu.Module);
                    mu.Module.Coef = coef; 

                    avgScores.Add(avg);
                }
            }

            return avgScores.ToArray();
        }

    }
}
