import AppKit
import SwiftUI

enum CalcKeyID: Hashable {
    case digit(Character)
    case op(CalculatorOperator)
    case decimal
    case equals
    case clear
    case backspace
    case percent
    case toggleSign
}

@MainActor
final class CalculatorViewModel: ObservableObject {
    @Published private(set) var displayText: String = "0"
    @Published private(set) var expressionText: String = ""
    @Published private(set) var hasError: Bool = false
    @Published private(set) var activeOperator: CalculatorOperator?
    @Published private(set) var flashingKey: CalcKeyID?
    @Published var hoveredKey: CalcKeyID?
    @Published private(set) var showCopiedBadge: Bool = false

    private let engine = CalculatorEngine()
    private var flashTask: Task<Void, Never>?
    private var copyToastTask: Task<Void, Never>?

    init() {
        sync()
    }

    func pressDigit(_ digit: Character, flash: Bool = false) {
        if flash { triggerFlash(.digit(digit)) }
        engine.inputDigit(digit)
        sync()
    }

    func pressOperator(_ op: CalculatorOperator, flash: Bool = false) {
        if flash { triggerFlash(.op(op)) }
        engine.inputOperator(op)
        sync()
    }

    func pressDecimal(flash: Bool = false) {
        if flash { triggerFlash(.decimal) }
        engine.inputDecimalSeparator()
        sync()
    }

    func pressEquals(flash: Bool = false) {
        if flash { triggerFlash(.equals) }
        engine.evaluate()
        sync()
    }

    func pressClear(flash: Bool = false) {
        if flash { triggerFlash(.clear) }
        engine.clearAll()
        sync()
    }

    func pressClearEntry(flash: Bool = false) {
        if flash { triggerFlash(.clear) }
        engine.clearEntry()
        sync()
    }

    func pressBackspace(flash: Bool = false) {
        if flash { triggerFlash(.backspace) }
        engine.backspace()
        sync()
    }

    func pressPercent(flash: Bool = false) {
        if flash { triggerFlash(.percent) }
        engine.applyPercent()
        sync()
    }

    func pressToggleSign(flash: Bool = false) {
        if flash { triggerFlash(.toggleSign) }
        engine.toggleSign()
        sync()
    }

    func copyResult() {
        let text = engine.copyableText
        guard !text.isEmpty else { return }

        let pb = NSPasteboard.general
        pb.clearContents()
        pb.setString(text, forType: .string)

        copyToastTask?.cancel()
        withAnimation(.easeOut(duration: 0.16)) {
            showCopiedBadge = true
        }
        copyToastTask = Task {
            try? await Task.sleep(for: .seconds(1.2))
            guard !Task.isCancelled else { return }
            withAnimation(.easeIn(duration: 0.2)) {
                showCopiedBadge = false
            }
        }
    }

    func pasteNumber() {
        let text = NSPasteboard.general.string(forType: .string)
        if engine.tryPaste(text) {
            sync()
        }
    }

    private func triggerFlash(_ key: CalcKeyID) {
        flashTask?.cancel()
        flashingKey = key
        flashTask = Task {
            try? await Task.sleep(for: .milliseconds(105))
            guard !Task.isCancelled else { return }
            flashingKey = nil
        }
    }

    private func sync() {
        displayText = engine.displayText
        expressionText = engine.expressionText
        hasError = engine.hasError
        activeOperator = engine.activeOperator
    }
}

enum ButtonStyleKind {
    case digit
    case utility
    case clear
    case op
    case equals
}

struct CalculatorButtonStyle: ButtonStyle {
    let kind: ButtonStyleKind
    let isHovered: Bool
    let isActive: Bool
    let isFlashing: Bool

