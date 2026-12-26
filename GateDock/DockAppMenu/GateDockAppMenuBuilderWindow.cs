using Gate.Dock.DockApp;
using Gate.Dock.DockDocu;
using Gate.Dock.DockSkin;
using Gate.Dock.DockTab;
using Gate.Dock.DockWidget;
using Gate.Tools;
using Gate.Tools.Extensions;
using Gate.ToolsView.MenuCommand;
using System.Diagnostics;
using static Gate.ToolsView.MenuCommand.CmdMenu;

namespace Gate.Dock.DockAppMenu
{
   public class GateDockAppMenuBuilderWindow : GateDockAppMenuBuilder
   {
      public const string MENU_ID = "Menu.Window";

      public const string CMD_SKIN_MANAGER = "Cmd.Window.SkinManager";
      public const string CMD_SWITCH_TO_NEXT = "Cmd.Window.SwitchToNextDoc";
      public const string CMD_SWITCH_TO_PREV = "Cmd.Window.SwitchToPrevDoc";
      public const string CMD_IS_CTRL_TAB_FOR_WIDGET_ALSO = "Cmd.Window.EnableCtrlTabForSwitchWidget";
      public const string CMD_CLOSE_ALL_TABS = "Cmd.Window.CloseAllTabs";
      public const string CMD_FILE_PATH_TO_CLIP = "Cmd.Window.FilePathToClip";
      public const string CMD_FILE_DIR_TO_CLIP = "Cmd.Window.FileDirToClip";
      public const string CMD_FILE_NAME_TO_CLIP = "Cmd.Window.FileNameToClip";
      public const string CMD_CLOSE_ALL_BUT_THIS = "Cmd.Window.CloseAllButThis";
      public const string CMD_OPEN_CONTAINING_FOLDER = "Cmd.Window.OpenContainingFolder";
      private readonly InnerSwitchHelper mySwitchHelper;
      private GateDockSkinSelectorForm? mySkinManagerFrm = null;

      /// <summary>
      /// 
      /// </summary>
      /// <param name="app"></param>
      public GateDockAppMenuBuilderWindow(GateDockApp app) : base(app, MENU_ID, "&Window") =>
         mySwitchHelper = new InnerSwitchHelper(app);

      /// <summary>
      /// Helper for Ctrl+Tab Ctrl+Shift+Tab
      /// </summary>
      private class InnerSwitchHelper
      {
         /// <summary>
         /// Handle switch (Ctrl+Tab / Ctrl+Shift+Tab) from documents e, if enabled, widget.
         /// </summary>
         /// <param name="app">App containing main form and widgets.</param>
         public InnerSwitchHelper(GateDockApp app)
         {
            App = app;
            MainForm = app.MainForm;
         }

         public GateDockApp App { get; }

         public GateDockMainForm MainForm { get; }

         public bool IsForWidget => App.StateContainer.Params.IsCtrlTabForWidgetAlso.Value;

         public Control? SelectedDoc => MainForm.PpTabPageCurrent ?? MainForm.PpTabPagesAll.LastOrDefault();

         public int IndexOfSelectedDoc => SelectedDoc != null ? MainForm.PpTabPagesAll.ToList().IndexOf(SelectedDoc) : -1;

         /// <summary>
         /// All visible widget, first by not floating, then down,right,up,left, then index inside same group 
         /// </summary>
         public GateDockWidgetCtrl[] WidgetOrdered => App.AppWidgets
                  .Where(w => w.PpDockState != GateDockWidgetStateFlags.invisible)
                  .Select(w =>
                  {
                     return new
                     {
                        Widget = w,
                        IsFloating = w.PpDockState.HasFlag(GateDockWidgetStateFlags.floating),
                        Side = SideOf(w),
                        PosInGroup = myGetPosition(w)
                     };
                  })
                  .OrderBy(x => x.IsFloating)
                  .ThenBy(x => x.Side)
                  .ThenBy(x => x.PosInGroup)
                  .Select(x => x.Widget)
                  .ToArray();

         private int myGetPosition(GateDockWidgetCtrl widget) =>
            widget.PpWidgetGroup == null ?
               0 : widget.PpWidgetGroup.PpWidgets.ToList().IndexOf(widget);

         private Side SideOf(GateDockWidgetCtrl wdg)
         {
            var flg = wdg.PpDockState & (
               GateDockWidgetStateFlags.up |
               GateDockWidgetStateFlags.down |
               GateDockWidgetStateFlags.left |
               GateDockWidgetStateFlags.right);

            switch (flg)
            {
               case GateDockWidgetStateFlags.left: return Side.Left;
               case GateDockWidgetStateFlags.right: return Side.Right;
               case GateDockWidgetStateFlags.up: return Side.Up;
               case GateDockWidgetStateFlags.down: return Side.Down;
               default: throw new Crash();
            }
         }

         public void SwitchNext() => Switch(+1);

         public void SwitchPrev() => Switch(-1);

         /// <summary>
         /// Position according required ordered
         /// </summary>
         private enum Side { Down, Right, Up, Left }

