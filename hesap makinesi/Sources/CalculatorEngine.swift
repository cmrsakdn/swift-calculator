import Foundation

public enum CalculatorOperator: String, CaseIterable, Equatable, Hashable {
    case add = "+"
    case subtract = "−"
    case multiply = "×"
    case divide = "÷"

    public var symbol: String { rawValue }
}

public final class CalculatorEngine {
    private static let maxInputDigits = 15
    private static let posixLocale = Locale(identifier: "en_US_POSIX")
    private static let maxDisplayPlainValue = Decimal(string: "1000000000000000", locale: posixLocale)!
    private static let minDisplayPlainValue = Decimal(string: "0.0000000001", locale: posixLocale)!
    private static let snapThreshold = Decimal(string: "0.000000000000000000000001", locale: posixLocale)!
    private static let snapMaxMagnitude = Decimal(string: "100000000000000000000", locale: posixLocale)!

    private var currentInput: String = "0"
    private var storedValue: Decimal?
    private var pendingOperator: CalculatorOperator?
    private var lastOperator: CalculatorOperator?
    private var lastRightOperand: Decimal?
    private var awaitingSecondOperand: Bool = false
    private var replaceInputOnNextDigit: Bool = false
    private var justEvaluated: Bool = false
    private var isTyping: Bool = false
    private var expressionTextStorage: String = ""
    private var errorMessage: String?

    public init() {}

    public var hasError: Bool {
        errorMessage != nil
    }

    public var expressionText: String {
        expressionTextStorage
    }

    public var activeOperator: CalculatorOperator? {
        !hasError && awaitingSecondOperand ? pendingOperator : nil
    }

    public var displayText: String {
        if let error = errorMessage {
            return error
        }

        if isTyping {
            return Self.formatTypedInput(currentInput)
        }

        if let value = parseCurrentValue() {
            return Self.formatNumber(value)
        }

        return Self.formatTypedInput(currentInput)
    }

    public var copyableText: String {
        if errorMessage != nil {
            return ""
        }

        if let value = parseCurrentValue() {
            return Self.decimalToRawString(value).replacingOccurrences(of: ".", with: ",")
        }

        return currentInput.replacingOccurrences(of: ".", with: ",")
    }

    public func inputDigit(_ digit: Character) {
        guard digit >= "0" && digit <= "9" else { return }

        if hasError {
            clearAll()
        }

        if justEvaluated {
            resetEvaluationHistory()
            currentInput = String(digit)
            replaceInputOnNextDigit = false
            awaitingSecondOperand = false
            isTyping = true
            return
        }

        if replaceInputOnNextDigit {
            currentInput = String(digit)
            replaceInputOnNextDigit = false
            awaitingSecondOperand = false
            isTyping = true
            return
        }

        if Self.countDigits(currentInput) >= Self.maxInputDigits {
            return
        }

        if currentInput == "0" {
            currentInput = String(digit)
        } else if currentInput == "-0" {
            currentInput = "-\(digit)"
        } else {
            currentInput.append(digit)
        }

        awaitingSecondOperand = false
        isTyping = true
    }

    public func inputDecimalSeparator() {
        if hasError {
            clearAll()
        }

        if justEvaluated {
            resetEvaluationHistory()
            currentInput = "0."
            replaceInputOnNextDigit = false
            awaitingSecondOperand = false
            isTyping = true
            return
        }

        if replaceInputOnNextDigit {
            currentInput = "0."
            replaceInputOnNextDigit = false
            awaitingSecondOperand = false
            isTyping = true
            return
        }

        if !currentInput.contains(".") {
            currentInput.append(".")
        }

        awaitingSecondOperand = false
        isTyping = true
    }

    public func inputOperator(_ op: CalculatorOperator) {
        if hasError {
            clearAll()
            return
        }

        if let existingOp = pendingOperator, let left = storedValue, !awaitingSecondOperand {
            guard let right = parseCurrentValue() else {
                setError("Geçersiz sayı")
                return
            }

            guard let result = compute(left, right, existingOp) else {
                return
            }

            storedValue = result
            currentInput = Self.decimalToRawString(result)
        } else if pendingOperator == nil {
            guard let current = parseCurrentValue() else {
                setError("Geçersiz sayı")
                return
            }

            storedValue = current
        }

        pendingOperator = op
        awaitingSecondOperand = true
        replaceInputOnNextDigit = true
        justEvaluated = false
        isTyping = false
        if let stored = storedValue {
            expressionTextStorage = "\(Self.formatNumber(stored)) \(op.symbol)"
        }
    }