    func makeBody(configuration: Configuration) -> some View {
        let engaged = configuration.isPressed || isFlashing
        configuration.label
            .foregroundStyle(foregroundColor)
            .frame(maxWidth: .infinity, minHeight: 58, maxHeight: 58)
            .background(
                RoundedRectangle(cornerRadius: 16, style: .continuous)
                    .fill(backgroundStyle(engaged: engaged))
                    .overlay(
                        RoundedRectangle(cornerRadius: 16, style: .continuous)
                            .strokeBorder(borderColor, lineWidth: 1)
                    )
                    .shadow(color: shadowColor, radius: kind == .equals ? 10 : 4, x: 0, y: 3)
            )
            .scaleEffect(engaged ? 0.94 : 1.0)
            .animation(.spring(response: 0.18, dampingFraction: 0.72), value: engaged)
            .animation(.easeOut(duration: 0.12), value: isHovered)
            .animation(.easeOut(duration: 0.14), value: isActive)
    }

    private func backgroundStyle(engaged: Bool) -> AnyShapeStyle {
        if kind == .equals {
            if engaged {
                return AnyShapeStyle(Color(red: 0.31, green: 0.27, blue: 0.89))
            }
            let top = isHovered
                ? Color(red: 0.48, green: 0.49, blue: 0.98)
                : Color(red: 0.40, green: 0.41, blue: 0.95)
            let bottom = isHovered
                ? Color(red: 0.36, green: 0.33, blue: 0.92)
                : Color(red: 0.31, green: 0.27, blue: 0.88)
            return AnyShapeStyle(
                LinearGradient(colors: [top, bottom], startPoint: .topLeading, endPoint: .bottomTrailing)
            )
        }

        if kind == .op && isActive {
            let color = engaged
                ? Color(red: 0.28, green: 0.25, blue: 0.82)
                : (isHovered ? Color(red: 0.38, green: 0.35, blue: 0.95) : Color(red: 0.31, green: 0.27, blue: 0.90))
            return AnyShapeStyle(color)
        }

        switch kind {
        case .digit:
            if engaged { return AnyShapeStyle(Color(red: 0.10, green: 0.11, blue: 0.15)) }
            return AnyShapeStyle(isHovered ? Color(red: 0.18, green: 0.20, blue: 0.27) : Color(red: 0.13, green: 0.15, blue: 0.20))
        case .utility:
            if engaged { return AnyShapeStyle(Color(red: 0.13, green: 0.15, blue: 0.21)) }
            return AnyShapeStyle(isHovered ? Color(red: 0.22, green: 0.25, blue: 0.34) : Color(red: 0.17, green: 0.19, blue: 0.26))
        case .clear:
            if engaged { return AnyShapeStyle(Color(red: 0.19, green: 0.11, blue: 0.13)) }
            return AnyShapeStyle(isHovered ? Color(red: 0.31, green: 0.17, blue: 0.21) : Color(red: 0.24, green: 0.13, blue: 0.16))
        case .op:
            if engaged { return AnyShapeStyle(Color(red: 0.12, green: 0.14, blue: 0.24)) }
            return AnyShapeStyle(isHovered ? Color(red: 0.20, green: 0.23, blue: 0.38) : Color(red: 0.15, green: 0.18, blue: 0.29))
        case .equals:
            return AnyShapeStyle(Color.indigo)
        }
    }

    private var borderColor: Color {
        if kind == .equals || (kind == .op && isActive) {
            return Color.white.opacity(0.24)
        }
        if kind == .clear {
            return Color(red: 0.97, green: 0.44, blue: 0.44).opacity(0.22)
        }
        if kind == .op {
            return Color(red: 0.51, green: 0.55, blue: 0.97).opacity(0.22)
        }
        return Color.white.opacity(isHovered ? 0.12 : 0.06)
    }

    private var foregroundColor: Color {
        if kind == .equals || (kind == .op && isActive) {
            return .white
        }
        switch kind {
        case .digit:
            return Color(red: 0.97, green: 0.98, blue: 0.99)
        case .utility:
            return Color(red: 0.80, green: 0.84, blue: 0.89)
        case .clear:
            return Color(red: 0.99, green: 0.65, blue: 0.65)
        case .op:
            return Color(red: 0.65, green: 0.71, blue: 0.99)
        case .equals:
            return .white
        }
    }

    private var shadowColor: Color {
        if kind == .equals {
            return Color(red: 0.39, green: 0.40, blue: 0.95).opacity(0.35)
        }
        if kind == .op && isActive {
            return Color(red: 0.31, green: 0.27, blue: 0.90).opacity(0.35)
        }
        return Color.black.opacity(0.22)
    }
}