         private void Switch(int step)
         {
            var dcs = MainForm.PpTabPagesAll;
            var wds = IsForWidget ? WidgetOrdered : [];
            var cnt = dcs.Length + wds.Length;

            if (cnt == 0) { return; }

            // widget with focus has precedence on current document
            var idx_wdg = Array.FindIndex(wds, w => w.ContainsFocus);
            var idx = idx_wdg >= 0 ? dcs.Length + idx_wdg : IndexOfSelectedDoc;
            var tgt = idx < 0 ? (step > 0 ? 0 : cnt - 1) : (idx + step + cnt) % cnt;

            if (tgt < dcs.Length)
            {
               MainForm.PpTabPageCurrent = dcs[tgt];
               dcs[tgt].Select(); // remove focus from possible widget
            }
            else
            {
               MainForm.MthWidgetShow(wds[tgt - dcs.Length]);
            }
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_SKIN_MANAGER, Caption = "Open &Skin Manager", ShortCut = Keys.None)]
      public virtual void DoOpenSkinManager(Cmd command)
      {
         if (mySkinManagerFrm == null)
         {
            mySkinManagerFrm = new GateDockSkinSelectorForm();
            mySkinManagerFrm.FormClosed += (s, e) => mySkinManagerFrm = null;
            mySkinManagerFrm.MthShow(MainForm);
         }
         else { mySkinManagerFrm.BringToFront(); }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_SWITCH_TO_NEXT, Caption = "Switch to next doc", ShortCut = Keys.Control | Keys.Tab)]
      public virtual void DoSwitchToNextTabPage(Cmd command) => mySwitchHelper.SwitchNext();

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_SWITCH_TO_PREV, Caption = "Switch to prev doc", ShortCut = Keys.Control | Keys.Shift | Keys.Tab)]
      public virtual void DoSwitchToPreviousTabPage(Cmd command) => mySwitchHelper.SwitchPrev();

      /// <summary>
      /// Enable Ctrl+Tab also for widgets.
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_IS_CTRL_TAB_FOR_WIDGET_ALSO,
         Caption = "Ctrl+Tab also for widget(s)",
         ShortCut = Keys.Control | Keys.W, ShortCut2 = Keys.Control | Keys.Tab)]
      public virtual void DoIsCtrlTabForWidgetAlso(Cmd command) { }

      /// <summary>
      /// 
      /// </summary>
      /// <returns></returns>
      [Submenu(IsAddCommandOnly = true)]
      public GateDockAppMenuBuilderWindowSubMenuTab GetSubMenuTab() => new GateDockAppMenuBuilderWindowSubMenuTab(App);

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_CLOSE_ALL_TABS, Caption = "Close A&ll Tabs", ShortCut = Keys.Control | Keys.Shift | Keys.W)]
      public virtual void DoCloseAllTabs(Cmd command) => myCloseControls(MainForm.PpTabPagesAll);

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_CLOSE_ALL_BUT_THIS, Caption = "Close A&ll But this", ShortCut = Keys.Control | Keys.Shift | Keys.T)]
      public virtual void DoCloseAllTabsButThis(Cmd command)
      {
         if (MainForm.PpTabPageCurrent != null)
         {
            myCloseControls([.. MainForm.PpTabPagesAll.Except([MainForm.PpTabPageCurrent])]);
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_OPEN_CONTAINING_FOLDER, Caption = "Open containing folder", ShortCut = Keys.Control | Keys.T, ShortCut2 = Keys.Control | Keys.F)]
      public virtual void DoOpenContainingFolder(Cmd command)
      {
         try
         {
            if (MainForm.PpTabPageCurrent is IGateDockDocu cnt_ctr)
            {
               var dir = Directory.GetParent(cnt_ctr.PpDocuPath.Nn())?.FullName;
               var pif = new ProcessStartInfo();

               pif.UseShellExecute = true;
               pif.FileName = "explorer";
               pif.Arguments = dir;
               Process.Start(pif);
            }
         }
         catch { }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_FILE_PATH_TO_CLIP, Caption = "File Path to Clipboard", ShortCut = Keys.Control | Keys.T, ShortCut2 = Keys.Control | Keys.P)]
      public virtual void DoCopyFilePath(Cmd command)
      {
         try { if (MainForm.PpTabPageCurrent is IGateDockDocu cnt_ctr) { Clipboard.SetText(cnt_ctr.PpDocuPath.Nn()); } }
         catch { }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_FILE_DIR_TO_CLIP, Caption = "File Dir to Clipboard", ShortCut = Keys.Control | Keys.T, ShortCut2 = Keys.Control | Keys.D)]
      public virtual void DoCopyFileDir(Cmd command)
      {
         try
         {
            if (MainForm.PpTabPageCurrent is IGateDockDocu cnt_ctr)
            {
               Clipboard.SetText((Directory.GetParent(cnt_ctr.PpDocuPath.Nn())?.FullName).Nn());
            }
         }
         catch { }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="command"></param>
      [CmdDef(Id = CMD_FILE_NAME_TO_CLIP, Caption = "File Name to Clipboard", ShortCut = Keys.Control | Keys.T, ShortCut2 = Keys.Control | Keys.N)]
      public virtual void DoCopyFileName(Cmd command)
      {
         if (MainForm.PpTabPageCurrent is IGateDockDocu cnt_ctr)
         {
            try { Clipboard.SetText(Path.GetFileName(cnt_ctr.PpDocuPath.Nn())); }
            catch { Clipboard.SetText(Path.GetFileName(cnt_ctr.PpDocuName.Nn())); }
         }
      }

      protected override Image? myGetCmdImage(Cmd cmd) => null;

      protected override void myCustomInit(CmdMenu cmdMenu) =>
         cmdMenu.Commands[CMD_IS_CTRL_TAB_FOR_WIDGET_ALSO].
            AssociateBooleanParamToCheck(App.StateContainer.Params.IsCtrlTabForWidgetAlso);

      private void myCloseControls(Control[] controls)
      {
         foreach (var wdg in controls.OfType<GateDockWidgetCtrl>()) { MainForm.MthWidgetHide(wdg); }

         MainForm.PpDocuHandler.AskForClose(MainForm, controls.OfType<GateDockTabPageCtrl>().ToArray());
      }
   }
}
