using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.BatchFormula
{
    public class OptimizationResult
    {
        public List<double> Combination { get; }
        public double BestValue { get; }
        public double TargetValue { get; }
        public long CombinationIndex { get; } // 使用long支持大索引
        public long TotalCombinations { get; }
        public List<int> VariableIndices { get; }
        public List<string> VariableNames { get; }
        public double AbsoluteError => Math.Abs(BestValue - TargetValue);
        public double RelativeError => Math.Abs(TargetValue) > double.Epsilon
            ? AbsoluteError / Math.Abs(TargetValue)
            : double.NaN;

        public OptimizationResult(
            List<double> combination,
            double bestValue,
            double targetValue,
            long combinationIndex,
            long totalCombinations,
            List<int> variableIndices,
            List<string> variableNames)
        {
            Combination = combination;
            BestValue = bestValue;
            TargetValue = targetValue;
            CombinationIndex = combinationIndex;
            TotalCombinations = totalCombinations;
            VariableIndices = variableIndices;
            VariableNames = variableNames;
        }
    }
}