struct CalculatorButtonView: View {
    let title: String
    let systemImage: String?
    let kind: ButtonStyleKind
    let isHovered: Bool
    let isActive: Bool
    let isFlashing: Bool
    let onHoverChange: (Bool) -> Void
    let action: () -> Void

    init(
        _ title: String,
        systemImage: String? = nil,
        kind: ButtonStyleKind,
        isHovered: Bool = false,
        isActive: Bool = false,
        isFlashing: Bool = false,
        onHoverChange: @escaping (Bool) -> Void,
        action: @escaping () -> Void
    ) {
        self.title = title
        self.systemImage = systemImage
        self.kind = kind
        self.isHovered = isHovered
        self.isActive = isActive
        self.isFlashing = isFlashing
        self.onHoverChange = onHoverChange
        self.action = action
    }

    var body: some View {
        Button(action: action) {
            Group {
                if let sf = systemImage {
                    Image(systemName: sf)
                        .font(.system(size: 19, weight: .medium))
                } else {
                    Text(title)
                        .font(.system(size: fontSize, weight: fontWeight, design: .rounded))
                }
            }
        }
        .buttonStyle(
            CalculatorButtonStyle(
                kind: kind,
                isHovered: isHovered,
                isActive: isActive,
                isFlashing: isFlashing
            )
        )
        .onHover(perform: onHoverChange)
    }

    private var fontSize: CGFloat {
        switch kind {
        case .equals: return 25
        case .op: return 24
        case .clear, .utility: return 20
        case .digit: return 22
        }
    }

    private var fontWeight: Font.Weight {
        switch kind {
        case .equals, .op: return .semibold
        case .clear, .utility: return .medium
        case .digit: return .medium
        }
    }
}

struct CalculatorView: View {
    @ObservedObject var viewModel: CalculatorViewModel

    private let columns = Array(repeating: GridItem(.flexible(), spacing: 10), count: 4)

    var body: some View {
        ZStack {
            LinearGradient(
                colors: [
                    Color(red: 0.075, green: 0.082, blue: 0.110),
                    Color(red: 0.055, green: 0.060, blue: 0.082)
                ],
                startPoint: .top,
                endPoint: .bottom
            )
            .ignoresSafeArea()

            VStack(spacing: 14) {
                // Header title aligned with macOS traffic lights
                Text("Hesap Makinesi")
                    .font(.system(size: 12, weight: .medium, design: .rounded))
                    .foregroundStyle(Color.white.opacity(0.42))
                    .padding(.top, 2)

                // Display Card
                displayCard

                // 5x4 Button Grid
                LazyVGrid(columns: columns, spacing: 10) {
                    // Row 1
                    keyButton("C", id: .clear, kind: .clear) { viewModel.pressClear() }
                    keyButton("", systemImage: "delete.left", id: .backspace, kind: .utility) { viewModel.pressBackspace() }
                    keyButton("%", id: .percent, kind: .utility) { viewModel.pressPercent() }
                    opButton(.divide)

                    // Row 2
                    digitButton("7")
                    digitButton("8")
                    digitButton("9")
                    opButton(.multiply)

                    // Row 3
                    digitButton("4")
                    digitButton("5")
                    digitButton("6")
                    opButton(.subtract)

                    // Row 4
                    digitButton("1")
                    digitButton("2")
                    digitButton("3")
                    opButton(.add)

                    // Row 5
                    keyButton("±", id: .toggleSign, kind: .digit) { viewModel.pressToggleSign() }
                    digitButton("0")
                    keyButton(",", id: .decimal, kind: .digit) { viewModel.pressDecimal() }
                    keyButton("=", id: .equals, kind: .equals) { viewModel.pressEquals() }
                }
            }
            .padding(.horizontal, 16)
            .padding(.top, 8)
            .padding(.bottom, 16)
        }
        .frame(width: 332, height: 500)
        .preferredColorScheme(.dark)
    }

