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

    let allTabButton = makeButton Primary "All Contacts (0)" (Size(156, 36))
    allTabButton.Margin <- Padding(0, 0, 8, 0)
    leftTabs.Controls.Add(allTabButton)

    let favTabButton = makeButton Secondary "Favorites (0)" (Size(144, 36))
    favTabButton.Margin <- Padding(0, 0, 8, 0)
    leftTabs.Controls.Add(favTabButton)

    let trashTabButton = makeButton Secondary "Trash (0)" (Size(124, 36))
    trashTabButton.Margin <- Padding(0, 0, 8, 0)
    leftTabs.Controls.Add(trashTabButton)

    let rightActions = new FlowLayoutPanel()
    rightActions.FlowDirection <- FlowDirection.RightToLeft
    rightActions.WrapContents <- false
    rightActions.AutoSize <- true
    rightActions.Top <- 4
    rightActions.BackColor <- Colors.background
    panel.Controls.Add(rightActions)
    pinRight panel rightActions

    let deleteOrEmptyButton = makeButton Danger "Delete All" (Size(172, 36))
    deleteOrEmptyButton.Margin <- Padding(0)
    deleteOrEmptyButton.Visible <- false
    rightActions.Controls.Add(deleteOrEmptyButton)

    let unfavoriteAllButton = makeButton Secondary "Unfavorite All" (Size(136, 36))
    unfavoriteAllButton.Margin <- Padding(0, 0, 8, 0)
    unfavoriteAllButton.Visible <- false
    rightActions.Controls.Add(unfavoriteAllButton)

    let mutable currentTab = AllTab

    allTabButton.Click.Add(fun _ -> onSelectTab AllTab)
    favTabButton.Click.Add(fun _ -> onSelectTab FavoritesTab)
    trashTabButton.Click.Add(fun _ -> onSelectTab TrashTab)
    unfavoriteAllButton.Click.Add(fun _ -> onUnfavoriteAll ())
    deleteOrEmptyButton.Click.Add(fun _ -> onDeleteAllOrEmpty ())

    let applyTabStyles () =
        applyButtonStyle (if currentTab = AllTab then Primary else Secondary) allTabButton
        applyButtonStyle (if currentTab = FavoritesTab then Primary else Secondary) favTabButton
        applyButtonStyle (if currentTab = TrashTab then Primary else Secondary) trashTabButton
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
            deleteOrEmptyButton.Text <- "Delete All"
            deleteOrEmptyButton.Visible <- allCount > 0
        | FavoritesTab ->
            deleteOrEmptyButton.Text <- "Delete All Favorites"
            deleteOrEmptyButton.Visible <- favCount > 0
        | TrashTab ->
            deleteOrEmptyButton.Text <- "Empty Trash"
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
