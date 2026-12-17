module Gui.Header

open System.Drawing
open System.Windows.Forms
open Gui.Theme
open Gui.Controls

type HeaderView = {
    Control: Control
    Render: int -> unit
}

let create () : HeaderView =
    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.Margin <- Padding(0, 0, 0, 12)

    let title = makeLabel Fonts.title Colors.darkText "Contact Manager"
    title.Location <- Point(0, 5)
    panel.Controls.Add(title)

    let subtitle = makeLabel Fonts.body Colors.mutedText ""
    subtitle.Location <- Point(2, 55)
    panel.Controls.Add(subtitle)

    let totalCard = makeCard Padding.Empty
    totalCard.Size <- Size(176, 64)
    totalCard.Top <- 12
    panel.Controls.Add(totalCard)
    pinRight panel totalCard

    let totalNumber = makeLabel Fonts.metric Colors.primary "00"
    totalNumber.Location <- Point(14, 12)
    totalCard.Controls.Add(totalNumber)

    let totalCaption = makeCaption "TOTAL CONTACTS"
    totalCaption.Location <- Point(62, 25)
    totalCard.Controls.Add(totalCaption)

    let render (totalCount: int) =
        let noun = if totalCount = 1 then "contact" else "contacts"
        subtitle.Text <- sprintf "Your contacts, all in one place  ·  %d total %s" totalCount noun
        totalNumber.Text <- sprintf "%02d" totalCount
        totalCaption.Left <- max 62 (totalNumber.Right + 10)

    render 0

    { Control = panel
      Render = render }