    private var displayCard: some View {
        VStack(alignment: .trailing, spacing: 6) {
            HStack(spacing: 8) {
                if viewModel.showCopiedBadge {
                    Text("Kopyalandı")
                        .font(.system(size: 10.5, weight: .semibold, design: .rounded))
                        .foregroundStyle(Color(red: 0.65, green: 0.71, blue: 0.99))
                        .padding(.horizontal, 8)
                        .padding(.vertical, 3)
                        .background(
                            Capsule()
                                .fill(Color(red: 0.31, green: 0.27, blue: 0.90).opacity(0.28))
                        )
                        .transition(.opacity.combined(with: .scale(scale: 0.9)))
                }

                Spacer(minLength: 4)

                Text(viewModel.expressionText.isEmpty ? " " : viewModel.expressionText)
                    .font(.system(size: 13.5, weight: .regular, design: .rounded).monospacedDigit())
                    .foregroundStyle(Color(red: 0.55, green: 0.59, blue: 0.67))
                    .lineLimit(1)
                    .truncationMode(.head)
            }

            Spacer(minLength: 4)

            Text(viewModel.displayText)
                .font(.system(size: 40, weight: .semibold, design: .rounded).monospacedDigit())
                .foregroundStyle(
                    viewModel.hasError
                        ? Color(red: 0.97, green: 0.44, blue: 0.44)
                        : Color(red: 0.97, green: 0.98, blue: 0.99)
                )
                .lineLimit(1)
                .minimumScaleFactor(0.42)
                .frame(maxWidth: .infinity, alignment: .trailing)
                .contentTransition(.numericText())
                .animation(.easeOut(duration: 0.08), value: viewModel.displayText)
        }
        .padding(.horizontal, 18)
        .padding(.vertical, 14)
        .frame(height: 112)
        .background(
            RoundedRectangle(cornerRadius: 20, style: .continuous)
                .fill(Color(red: 0.105, green: 0.118, blue: 0.155))
                .overlay(
                    RoundedRectangle(cornerRadius: 20, style: .continuous)
                        .strokeBorder(Color.white.opacity(0.08), lineWidth: 1)
                )
                .shadow(color: Color.black.opacity(0.32), radius: 10, x: 0, y: 4)
        )
        .contentShape(RoundedRectangle(cornerRadius: 20, style: .continuous))
        .onTapGesture {
            viewModel.copyResult()
        }
        .help("Sonucu kopyalamak için tıklayın (⌘C)")
    }

    private func keyButton(
        _ title: String,
        systemImage: String? = nil,
        id: CalcKeyID,
        kind: ButtonStyleKind,
        isActive: Bool = false,
        action: @escaping () -> Void
    ) -> some View {
        CalculatorButtonView(
            title,
            systemImage: systemImage,
            kind: kind,
            isHovered: viewModel.hoveredKey == id,
            isActive: isActive,
            isFlashing: viewModel.flashingKey == id,
            onHoverChange: { hovering in
                if hovering {
                    viewModel.hoveredKey = id
                } else if viewModel.hoveredKey == id {
                    viewModel.hoveredKey = nil
                }
            },
            action: action
        )
    }

    private func digitButton(_ digit: Character) -> some View {
        keyButton(String(digit), id: .digit(digit), kind: .digit) {
            viewModel.pressDigit(digit)
        }
    }

    private func opButton(_ op: CalculatorOperator) -> some View {
        keyButton(
            op.symbol,
            id: .op(op),
            kind: .op,
            isActive: viewModel.activeOperator == op
        ) {
            viewModel.pressOperator(op)
        }
    }
}

@MainActor
final class AppDelegate: NSObject, NSApplicationDelegate {
    private var window: NSWindow?
    private let viewModel = CalculatorViewModel()
    private var keyMonitor: Any?

    func applicationDidFinishLaunching(_ notification: Notification) {
        NSApp.setActivationPolicy(.regular)
        setupMainMenu()
        setupWindow()
        setupKeyboardMonitor()
        NSApp.activate(ignoringOtherApps: true)
    }

    func applicationShouldTerminateAfterLastWindowClosed(_ sender: NSApplication) -> Bool {
        true
    }

    func applicationWillTerminate(_ notification: Notification) {
        if let monitor = keyMonitor {
            NSEvent.removeMonitor(monitor)
            keyMonitor = nil
        }
    }

