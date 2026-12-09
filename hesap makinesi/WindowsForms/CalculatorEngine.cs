using System;
using System.Globalization;
using System.Text;

namespace HesapMakinesi;

public enum CalculatorOperator
{
    Add,
    Subtract,
    Multiply,
    Divide
}

public sealed class CalculatorEngine
{
    private const int MaxInputDigits = 15;

    private static readonly NumberFormatInfo TurkishFormat = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NegativeSign = "-"
    };

    private string _currentInput = "0";
    private decimal? _storedValue;
    private CalculatorOperator? _pendingOperator;
    private CalculatorOperator? _lastOperator;
    private decimal? _lastRightOperand;
    private bool _awaitingSecondOperand;
    private bool _replaceInputOnNextDigit;
    private bool _justEvaluated;
    private bool _isTyping;
    private string _expressionText = string.Empty;
    private string? _errorMessage;

    public bool HasError => _errorMessage is not null;

    public string ExpressionText => _expressionText;

    public CalculatorOperator? ActiveOperator =>
        !HasError && _awaitingSecondOperand ? _pendingOperator : null;

    public string DisplayText
    {
        get
        {
            if (_errorMessage is not null)
            {
                return _errorMessage;
            }

            if (_isTyping)
            {
                return FormatTypedInput(_currentInput);
            }

            return TryParseCurrent(out decimal value)
                ? FormatNumber(value)
                : FormatTypedInput(_currentInput);
        }
    }

    public string CopyableText
    {
        get
        {
            if (_errorMessage is not null)
            {
                return string.Empty;
            }

            return TryParseCurrent(out decimal value)
                ? DecimalToRawString(value).Replace('.', ',')
                : _currentInput.Replace('.', ',');
        }
    }

    public void InputDigit(char digit)
    {
        if (digit < '0' || digit > '9')
        {
            return;
        }

        if (HasError)
        {
            ClearAll();
        }

        if (_justEvaluated)
        {
            ResetEvaluationHistory();
            _currentInput = digit.ToString();
            _replaceInputOnNextDigit = false;
            _awaitingSecondOperand = false;
            _isTyping = true;
            return;
        }

        if (_replaceInputOnNextDigit)
        {
            _currentInput = digit.ToString();
            _replaceInputOnNextDigit = false;
            _awaitingSecondOperand = false;
            _isTyping = true;
            return;
        }

        if (CountDigits(_currentInput) >= MaxInputDigits)
        {
            return;
        }

        if (_currentInput == "0")
        {
            _currentInput = digit.ToString();
        }
        else if (_currentInput == "-0")
        {
            _currentInput = "-" + digit;
        }
        else
        {
            _currentInput += digit;
        }

        _awaitingSecondOperand = false;
        _isTyping = true;
    }

    public void InputDecimalSeparator()
    {
        if (HasError)
        {
            ClearAll();
        }

        if (_justEvaluated)
        {
            ResetEvaluationHistory();
            _currentInput = "0.";
            _replaceInputOnNextDigit = false;
            _awaitingSecondOperand = false;
            _isTyping = true;
            return;
        }

        if (_replaceInputOnNextDigit)
        {
            _currentInput = "0.";
            _replaceInputOnNextDigit = false;
            _awaitingSecondOperand = false;
            _isTyping = true;
            return;
        }

        if (!_currentInput.Contains('.'))
        {
            _currentInput += ".";
        }

        _awaitingSecondOperand = false;
        _isTyping = true;
    }

    public void InputOperator(CalculatorOperator op)
    {
        if (HasError)
        {
            ClearAll();
            return;
        }

        if (_pendingOperator.HasValue && _storedValue.HasValue && !_awaitingSecondOperand)
        {
            if (!TryParseCurrent(out decimal right))
            {
                SetError("Geçersiz sayı");
                return;
            }

            if (!TryCompute(_storedValue.Value, right, _pendingOperator.Value, out decimal result))
            {
                return;
            }

            _storedValue = result;
            _currentInput = DecimalToRawString(result);
        }
        else if (!_pendingOperator.HasValue)
        {
            if (!TryParseCurrent(out decimal current))
            {
                SetError("Geçersiz sayı");
                return;
            }

            _storedValue = current;
        }

        _pendingOperator = op;
        _awaitingSecondOperand = true;
        _replaceInputOnNextDigit = true;
        _justEvaluated = false;
        _isTyping = false;
        _expressionText = $"{FormatNumber(_storedValue!.Value)} {GetOperatorSymbol(op)}";
    }

    public void Evaluate()
    {
        if (HasError)
        {
            ClearAll();
            return;
        }

        if (!TryParseCurrent(out decimal current))
        {
            SetError("Geçersiz sayı");
            return;
        }

        if (_pendingOperator.HasValue && _storedValue.HasValue)
        {
            decimal left = _storedValue.Value;
            CalculatorOperator op = _pendingOperator.Value;

            if (!TryCompute(left, current, op, out decimal result))
            {
                return;
            }

            _expressionText = $"{FormatNumber(left)} {GetOperatorSymbol(op)} {FormatNumber(current)} =";
            _currentInput = DecimalToRawString(result);
            _lastOperator = op;
            _lastRightOperand = current;
            _storedValue = null;
            _pendingOperator = null;
            _awaitingSecondOperand = false;
            _replaceInputOnNextDigit = true;
            _justEvaluated = true;
            _isTyping = false;
            return;
        }

        if (_justEvaluated && _lastOperator.HasValue && _lastRightOperand.HasValue)
        {
            CalculatorOperator op = _lastOperator.Value;
            decimal right = _lastRightOperand.Value;

            if (!TryCompute(current, right, op, out decimal result))
            {
                return;
            }

            _expressionText = $"{FormatNumber(current)} {GetOperatorSymbol(op)} {FormatNumber(right)} =";
            _currentInput = DecimalToRawString(result);
            _replaceInputOnNextDigit = true;
            _justEvaluated = true;
            _isTyping = false;
            return;
        }

        _currentInput = DecimalToRawString(current);
        _expressionText = $"{FormatNumber(current)} =";
        _replaceInputOnNextDigit = true;
        _justEvaluated = true;
        _isTyping = false;
    }

    public void ApplyPercent()
    {
        if (HasError)
        {
            ClearAll();
            return;
        }

        if (!TryParseCurrent(out decimal current))
        {
            SetError("Geçersiz sayı");
            return;
        }

        decimal percentValue;
        try
        {
            if (_storedValue.HasValue && _pendingOperator.HasValue)
            {
                percentValue = _pendingOperator.Value is CalculatorOperator.Add or CalculatorOperator.Subtract
                    ? _storedValue.Value * current / 100m
                    : current / 100m;

                percentValue = SnapPrecisionArtifact(percentValue);
                _expressionText =
                    $"{FormatNumber(_storedValue.Value)} {GetOperatorSymbol(_pendingOperator.Value)} {FormatNumber(percentValue)}";
            }
            else
            {
                percentValue = SnapPrecisionArtifact(current / 100m);
                _expressionText = $"{FormatNumber(current)} %";
            }
        }
        catch (OverflowException)
        {
            SetError("Taşma hatası");
            return;
        }

        _currentInput = DecimalToRawString(percentValue);
        _awaitingSecondOperand = false;
        _replaceInputOnNextDigit = true;
        _justEvaluated = false;
        _isTyping = false;
    }

    public void ToggleSign()
    {
        if (HasError)
        {
            ClearAll();
            return;
        }

        if (_justEvaluated)
        {
            _expressionText = string.Empty;
            _justEvaluated = false;
        }

        if (_awaitingSecondOperand && _pendingOperator.HasValue)
        {
            _awaitingSecondOperand = false;
            _replaceInputOnNextDigit = false;
        }

        if (TryParseCurrent(out decimal value) && value == 0m && !_currentInput.Contains('.'))
        {
            return;
        }

        _currentInput = _currentInput.StartsWith('-')
            ? _currentInput[1..]
            : "-" + _currentInput;
    }

    public void Backspace()
    {
        if (HasError)
        {
            ClearAll();
            return;
        }

        if (_justEvaluated)
        {
            _expressionText = string.Empty;
            _justEvaluated = false;
            return;
        }

        if (_replaceInputOnNextDigit)
        {
            return;
        }

        if (_currentInput.Length <= 1 || (_currentInput.Length == 2 && _currentInput[0] == '-'))
        {
            _currentInput = "0";
        }
        else
        {
            _currentInput = _currentInput[..^1];
            if (_currentInput == "-")
            {
                _currentInput = "0";
            }
        }

        _isTyping = true;
    }

    public void ClearEntry()
    {
        if (HasError || _justEvaluated)
        {
            ClearAll();
            return;
        }

        _currentInput = "0";
        _replaceInputOnNextDigit = false;
        _isTyping = false;
    }

    public void ClearAll()
    {
        _currentInput = "0";
        _storedValue = null;
        _pendingOperator = null;
        _lastOperator = null;
        _lastRightOperand = null;
        _awaitingSecondOperand = false;
        _replaceInputOnNextDigit = false;
        _justEvaluated = false;
        _isTyping = false;
        _expressionText = string.Empty;
        _errorMessage = null;
    }

    public bool TryPaste(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string cleaned = text.Trim()
            .Replace('\u2212', '-')
            .Replace(" ", string.Empty);

        int lastDot = cleaned.LastIndexOf('.');
        int lastComma = cleaned.LastIndexOf(',');

        if (lastDot >= 0 && lastComma >= 0)
        {
            if (lastComma > lastDot)
            {
                cleaned = cleaned.Replace(".", string.Empty).Replace(',', '.');
            }
            else
            {
                cleaned = cleaned.Replace(",", string.Empty);
            }
        }
        else if (lastComma >= 0)
        {
            int commaCount = CountChar(cleaned, ',');
            cleaned = commaCount > 1
                ? cleaned.Replace(",", string.Empty)
                : cleaned.Replace(',', '.');
        }
        else if (lastDot >= 0)
        {
            int dotCount = CountChar(cleaned, '.');
            if (dotCount > 1)
            {
                cleaned = cleaned.Replace(".", string.Empty);
            }
        }

        if (!decimal.TryParse(
                cleaned,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
                CultureInfo.InvariantCulture,
                out decimal parsed))
        {
            return false;
        }

        if (HasError || _justEvaluated)
        {
            ClearAll();
        }

        _currentInput = DecimalToRawString(parsed);
        _awaitingSecondOperand = false;
        _replaceInputOnNextDigit = false;
        _isTyping = false;
        return true;
    }

    private void ResetEvaluationHistory()
    {
        _storedValue = null;
        _pendingOperator = null;
        _lastOperator = null;
        _lastRightOperand = null;
        _expressionText = string.Empty;
        _justEvaluated = false;
    }

    private bool TryCompute(decimal left, decimal right, CalculatorOperator op, out decimal result)
    {
        result = 0m;
        try
        {
            result = op switch
            {
                CalculatorOperator.Add => left + right,
                CalculatorOperator.Subtract => left - right,
                CalculatorOperator.Multiply => left * right,
                CalculatorOperator.Divide => right == 0m
                    ? throw new DivideByZeroException()
                    : left / right,
                _ => throw new InvalidOperationException("Bilinmeyen işlem")
            };

            result = SnapPrecisionArtifact(result);
            return true;
        }
        catch (DivideByZeroException)
        {
            SetError("Sıfıra bölünemez");
            return false;
        }
        catch (OverflowException)
        {
            SetError("Taşma hatası");
            return false;
        }
    }

    private void SetError(string message)
    {
        _errorMessage = message;
        _storedValue = null;
        _pendingOperator = null;
        _lastOperator = null;
        _lastRightOperand = null;
        _awaitingSecondOperand = false;
        _replaceInputOnNextDigit = true;
        _justEvaluated = false;
        _isTyping = false;
    }

    private bool TryParseCurrent(out decimal value)
    {
        string toParse = _currentInput.EndsWith('.') ? _currentInput[..^1] : _currentInput;
        if (toParse is "" or "-")
        {
            value = 0m;
            return true;
        }

        return decimal.TryParse(
            toParse,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    private static decimal SnapPrecisionArtifact(decimal value)
    {
        if (value == 0m)
        {
            return 0m;
        }

        decimal rounded = Math.Round(value, 12, MidpointRounding.AwayFromZero);
        if (Math.Abs(value - rounded) < 0.000000000000000000000001m)
        {
            return rounded;
        }

        return value;
    }

    private static string DecimalToRawString(decimal value)
    {
        if (value == 0m)
        {
            return "0";
        }

        string text = value.ToString("0.############################", CultureInfo.InvariantCulture);
        return text == "-0" ? "0" : text;
    }

    private static string FormatNumber(decimal value)
    {
        if (value == 0m)
        {
            return "0";
        }

        decimal abs = Math.Abs(value);
        if (abs >= 1_000_000_000_000_000m || abs < 0.0000000001m)
        {
            return value.ToString("0.#########E+0", TurkishFormat);
        }

        int intDigits = abs >= 1m
            ? ((long)Math.Truncate(abs)).ToString(CultureInfo.InvariantCulture).Length
            : 1;
        int maxFractionalDigits = Math.Clamp(14 - intDigits, 0, 10);

        decimal rounded = Math.Round(value, maxFractionalDigits, MidpointRounding.AwayFromZero);
        if (rounded == 0m)
        {
            return "0";
        }

        return FormatTypedInput(DecimalToRawString(rounded));
    }

    private static string FormatTypedInput(string raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return "0";
        }

        bool isNegative = raw.StartsWith('-');
        string unsignedRaw = isNegative ? raw[1..] : raw;

        int dotIndex = unsignedRaw.IndexOf('.');
        string intPart = dotIndex >= 0 ? unsignedRaw[..dotIndex] : unsignedRaw;
        string? fracPart = dotIndex >= 0 ? unsignedRaw[(dotIndex + 1)..] : null;

        string formattedInt = AddThousandsSeparators(intPart);

        var sb = new StringBuilder();
        if (isNegative)
        {
            sb.Append('-');
        }

        sb.Append(formattedInt);
        if (fracPart is not null)
        {
            sb.Append(',');
            sb.Append(fracPart);
        }

        return sb.ToString();
    }

    private static string AddThousandsSeparators(string digits)
    {
        if (digits.Length <= 3)
        {
            return digits;
        }

        var sb = new StringBuilder(digits.Length + (digits.Length / 3));
        int remainder = digits.Length % 3;
        if (remainder > 0)
        {
            sb.Append(digits, 0, remainder);
            sb.Append('.');
        }

        for (int i = remainder; i < digits.Length; i += 3)
        {
            if (i > remainder)
            {
                sb.Append('.');
            }

            sb.Append(digits, i, 3);
        }

        return sb.ToString();
    }

    private static int CountDigits(string text)
    {
        int count = 0;
        foreach (char c in text)
        {
            if (c >= '0' && c <= '9')
            {
                count++;
            }
        }

        return count;
    }

    private static int CountChar(string text, char target)
    {
        int count = 0;
        foreach (char c in text)
        {
            if (c == target)
            {
                count++;
            }
        }

        return count;
    }

    public static string GetOperatorSymbol(CalculatorOperator op) => op switch
    {
        CalculatorOperator.Add => "+",
        CalculatorOperator.Subtract => "−",
        CalculatorOperator.Multiply => "×",
        CalculatorOperator.Divide => "÷",
        _ => string.Empty
    };
}
