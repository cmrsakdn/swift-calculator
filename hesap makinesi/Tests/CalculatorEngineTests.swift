import Foundation

@main
struct CalculatorEngineTests {
    static var passed = 0
    static var failed = 0

    static func expect(_ actual: String, _ expected: String, _ name: String) {
        if actual == expected {
            passed += 1
        } else {
            failed += 1
            print("FAIL [\(name)]: expected '\(expected)', got '\(actual)'")
        }
    }

    static func expectBool(_ actual: Bool, _ expected: Bool, _ name: String) {
        if actual == expected {
            passed += 1
        } else {
            failed += 1
            print("FAIL [\(name)]: expected '\(expected)', got '\(actual)'")
        }
    }

    static func typeNumber(_ engine: CalculatorEngine, _ str: String) {
        for ch in str {
            if ch == "." || ch == "," {
                engine.inputDecimalSeparator()
            } else {
                engine.inputDigit(ch)
            }
        }
    }

    static func main() {
        // 1. Basic addition & decimal precision (0.1 + 0.2 = 0.3)
        do {
            let e = CalculatorEngine()
            typeNumber(e, "0,1")
            e.inputOperator(.add)
            typeNumber(e, "0,2")
            e.evaluate()
            expect(e.displayText, "0,3", "0.1 + 0.2 precision")
            expect(e.expressionText, "0,1 + 0,2 =", "0.1 + 0.2 expression")
        }

        // 2. 1 / 3 * 3 = 1 precision snapping
        do {
            let e = CalculatorEngine()
            typeNumber(e, "1")
            e.inputOperator(.divide)
            typeNumber(e, "3")
            e.evaluate()
            expect(e.displayText, "0,3333333333", "1 / 3 display")
            e.inputOperator(.multiply)
            typeNumber(e, "3")
            e.evaluate()
            expect(e.displayText, "1", "1 / 3 * 3 = 1")
        }

        // 3. Chained operations (10 + 5 * 2 -> 30)
        do {
            let e = CalculatorEngine()
            typeNumber(e, "10")
            e.inputOperator(.add)
            typeNumber(e, "5")
            e.inputOperator(.multiply)
            expect(e.displayText, "15", "chained intermediate")
            expect(e.expressionText, "15 ×", "chained expression")
            typeNumber(e, "2")
            e.evaluate()
            expect(e.displayText, "30", "chained final")
        }

        // 4. Repeated equals (5 + 3 = 8, = 11, = 14)
        do {
            let e = CalculatorEngine()
            typeNumber(e, "5")
            e.inputOperator(.add)
            typeNumber(e, "3")
            e.evaluate()
            expect(e.displayText, "8", "repeat = step 1")
            e.evaluate()
            expect(e.displayText, "11", "repeat = step 2")
            e.evaluate()
            expect(e.displayText, "14", "repeat = step 3")
        }

        // 5. Operator switching before second operand
        do {
            let e = CalculatorEngine()
            typeNumber(e, "8")
            e.inputOperator(.add)
            expectBool(e.activeOperator == .add, true, "active operator add")
            e.inputOperator(.multiply)
            expectBool(e.activeOperator == .multiply, true, "switched active operator multiply")
            expect(e.expressionText, "8 ×", "switched expression")
            typeNumber(e, "4")
            expectBool(e.activeOperator == nil, true, "active operator clears on digit")
            e.evaluate()
            expect(e.displayText, "32", "switched result")
        }

        // 6. Division by zero and recovery
        do {
            let e = CalculatorEngine()
            typeNumber(e, "42")
            e.inputOperator(.divide)
            typeNumber(e, "0")
            e.evaluate()
            expectBool(e.hasError, true, "div by zero sets error")
            expect(e.displayText, "Sıfıra bölünemez", "div by zero text")
            e.inputDigit("7")
            expectBool(e.hasError, false, "recovery clears error")
            expect(e.displayText, "7", "recovery shows new digit")
        }

        // 7. Percentage: 200 + 10% = 220, 200 * 15% = 30, standalone 50% = 0,5
        do {
            let e = CalculatorEngine()
            typeNumber(e, "200")
            e.inputOperator(.add)
            typeNumber(e, "10")
            e.applyPercent()
            expect(e.displayText, "20", "200 + 10% intermediate")
            e.evaluate()
            expect(e.displayText, "220", "200 + 10% = 220")

            e.clearAll()
            typeNumber(e, "200")
            e.inputOperator(.multiply)
            typeNumber(e, "15")
            e.applyPercent()
            expect(e.displayText, "0,15", "200 * 15% intermediate")
            e.evaluate()
            expect(e.displayText, "30", "200 * 15% = 30")

            e.clearAll()
            typeNumber(e, "50")
            e.applyPercent()
            expect(e.displayText, "0,5", "50% standalone")
        }

        // 8. Sign toggle and backspace edge cases
        do {
            let e = CalculatorEngine()
            e.toggleSign()
            expect(e.displayText, "0", "toggle 0 stays 0")
            typeNumber(e, "1234,50")
            expect(e.displayText, "1.234,50", "typed thousands & trailing zero")
            e.toggleSign()
            expect(e.displayText, "-1.234,50", "toggle negative keeps typed format")
            e.backspace()
            expect(e.displayText, "-1.234,5", "backspace 1")
            e.backspace()
            expect(e.displayText, "-1.234,", "backspace 2 keeps comma")
            e.backspace()
            expect(e.displayText, "-1.234", "backspace 3")
            e.clearAll()
            typeNumber(e, "5")
            e.toggleSign()
            e.backspace()
            expect(e.displayText, "0", "backspace single negative digit -> 0")
        }

        // 9. Thousands formatting & large scientific notation
        do {
            let e = CalculatorEngine()
            typeNumber(e, "1000000")
            expect(e.displayText, "1.000.000", "million formatting")
            e.inputOperator(.multiply)
            typeNumber(e, "1000000000")
            e.evaluate()
            expect(e.displayText, "1E+15", "large scientific notation")
        }

        // 10. Copy & paste (both Turkish & US formats)
        do {
            let e = CalculatorEngine()
            expectBool(e.tryPaste("1.234,56"), true, "paste Turkish format")
            expect(e.displayText, "1.234,56", "pasted Turkish display")
            expect(e.copyableText, "1234,56", "copyable text clean")

            expectBool(e.tryPaste("-9,876.5"), true, "paste US format")
            expect(e.displayText, "-9.876,5", "pasted US display")

            expectBool(e.tryPaste("abc"), false, "reject invalid paste")
        }

        // 11. Overflow handling
        do {
            let e = CalculatorEngine()
            typeNumber(e, "999999999999999")
            for _ in 0..<20 {
                e.inputOperator(.multiply)
                if e.hasError { break }
                typeNumber(e, "999999999999999")
            }
            if !e.hasError {
                e.evaluate()
            }
            expectBool(e.hasError, true, "overflow triggers error")
            expect(e.displayText, "Taşma hatası", "overflow error text")
        }

        print("Tests complete: \(passed) passed, \(failed) failed.")
        if failed > 0 {
            exit(1)
        }
    }
}