    public func evaluate() {
        if hasError {
            clearAll()
            return
        }

        guard let current = parseCurrentValue() else {
            setError("Geçersiz sayı")
            return
        }

        if let op = pendingOperator, let left = storedValue {
            guard let result = compute(left, current, op) else {
                return
            }

            expressionTextStorage = "\(Self.formatNumber(left)) \(op.symbol) \(Self.formatNumber(current)) ="
            currentInput = Self.decimalToRawString(result)
            lastOperator = op
            lastRightOperand = current
            storedValue = nil
            pendingOperator = nil
            awaitingSecondOperand = false
            replaceInputOnNextDigit = true
            justEvaluated = true
            isTyping = false
            return
        }

        if justEvaluated, let op = lastOperator, let right = lastRightOperand {
            guard let result = compute(current, right, op) else {
                return
            }

            expressionTextStorage = "\(Self.formatNumber(current)) \(op.symbol) \(Self.formatNumber(right)) ="
            currentInput = Self.decimalToRawString(result)
            replaceInputOnNextDigit = true
            justEvaluated = true
            isTyping = false
            return
        }

        currentInput = Self.decimalToRawString(current)
        expressionTextStorage = "\(Self.formatNumber(current)) ="
        replaceInputOnNextDigit = true
        justEvaluated = true
        isTyping = false
    }

    public func applyPercent() {
        if hasError {
            clearAll()
            return
        }

        guard let current = parseCurrentValue() else {
            setError("Geçersiz sayı")
            return
        }

        let hundred = Decimal(100)
        let percentValue: Decimal

        if let stored = storedValue, let op = pendingOperator {
            if op == .add || op == .subtract {
                guard let product = compute(stored, current, .multiply),
                      let divided = compute(product, hundred, .divide) else {
                    return
                }
                percentValue = divided
            } else {
                guard let divided = compute(current, hundred, .divide) else {
                    return
                }
                percentValue = divided
            }
            expressionTextStorage = "\(Self.formatNumber(stored)) \(op.symbol) \(Self.formatNumber(percentValue))"
        } else {
            guard let divided = compute(current, hundred, .divide) else {
                return
            }
            percentValue = divided
            expressionTextStorage = "\(Self.formatNumber(current)) %"
        }

        currentInput = Self.decimalToRawString(percentValue)
        awaitingSecondOperand = false
        replaceInputOnNextDigit = true
        justEvaluated = false
        isTyping = false
    }

    public func toggleSign() {
        if hasError {
            clearAll()
            return
        }

        if justEvaluated {
            expressionTextStorage = ""
            justEvaluated = false
        }

        if awaitingSecondOperand && pendingOperator != nil {
            awaitingSecondOperand = false
            replaceInputOnNextDigit = false
        }

        if let value = parseCurrentValue(), value == .zero, !currentInput.contains(".") {
            return
        }

        if currentInput.hasPrefix("-") {
            currentInput.removeFirst()
        } else {
            currentInput = "-" + currentInput
        }
    }

    public func backspace() {
        if hasError {
            clearAll()
            return
        }

        if justEvaluated {
            expressionTextStorage = ""
            justEvaluated = false
            return
        }

        if replaceInputOnNextDigit {
            return
        }

        if currentInput.count <= 1 || (currentInput.count == 2 && currentInput.hasPrefix("-")) {
            currentInput = "0"
        } else {
            currentInput.removeLast()
            if currentInput == "-" {
                currentInput = "0"
            }
        }

        isTyping = true
    }

    public func clearEntry() {
        if hasError || justEvaluated {
            clearAll()
            return
        }

        currentInput = "0"
        replaceInputOnNextDigit = false
        isTyping = false
    }

