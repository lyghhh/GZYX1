using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.BatchFormula
{
    public class HighVolumeParameterOptimizer
    {
        private readonly List<string> _variableNames = new List<string>();
        private readonly List<double[]> _variableOptions = new List<double[]>();
        private readonly int[] _optionCounts;
        private readonly int _totalVariables;
        private readonly long _totalCombinations;
        private readonly int _batchSize = 100000; // 每批处理组合数

     

        public HighVolumeParameterOptimizer(List<KeyValuePair<string, double[]>> parameterOptions)
        {
            if (parameterOptions == null || parameterOptions.Count == 0)
                throw new ArgumentException("参数选项不能为空");

            foreach (var kvp in parameterOptions)
            {
               

                _variableNames.Add(kvp.Key);
                _variableOptions.Add(kvp.Value);
            }

            _totalVariables = _variableNames.Count;
            _optionCounts = _variableOptions.Select(opt => opt.Length).ToArray();

            // 计算总组合数（使用long防止溢出）
            _totalCombinations = _optionCounts.Aggregate(1L, (acc, count) => acc * count);
        }

        public OptimizationResult FindClosestCombination(string formula, double targetValue)
        {
            if (_totalCombinations > 100_000_000)
                Console.WriteLine($"警告: 正在处理 {_totalCombinations:N0} 种组合，这可能需要较长时间...");

            // 创建线程安全的存储
            var bestResult = new ConcurrentBestResult(targetValue);

            // 分区处理所有组合
            var partitioner = Partitioner.Create(0L, _totalCombinations);

            Parallel.ForEach(partitioner, (range, state) =>
            {
                var localCalculator = new BatchFormulaCalculator();
                localCalculator.SetFormula(formula, _variableNames);

                // 为当前分区创建变量存储
                var variableArrays = new IList<double>[_totalVariables];
                for (int i = 0; i < _totalVariables; i++)
                {
                    variableArrays[i] = new double[_batchSize];
                }

                // 处理当前分区的组合
                for (long comboIndex = range.Item1; comboIndex < range.Item2; comboIndex += _batchSize)
                {
                    int currentBatchSize = (int)Math.Min(_batchSize, range.Item2 - comboIndex);

                    // 填充当前批次数据
                    for (int batchPos = 0; batchPos < currentBatchSize; batchPos++)
                    {
                        long currentIndex = comboIndex + batchPos;
                        var indices = GetIndicesFromGlobalIndex(currentIndex);

                        for (int varIdx = 0; varIdx < _totalVariables; varIdx++)
                        {
                            variableArrays[varIdx][batchPos] =
                                _variableOptions[varIdx][indices[varIdx]];
                        }
                    }

                    // 批量计算当前批次
                    var results = localCalculator.CalculateBatch(variableArrays, currentBatchSize);

                    // 查找当前批次最佳
                    for (int i = 0; i < currentBatchSize; i++)
                    {
                        double value = results[i];
                        double error = Math.Abs(value - targetValue);

                        long globalIndex = comboIndex + i;
                        var indices = GetIndicesFromGlobalIndex(globalIndex);

                        bestResult.UpdateIfBetter(value, error, globalIndex, indices);
                    }
                }
            });

            var (bestValue, bestIndex, bestIndices) = bestResult.GetBestResult();

            // 创建实际值组合
            var bestCombo = new double[_totalVariables];
            for (int i = 0; i < _totalVariables; i++)
            {
                bestCombo[i] = _variableOptions[i][bestIndices[i]];
            }

            return new OptimizationResult(
                combination: bestCombo.ToList(),
                bestValue: bestValue,
                targetValue: targetValue,
                combinationIndex: bestIndex,
                totalCombinations: _totalCombinations,
                variableIndices: bestIndices.ToList(),
                variableNames: _variableNames
            );
        }

        // 从全局索引计算每个变量的索引
        private int[] GetIndicesFromGlobalIndex(long globalIndex)
        {
            int[] indices = new int[_totalVariables];
            long remainder = globalIndex;

            for (int i = _totalVariables - 1; i >= 0; i--)
            {
                indices[i] = (int)(remainder % _optionCounts[i]);
                remainder /= _optionCounts[i];
            }

            return indices;
        }

        // 线程安全的最佳结果存储
        // 修改 ConcurrentBestResult 类
        private class ConcurrentBestResult
        {
            private readonly object _lock = new object();
            private readonly double _targetValue;

            private double _bestValue;
            private double _minError = double.MaxValue;
            private long _bestIndex;
            private int[] _bestIndices;

            public ConcurrentBestResult(double targetValue)
            {
                _targetValue = targetValue;
            }

            public void UpdateIfBetter(double value, double error, long globalIndex, int[] indices)
            {
                if (error >= _minError) return;

                lock (_lock)
                {
                    if (error < _minError)
                    {
                        _minError = error;
                        _bestValue = value;
                        _bestIndex = globalIndex;
                        _bestIndices = (int[])indices.Clone();
                    }
                }
            }

            // 简化 GetResult，只返回最佳结果的元数据
            public (double bestValue, long bestIndex, int[] bestIndices) GetBestResult()
            {
                return (_bestValue, _bestIndex, _bestIndices);
            }
        }
    }
}
