module Gui.Theme

open System
open System.Drawing
open System.IO
open System.Runtime.InteropServices
open System.Text.Json
open System.Windows.Forms
open Microsoft.Win32

type ThemeMode =
    | System
    | Light
    | Dark

type Palette = {
    Background: Color
    Surface: Color
    InputSurface: Color
    Primary: Color
    PrimarySoft: Color
    PrimaryTint: Color
    DarkText: Color
    MutedText: Color
    Border: Color
    HeaderSurface: Color
    AlternateRow: Color
    Danger: Color
    ErrorSurface: Color
    ErrorBorder: Color
    ErrorText: Color
    IsDark: bool
}

let lightPalette : Palette = {
    Background = Color.FromArgb(245, 248, 252)
    Surface = Color.White
    InputSurface = Color.White
    Primary = Color.FromArgb(37, 99, 235)
    PrimarySoft = Color.FromArgb(219, 234, 254)
    PrimaryTint = Color.FromArgb(239, 246, 255)
    DarkText = Color.FromArgb(31, 48, 74)
    MutedText = Color.FromArgb(105, 121, 143)
    Border = Color.FromArgb(226, 232, 240)
    HeaderSurface = Color.FromArgb(247, 249, 252)
    AlternateRow = Color.FromArgb(252, 253, 255)
    Danger = Color.FromArgb(220, 53, 69)
    ErrorSurface = Color.FromArgb(254, 242, 242)
    ErrorBorder = Color.FromArgb(254, 202, 202)
    ErrorText = Color.FromArgb(185, 28, 28)
    IsDark = false
}

let darkPalette : Palette = {
    Background = Color.FromArgb(15, 23, 42)
    Surface = Color.FromArgb(30, 41, 59)
    InputSurface = Color.FromArgb(23, 33, 49)
    Primary = Color.FromArgb(59, 130, 246)
    PrimarySoft = Color.FromArgb(30, 58, 138)
    PrimaryTint = Color.FromArgb(30, 49, 82)
    DarkText = Color.FromArgb(241, 245, 249)
    MutedText = Color.FromArgb(148, 163, 184)
    Border = Color.FromArgb(51, 65, 85)
    HeaderSurface = Color.FromArgb(24, 34, 50)
    AlternateRow = Color.FromArgb(26, 36, 54)
    Danger = Color.FromArgb(220, 53, 69)
    ErrorSurface = Color.FromArgb(69, 10, 10)
    ErrorBorder = Color.FromArgb(153, 27, 27)
    ErrorText = Color.FromArgb(254, 202, 202)
    IsDark = true
}

let detectSystemIsDark () : bool =
    try
        match Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) with
        | :? int as value -> value = 0
        | _ -> false
    with _ ->
        false

let resolvePalette (mode: ThemeMode) : Palette =
    match mode with
    | Light -> lightPalette
    | Dark -> darkPalette
    | System -> if detectSystemIsDark () then darkPalette else lightPalette

let mutable private activeMode = System
let mutable private activePalette = resolvePalette activeMode

let currentMode () : ThemeMode = activeMode
let currentPalette () : Palette = activePalette

let refreshSystemPalette () : unit =
    activePalette <- resolvePalette activeMode

let setMode (mode: ThemeMode) : unit =
    activeMode <- mode
    activePalette <- resolvePalette mode

let nextMode (mode: ThemeMode) : ThemeMode =
    match mode with
    | System -> Light
    | Light -> Dark
    | Dark -> System

let modeLabel (mode: ThemeMode) : string =
    match mode with
    | System -> "System"
    | Light -> "Light"
    | Dark -> "Dark"

let parseMode (text: string) : ThemeMode =
    if isNull text then System
    else
        match text.Trim().ToLowerInvariant() with
        | "light" -> Light
        | "dark" -> Dark
        | _ -> System

let defaultSettingsPath : string =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ContactsManager",
        "settings.json")

let loadModeFrom (filePath: string) : ThemeMode =
    try
        if File.Exists(filePath) then
            use doc = JsonDocument.Parse(File.ReadAllText(filePath))
            let mutable prop = Unchecked.defaultof<JsonElement>
            if doc.RootElement.ValueKind = JsonValueKind.Object && doc.RootElement.TryGetProperty("theme", &prop) then
                parseMode (prop.GetString())
            else
                System
        else
            System
    with _ ->
        System

let saveModeTo (filePath: string) (mode: ThemeMode) : unit =
    try
        let fullPath = Path.GetFullPath(filePath)
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)) |> ignore
        let tmp = fullPath + ".tmp"
        let json = JsonSerializer.Serialize({| theme = modeLabel mode |}, JsonSerializerOptions(WriteIndented = true))
        File.WriteAllText(tmp, json)
        File.Move(tmp, fullPath, true)
    with _ ->
        ()

let loadSavedMode () : unit =
    loadModeFrom defaultSettingsPath |> setMode

let saveCurrentMode () : unit =
    saveModeTo defaultSettingsPath activeMode

module private NativeTitleBar =
    [<DllImport("dwmapi.dll")>]
    extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, int& attrValue, int attrSize)

let applyWindowTheme (form: Form) : unit =
    let apply () =
        try
            let mutable darkFlag = if activePalette.IsDark then 1 else 0
            NativeTitleBar.DwmSetWindowAttribute(form.Handle, 20, &darkFlag, sizeof<int>) |> ignore
        with _ -> ()

    if form.IsHandleCreated then apply ()
    else form.HandleCreated.Add(fun _ -> apply ())

type Colors private () =
    static member background = activePalette.Background
    static member surface = activePalette.Surface
    static member inputSurface = activePalette.InputSurface
    static member primary = activePalette.Primary
    static member primarySoft = activePalette.PrimarySoft
    static member primaryTint = activePalette.PrimaryTint
    static member darkText = activePalette.DarkText
    static member mutedText = activePalette.MutedText
    static member border = activePalette.Border
    static member headerSurface = activePalette.HeaderSurface
    static member alternateRow = activePalette.AlternateRow
    static member danger = activePalette.Danger
    static member errorSurface = activePalette.ErrorSurface
    static member errorBorder = activePalette.ErrorBorder
    static member errorText = activePalette.ErrorText
    static member isDark = activePalette.IsDark

module Fonts =
    let private mk (size: float32) (style: FontStyle) = new Font("Segoe UI", size, style)

    let title = mk 24.0F FontStyle.Bold
    let avatar = mk 23.0F FontStyle.Bold
    let heading = mk 21.0F FontStyle.Bold
    let metric = mk 20.0F FontStyle.Bold
    let detailValue = mk 11.0F FontStyle.Regular
    let body = mk 10.0F FontStyle.Regular
    let small = mk 9.0F FontStyle.Regular
    let boldSmall = mk 9.0F FontStyle.Bold
    let caption = mk 8.0F FontStyle.Bold

    let disposeAll () =
        for font in [ title; avatar; heading; metric; detailValue; body; small; boldSmall; caption ] do
            font.Dispose()