    public func clearAll() {
        currentInput = "0"
        storedValue = nil
        pendingOperator = nil
        lastOperator = nil
        lastRightOperand = nil
        awaitingSecondOperand = false
        replaceInputOnNextDigit = false
        justEvaluated = false
        isTyping = false
        expressionTextStorage = ""
        errorMessage = nil
    }

    @discardableResult
    public func tryPaste(_ text: String?) -> Bool {
        guard let rawText = text?.trimmingCharacters(in: .whitespacesAndNewlines), !rawText.isEmpty else {
            return false
        }

        var cleaned = rawText
            .replacingOccurrences(of: "−", with: "-")
            .replacingOccurrences(of: " ", with: "")

        let lastDot = cleaned.lastIndex(of: ".")
        let lastComma = cleaned.lastIndex(of: ",")

        if let d = lastDot, let c = lastComma {
            if c > d {
                cleaned = cleaned
                    .replacingOccurrences(of: ".", with: "")
                    .replacingOccurrences(of: ",", with: ".")
            } else {
                cleaned = cleaned.replacingOccurrences(of: ",", with: "")
            }
        } else if lastComma != nil {
            let commaCount = cleaned.filter { $0 == "," }.count
            cleaned = commaCount > 1
                ? cleaned.replacingOccurrences(of: ",", with: "")
                : cleaned.replacingOccurrences(of: ",", with: ".")
        } else if lastDot != nil {
            let dotCount = cleaned.filter { $0 == "." }.count
            if dotCount > 1 {
                cleaned = cleaned.replacingOccurrences(of: ".", with: "")
            }
        }

        guard let parsed = Decimal(string: cleaned, locale: Self.posixLocale), !parsed.isNaN else {
            return false
        }

        if hasError || justEvaluated {
            clearAll()
        }

        currentInput = Self.decimalToRawString(parsed)
        awaitingSecondOperand = false
        replaceInputOnNextDigit = false
        isTyping = false
        return true
    }

    private func resetEvaluationHistory() {
        storedValue = nil
        pendingOperator = nil
        lastOperator = nil
        lastRightOperand = nil
        expressionTextStorage = ""
        justEvaluated = false
    }

    private func compute(_ left: Decimal, _ right: Decimal, _ op: CalculatorOperator) -> Decimal? {
        var lhs = left
        var rhs = right
        var result = Decimal()
        let status: NSDecimalNumber.CalculationError

        switch op {
        case .add:
            status = NSDecimalAdd(&result, &lhs, &rhs, .plain)
        case .subtract:
            status = NSDecimalSubtract(&result, &lhs, &rhs, .plain)
        case .multiply:
            status = NSDecimalMultiply(&result, &lhs, &rhs, .plain)
        case .divide:
            if right == .zero {
                setError("Sıfıra bölünemez")
                return nil
            }
            status = NSDecimalDivide(&result, &lhs, &rhs, .plain)
        }

        switch status {
        case .noError, .lossOfPrecision:
            if result.isNaN {
                setError("Geçersiz işlem")
                return nil
            }
            return Self.snapPrecisionArtifact(result)
        case .divideByZero:
            setError("Sıfıra bölünemez")
            return nil
        case .overflow:
            setError("Taşma hatası")
            return nil
        case .underflow:
            return .zero
        @unknown default:
            setError("Hesaplama hatası")
            return nil
        }
    }

    private func setError(_ message: String) {
        errorMessage = message
        storedValue = nil
        pendingOperator = nil
        lastOperator = nil
        lastRightOperand = nil
        awaitingSecondOperand = false
        replaceInputOnNextDigit = true
        justEvaluated = false
        isTyping = false
    }

    private func parseCurrentValue() -> Decimal? {
        var toParse = currentInput
        if toParse.hasSuffix(".") {
            toParse.removeLast()
        }
        if toParse.isEmpty || toParse == "-" {
            return .zero
        }
        guard let value = Decimal(string: toParse, locale: Self.posixLocale), !value.isNaN else {
            return nil
        }
        return value
    }

