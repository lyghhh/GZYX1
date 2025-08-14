using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.BatchFormula
{
    public class BatchFormulaCalculator
    {// 内部状态
        private string _formula = string.Empty;
        private Func<IList<double>[], int, double> _compiledExpression;
        private List<string> _variableNames = new List<string>();
        private Dictionary<string, int> _variableIndexMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // 支持的数学函数
        private static readonly Dictionary<string, MethodInfo> MathFunctions = new Dictionary<string, MethodInfo>(StringComparer.OrdinalIgnoreCase)
    {
        {"Sin", GetMathMethod("Sin")},
        {"Cos", GetMathMethod("Cos")},
        {"Tan", GetMathMethod("Tan")},
        {"Asin", GetMathMethod("Asin")},
        {"Acos", GetMathMethod("Acos")},
        {"Atan", GetMathMethod("Atan")},
        {"Sqrt", GetMathMethod("Sqrt")},
        {"Log", GetMathMethod("Log", new[] { typeof(double) })},
        {"Log10", GetMathMethod("Log10")},
        {"Exp", GetMathMethod("Exp")},
        {"Abs", GetMathMethod("Abs", new[] { typeof(double) })},
        {"Pow", GetMathMethod("Pow", new[] { typeof(double), typeof(double) })}
    };

        // 常量
        private static readonly Dictionary<string, double> Constants = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
    {
        {"PI", Math.PI},
        {"E", Math.E}
    };
        public void SetFormula(string formula, List<string> variableNames)
        {
            if (_formula != formula || !_variableNames.SequenceEqual(variableNames))
            {
                _formula = formula;
                _variableNames = new List<string>(variableNames);
                CompileExpression();
            }
        }


        public double[] CalculateBatch(IList<double>[] variableArrays, int batchSize)
        {
            if (_compiledExpression == null)
                throw new InvalidOperationException("表达式未编译");

            if (variableArrays.Length != _variableNames.Count)
                throw new ArgumentException($"预期 {_variableNames.Count} 个变量数组，但收到 {variableArrays.Length}");

            var results = new double[batchSize];

            Parallel.For(0, batchSize, i =>
            {
                results[i] = _compiledExpression(variableArrays, i);
            });

            return results;
        }

        private void CompileExpression()
        {
            try
            {
                // 确保变量索引映射已正确创建
                _variableIndexMap = _variableNames
                    .Select((name, index) => (name, index))
                    .ToDictionary(x => x.name, x => x.index, StringComparer.OrdinalIgnoreCase);

                // 创建解析器时传入变量名列表
                var parser = new ExpressionParser(_formula, _variableNames);
                Expression expression = parser.Parse();

                // 创建参数表达式
                var arraysParam = Expression.Parameter(typeof(IList<double>[]), "arrays");
                var indexParam = Expression.Parameter(typeof(int), "index");

                // 创建访问者来替换变量访问
                var visitor = new ArrayAccessVisitor(arraysParam, indexParam, _variableIndexMap);
                expression = visitor.Visit(expression);

                // 编译表达式
                _compiledExpression = Expression.Lambda<Func<IList<double>[], int, double>>(
                    expression, arraysParam, indexParam).Compile();
            }
            catch (Exception ex)
            {
                // 添加详细的错误信息
                string variableList = string.Join(", ", _variableNames);
                throw new InvalidOperationException(
                    $"表达式编译失败: {ex.Message}\n" +
                    $"公式: {_formula}\n" +
                    $"可用变量: {variableList}", ex);
            }
        }

        private static MethodInfo GetMathMethod(string name, Type[] paramTypes = null)
        {
            paramTypes ??= new[] { typeof(double) };
            return typeof(Math).GetMethod(name, paramTypes) ??
                   throw new MissingMethodException($"Math.{name} 方法未找到");
        }

        private class ExpressionParser
        {
            private readonly string _expression;
            private readonly List<string> _variableNames;
            private int _position;
            private Token _currentToken;

            public ExpressionParser(string expression, List<string> variableNames)
            {
                _expression = expression.Replace(" ", "");
                _variableNames = variableNames;
                _position = 0;
                _currentToken = GetNextToken();
            }

            public Expression Parse()
            {
                return ParseExpression();
            }

            private Expression ParseExpression()
            {
                Expression left = ParseTerm();

                while (_currentToken.Type == TokenType.Plus || _currentToken.Type == TokenType.Minus)
                {
                    Token op = _currentToken;
                    _currentToken = GetNextToken();
                    Expression right = ParseTerm();

                    left = op.Type == TokenType.Plus ?
                        Expression.Add(left, right) :
                        Expression.Subtract(left, right);
                }

                return left;
            }

            private Expression ParseTerm()
            {
                Expression left = ParseFactor();

                while (_currentToken.Type == TokenType.Multiply || _currentToken.Type == TokenType.Divide)
                {
                    Token op = _currentToken;
                    _currentToken = GetNextToken();
                    Expression right = ParseFactor();

                    left = op.Type == TokenType.Multiply ?
                        Expression.Multiply(left, right) :
                        Expression.Divide(left, right);
                }

                return left;
            }

            private Expression ParseFactor()
            {
                if (_currentToken.Type == TokenType.Plus || _currentToken.Type == TokenType.Minus)
                {
                    Token op = _currentToken;
                    _currentToken = GetNextToken();
                    Expression expr = ParseFactor();
                    return op.Type == TokenType.Minus ? Expression.Negate(expr) : expr;
                }

                return ParsePower();
            }

            private Expression ParsePower()
            {
                Expression left = ParsePrimary();

                if (_currentToken.Type == TokenType.Power)
                {
                    _currentToken = GetNextToken();
                    Expression right = ParseFactor();
                    left = Expression.Call(MathFunctions["Pow"], left, right);
                }

                return left;
            }

            private Expression ParsePrimary()
            {
                if (_currentToken.Type == TokenType.Number)
                {
                    double value = _currentToken.Value;
                    _currentToken = GetNextToken();
                    return Expression.Constant(value);
                }

                if (_currentToken.Type == TokenType.Identifier)
                {
                    string identifier = _currentToken.Identifier;
                    _currentToken = GetNextToken();

                    // 检查常量
                    if (Constants.TryGetValue(identifier, out double constValue))
                    {
                        return Expression.Constant(constValue);
                    }

                    // 检查变量名是否在允许的列表中
                    if (_variableNames.Contains(identifier, StringComparer.OrdinalIgnoreCase))
                    {
                        // 返回变量占位符
                        return Expression.Parameter(typeof(double), identifier);
                    }

                    // 检查函数
                    if (_currentToken.Type == TokenType.LeftParenthesis)
                    {
                        return ParseFunctionCall(identifier);
                    }

                    throw new InvalidOperationException($"未定义的变量或函数: {identifier}");
                }

                if (_currentToken.Type == TokenType.LeftParenthesis)
                {
                    _currentToken = GetNextToken();
                    Expression expr = ParseExpression();

                    if (_currentToken.Type != TokenType.RightParenthesis)
                        throw new InvalidOperationException("缺少右括号");

                    _currentToken = GetNextToken();
                    return expr;
                }

                throw new InvalidOperationException($"语法错误，位置: {_position}");
            }

            private Expression ParseFunctionCall(string functionName)
            {
                if (!MathFunctions.TryGetValue(functionName, out MethodInfo method))
                    throw new InvalidOperationException($"未知函数: {functionName}");

                // 跳过左括号
                _currentToken = GetNextToken();

                // 解析参数
                var arguments = new List<Expression>();
                while (true)
                {
                    arguments.Add(ParseExpression());

                    if (_currentToken.Type == TokenType.Comma)
                    {
                        _currentToken = GetNextToken();
                        continue;
                    }

                    if (_currentToken.Type == TokenType.RightParenthesis)
                    {
                        _currentToken = GetNextToken();
                        break;
                    }

                    if (_currentToken.Type == TokenType.End)
                    {
                        throw new InvalidOperationException("函数缺少右括号");
                    }
                }

                // 验证参数数量
                var parameters = method.GetParameters();
                if (arguments.Count != parameters.Length)
                    throw new InvalidOperationException($"函数 {functionName} 需要 {parameters.Length} 个参数，但提供了 {arguments.Count}");

                return Expression.Call(null, method, arguments);
            }

            private Token GetNextToken()
            {
                if (_position >= _expression.Length)
                    return new Token(TokenType.End);

                char current = _expression[_position++];

                // 数字
                if (char.IsDigit(current) || current == '.')
                {
                    int start = _position - 1;
                    bool hasDecimal = current == '.';

                    while (_position < _expression.Length)
                    {
                        char c = _expression[_position];
                        if (char.IsDigit(c))
                        {
                            _position++;
                        }
                        else if (c == '.' && !hasDecimal)
                        {
                            hasDecimal = true;
                            _position++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    string numberStr = _expression.Substring(start, _position - start);
                    if (double.TryParse(numberStr, out double value))
                    {
                        return new Token(TokenType.Number, value);
                    }

                    throw new InvalidOperationException($"无效数字: {numberStr}");
                }

                // 标识符
                if (char.IsLetter(current))
                {
                    int start = _position - 1;

                    while (_position < _expression.Length)
                    {
                        char c = _expression[_position];
                        if (char.IsLetterOrDigit(c) || c == '_')
                        {
                            _position++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    string identifier = _expression.Substring(start, _position - start);
                    return new Token(TokenType.Identifier, identifier);
                }

                // 运算符
                switch (current)
                {
                    case '+': return new Token(TokenType.Plus);
                    case '-': return new Token(TokenType.Minus);
                    case '*': return new Token(TokenType.Multiply);
                    case '/': return new Token(TokenType.Divide);
                    case '^': return new Token(TokenType.Power);
                    case '(': return new Token(TokenType.LeftParenthesis);
                    case ')': return new Token(TokenType.RightParenthesis);
                    case ',': return new Token(TokenType.Comma);
                }

                throw new InvalidOperationException($"未知字符: {current}");
            }

            private enum TokenType
            {
                Number,
                Identifier,
                Plus,
                Minus,
                Multiply,
                Divide,
                Power,
                LeftParenthesis,
                RightParenthesis,
                Comma,
                End
            }

            private class Token
            {
                public TokenType Type { get; }
                public double Value { get; }
                public string Identifier { get; }

                public Token(TokenType type)
                {
                    Type = type;
                }

                public Token(TokenType type, double value) : this(type)
                {
                    Value = value;
                }

                public Token(TokenType type, string identifier) : this(type)
                {
                    Identifier = identifier;
                }
            }
        }


        // 表达式访问器，用于将变量访问替换为数组索引访问
        private class ArrayAccessVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression _arraysParam;
            private readonly ParameterExpression _indexParam;
            private readonly Dictionary<string, int> _variableIndexMap;

            public ArrayAccessVisitor(
                ParameterExpression arraysParam,
                ParameterExpression indexParam,
                Dictionary<string, int> variableIndexMap)
            {
                _arraysParam = arraysParam;
                _indexParam = indexParam;
                _variableIndexMap = variableIndexMap;
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                // 确保变量名在映射中
                if (_variableIndexMap.TryGetValue(node.Name, out int index))
                {
                    // 访问数组: arrays[index][position]
                    var arrayAccess = Expression.ArrayIndex(_arraysParam, Expression.Constant(index));
                    return Expression.Convert(
                        Expression.Property(arrayAccess, "Item", _indexParam),
                        typeof(double));
                }

                // 添加更详细的错误信息
                throw new InvalidOperationException(
                    $"变量 '{node.Name}' 未在索引映射中找到。\n" +
                    $"可用变量: {string.Join(", ", _variableIndexMap.Keys)}");
            }
        }
    }
}