    private func setupWindow() {
        let contentView = CalculatorView(viewModel: viewModel)
        let hostingView = NSHostingView(rootView: contentView)

        let window = NSWindow(
            contentRect: NSRect(x: 0, y: 0, width: 332, height: 500),
            styleMask: [.titled, .closable, .miniaturizable, .fullSizeContentView],
            backing: .buffered,
            defer: false
        )

        window.title = "Hesap Makinesi"
        window.titleVisibility = .hidden
        window.titlebarAppearsTransparent = true
        window.isMovableByWindowBackground = true
        window.backgroundColor = NSColor(red: 0.075, green: 0.082, blue: 0.110, alpha: 1.0)
        window.appearance = NSAppearance(named: .darkAqua)
        window.contentView = hostingView
        window.center()
        window.makeKeyAndOrderFront(nil)
        self.window = window
    }

    private func setupMainMenu() {
        let mainMenu = NSMenu()

        // App menu
        let appMenuItem = NSMenuItem()
        let appMenu = NSMenu(title: "Hesap Makinesi")
        appMenu.addItem(
            withTitle: "Hesap Makinesi'nden Çık",
            action: #selector(NSApplication.terminate(_:)),
            keyEquivalent: "q"
        )
        appMenuItem.submenu = appMenu
        mainMenu.addItem(appMenuItem)

        // Edit menu
        let editMenuItem = NSMenuItem()
        let editMenu = NSMenu(title: "Düzen")
        let copyItem = NSMenuItem(title: "Kopyala", action: #selector(handleCopy), keyEquivalent: "c")
        copyItem.target = self
        let pasteItem = NSMenuItem(title: "Yapıştır", action: #selector(handlePaste), keyEquivalent: "v")
        pasteItem.target = self
        editMenu.addItem(copyItem)
        editMenu.addItem(pasteItem)
        editMenuItem.submenu = editMenu
        mainMenu.addItem(editMenuItem)

        NSApp.mainMenu = mainMenu
    }

    @objc private func handleCopy() {
        viewModel.copyResult()
    }

    @objc private func handlePaste() {
        viewModel.pasteNumber()
    }

    private func setupKeyboardMonitor() {
        keyMonitor = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { [weak self] event in
            guard let self else { return event }
            let flags = event.modifierFlags.intersection(.deviceIndependentFlagsMask)

            // Let standard Command shortcuts (⌘Q, ⌘W, ⌘C, ⌘V, etc.) work natively
            if flags.contains(.command) || flags.contains(.control) {
                return event
            }

            switch event.keyCode {
            case 36, 76: // Return / NumPad Enter
                self.viewModel.pressEquals(flash: true)
                return nil
            case 51: // Backspace / Delete
                self.viewModel.pressBackspace(flash: true)
                return nil
            case 53: // Escape
                self.viewModel.pressClear(flash: true)
                return nil
            case 117: // Forward Delete
                self.viewModel.pressClearEntry(flash: true)
                return nil
            default:
                break
            }

            guard let chars = event.characters, let ch = chars.first else {
                return event
            }

            if ch >= "0" && ch <= "9" {
                self.viewModel.pressDigit(ch, flash: true)
                return nil
            }

            switch ch {
            case "+":
                self.viewModel.pressOperator(.add, flash: true)
                return nil
            case "-", "−":
                self.viewModel.pressOperator(.subtract, flash: true)
                return nil
            case "*", "×", "x", "X":
                self.viewModel.pressOperator(.multiply, flash: true)
                return nil
            case "/", "÷":
                self.viewModel.pressOperator(.divide, flash: true)
                return nil
            case ",", ".":
                self.viewModel.pressDecimal(flash: true)
                return nil
            case "%":
                self.viewModel.pressPercent(flash: true)
                return nil
            case "=":
                self.viewModel.pressEquals(flash: true)
                return nil
            default:
                return event
            }
        }
    }
}

@main
struct HesapMakinesiEntry {
    static func main() {
        let app = NSApplication.shared
        let delegate = AppDelegate()
        app.delegate = delegate
        app.run()
    }
}