    private static func snapPrecisionArtifact(_ value: Decimal) -> Decimal {
        if value == .zero {
            return .zero
        }

        let magnitude = value < .zero ? -value : value
        if magnitude >= snapMaxMagnitude {
            return value
        }

        var copy = value
        var rounded = Decimal()
        NSDecimalRound(&rounded, &copy, 12, .plain)

        var diff = Decimal()
        var a = value
        var b = rounded
        let status = NSDecimalSubtract(&diff, &a, &b, .plain)
        if status == .noError || status == .lossOfPrecision {
            let absDiff = diff < .zero ? -diff : diff
            if absDiff < snapThreshold {
                return rounded
            }
        }

        return value
    }

    private static func decimalToRawString(_ value: Decimal) -> String {
        if value == .zero {
            return "0"
        }

        let magnitude = value < .zero ? -value : value
        if magnitude >= maxDisplayPlainValue || magnitude < minDisplayPlainValue {
            let exact = NSDecimalNumber(decimal: value).stringValue
            return exact == "-0" ? "0" : exact
        }

        let number = NSDecimalNumber(decimal: value)
        let formatter = NumberFormatter()
        formatter.locale = posixLocale
        formatter.numberStyle = .decimal
        formatter.usesGroupingSeparator = false
        formatter.maximumFractionDigits = 28
        formatter.minimumFractionDigits = 0
        formatter.maximumIntegerDigits = 38

        if let str = formatter.string(from: number) {
            return str == "-0" ? "0" : str
        }

        let fallback = number.stringValue
        return fallback == "-0" ? "0" : fallback
    }

    private static func formatNumber(_ value: Decimal) -> String {
        if value == .zero {
            return "0"
        }

        let magnitude = value < .zero ? -value : value
        if magnitude >= maxDisplayPlainValue || magnitude < minDisplayPlainValue {
            let sci = NumberFormatter()
            sci.locale = posixLocale
            sci.numberStyle = .scientific
            sci.positiveFormat = "0.#########E+0"
            sci.negativeFormat = "-0.#########E+0"
            sci.exponentSymbol = "E"
            if let formatted = sci.string(from: NSDecimalNumber(decimal: value)) {
                return formatted.replacingOccurrences(of: ".", with: ",")
            }
        }

        var intPart = Decimal()
        var magCopy = magnitude
        NSDecimalRound(&intPart, &magCopy, 0, .down)
        let intDigits = magnitude >= 1 ? NSDecimalNumber(decimal: intPart).stringValue.count : 1
        let maxFrac = max(0, min(10, 14 - intDigits))

        var valueCopy = value
        var rounded = Decimal()
        NSDecimalRound(&rounded, &valueCopy, maxFrac, .plain)
        if rounded == .zero {
            return "0"
        }

        return formatTypedInput(decimalToRawString(rounded))
    }

    private static func formatTypedInput(_ raw: String) -> String {
        guard !raw.isEmpty else { return "0" }

        let isNegative = raw.hasPrefix("-")
        let unsignedRaw = isNegative ? String(raw.dropFirst()) : raw

        let parts = unsignedRaw.split(separator: ".", maxSplits: 1, omittingEmptySubsequences: false)
        let intPart = String(parts[0])
        let fracPart: String? = parts.count > 1 ? String(parts[1]) : nil

        let formattedInt = addThousandsSeparators(intPart)
        var result = isNegative ? "-" : ""
        result += formattedInt
        if let frac = fracPart {
            result += "," + frac
        }
        return result
    }

    private static func addThousandsSeparators(_ digits: String) -> String {
        guard digits.count > 3 else { return digits }
        let chars = Array(digits)
        var out = ""
        out.reserveCapacity(chars.count + chars.count / 3)
        let remainder = chars.count % 3
        if remainder > 0 {
            out.append(contentsOf: chars[0..<remainder])
            out.append(".")
        }
        var index = remainder
        while index < chars.count {
            if index > remainder {
                out.append(".")
            }
            out.append(contentsOf: chars[index..<min(index + 3, chars.count)])
            index += 3
        }
        return out
    }

    private static func countDigits(_ text: String) -> Int {
        text.filter { $0 >= "0" && $0 <= "9" }.count
    }
}
