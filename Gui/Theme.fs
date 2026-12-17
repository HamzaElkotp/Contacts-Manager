module Gui.Theme

open System.Drawing

module Colors =
    let background = Color.FromArgb(245, 248, 252)
    let surface = Color.White
    let primary = Color.FromArgb(37, 99, 235)
    let primarySoft = Color.FromArgb(219, 234, 254)
    let primaryTint = Color.FromArgb(239, 246, 255)
    let darkText = Color.FromArgb(31, 48, 74)
    let mutedText = Color.FromArgb(105, 121, 143)
    let border = Color.FromArgb(226, 232, 240)
    let headerSurface = Color.FromArgb(247, 249, 252)
    let alternateRow = Color.FromArgb(252, 253, 255)
    let danger = Color.FromArgb(220, 53, 69)
    let errorSurface = Color.FromArgb(254, 242, 242)
    let errorBorder = Color.FromArgb(254, 202, 202)
    let errorText = Color.FromArgb(185, 28, 28)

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
