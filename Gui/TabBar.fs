module Gui.TabBar

open System.Drawing
open System.Windows.Forms
open Domain
open Gui.Theme
open Gui.Controls

type TabBarView = {
    Control: Control
    Render: ContactTab -> int -> int -> int -> unit
    ApplyTheme: unit -> unit
}

let create
    (onSelectTab: ContactTab -> unit)
    (onImport: unit -> unit)
    (onExport: unit -> unit)
    (onUnfavoriteAll: unit -> unit)
    (onDeleteAllOrEmpty: unit -> unit)
    : TabBarView =

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.Margin <- Padding(0, 0, 0, 10)
    panel.BackColor <- Colors.background

    let leftTabs = new FlowLayoutPanel()
    leftTabs.FlowDirection <- FlowDirection.LeftToRight
    leftTabs.WrapContents <- false
    leftTabs.AutoSize <- true
    leftTabs.Location <- Point(0, 4)
    leftTabs.BackColor <- Colors.background
    panel.Controls.Add(leftTabs)

    let allTabButton = makeButton Primary "All Contacts (0)" (Size(136, 36))
    allTabButton.Margin <- Padding(0, 0, 6, 0)
    leftTabs.Controls.Add(allTabButton)

    let favTabButton = makeButton Secondary "Favorites (0)" (Size(120, 36))
    favTabButton.Margin <- Padding(0, 0, 6, 0)
    leftTabs.Controls.Add(favTabButton)

    let trashTabButton = makeButton Secondary "Trash (0)" (Size(102, 36))
    trashTabButton.Margin <- Padding(0, 0, 6, 0)
    leftTabs.Controls.Add(trashTabButton)

    let rightActions = new FlowLayoutPanel()
    rightActions.FlowDirection <- FlowDirection.RightToLeft
    rightActions.WrapContents <- false
    rightActions.AutoSize <- true
    rightActions.Top <- 4
    rightActions.BackColor <- Colors.background
    panel.Controls.Add(rightActions)
    pinRight panel rightActions

    let deleteOrEmptyButton = makeButton Danger "Delete All" (Size(152, 36))
    deleteOrEmptyButton.Margin <- Padding(0)
    deleteOrEmptyButton.Visible <- false
    rightActions.Controls.Add(deleteOrEmptyButton)

    let unfavoriteAllButton = makeButton Secondary "Unfavorite All" (Size(116, 36))
    unfavoriteAllButton.Margin <- Padding(0, 0, 6, 0)
    unfavoriteAllButton.Visible <- false
    rightActions.Controls.Add(unfavoriteAllButton)

    let exportButton = makeButton Secondary "Export All" (Size(130, 36))
    exportButton.Margin <- Padding(0, 0, 6, 0)
    rightActions.Controls.Add(exportButton)

    let importButton = makeButton Secondary "Import JSON" (Size(130, 36))
    importButton.Margin <- Padding(0, 0, 6, 0)
    rightActions.Controls.Add(importButton)

    let mutable currentTab = AllTab

    allTabButton.Click.Add(fun _ -> onSelectTab AllTab)
    favTabButton.Click.Add(fun _ -> onSelectTab FavoritesTab)
    trashTabButton.Click.Add(fun _ -> onSelectTab TrashTab)
    importButton.Click.Add(fun _ -> onImport ())
    exportButton.Click.Add(fun _ -> onExport ())
    unfavoriteAllButton.Click.Add(fun _ -> onUnfavoriteAll ())
    deleteOrEmptyButton.Click.Add(fun _ -> onDeleteAllOrEmpty ())

    let applyTabStyles () =
        applyButtonStyle (if currentTab = AllTab then Primary else Secondary) allTabButton
        applyButtonStyle (if currentTab = FavoritesTab then Primary else Secondary) favTabButton
        applyButtonStyle (if currentTab = TrashTab then Primary else Secondary) trashTabButton
        applyButtonStyle Secondary importButton
        applyButtonStyle Secondary exportButton
        applyButtonStyle Secondary unfavoriteAllButton
        applyButtonStyle Danger deleteOrEmptyButton

    let render (activeTab: ContactTab) (allCount: int) (favCount: int) (trashCount: int) =
        currentTab <- activeTab
        allTabButton.Text <- sprintf "All Contacts (%d)" allCount
        favTabButton.Text <- sprintf "Favorites (%d)" favCount
        trashTabButton.Text <- sprintf "Trash (%d)" trashCount
        unfavoriteAllButton.Visible <- (activeTab = FavoritesTab && favCount > 0)

        match activeTab with
        | AllTab ->
            importButton.Text <- "Import JSON"
            importButton.Width <- 112
            importButton.Visible <- true
            exportButton.Text <- "Export All"
            exportButton.Width <- 102
            exportButton.Enabled <- allCount > 0
            deleteOrEmptyButton.Text <- "Delete All"
            deleteOrEmptyButton.Width <- 98
            deleteOrEmptyButton.Visible <- allCount > 0
        | FavoritesTab ->
            importButton.Text <- "Import Favorites"
            importButton.Width <- 132
            importButton.Visible <- true
            exportButton.Text <- "Export Favorites"
            exportButton.Width <- 130
            exportButton.Enabled <- favCount > 0
            deleteOrEmptyButton.Text <- "Delete All Favorites"
            deleteOrEmptyButton.Width <- 152
            deleteOrEmptyButton.Visible <- favCount > 0
        | TrashTab ->
            importButton.Visible <- false
            exportButton.Text <- "Export Trash"
            exportButton.Width <- 114
            exportButton.Enabled <- trashCount > 0
            deleteOrEmptyButton.Text <- "Empty Trash"
            deleteOrEmptyButton.Width <- 112
            deleteOrEmptyButton.Visible <- trashCount > 0

        applyTabStyles ()

    let applyTheme () =
        panel.BackColor <- Colors.background
        leftTabs.BackColor <- Colors.background
        rightActions.BackColor <- Colors.background
        applyTabStyles ()

    render AllTab 0 0 0

    { Control = panel
      Render = render
      ApplyTheme = applyTheme }
