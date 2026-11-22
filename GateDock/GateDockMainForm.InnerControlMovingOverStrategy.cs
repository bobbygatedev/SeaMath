using Gate.Dock.DockTab;
using Gate.Dock.DockWidget;
using Gate.Dock.Properties;
using Gate.Tools;
using Gate.Tools.Extensions;
using Gate.ToolsView.Dockable;
using Gate.ToolsView.Extended;
using Gate.ToolsView.Extensions;
using static Gate.ToolsView.Extended.ExtendedRectMarkerForm;

namespace Gate.Dock
{
   public partial class GateDockMainForm
   {
      private abstract class InnerControlMovingOverStrategy
      {
         public InnerControlMovingOverStrategy(GateDockMainForm mainForm) => MainForm = mainForm;

         public abstract class Specialized<CTR> : InnerControlMovingOverStrategy where CTR : Control
         {
            public Specialized(GateDockMainForm mainForm) : base(mainForm) { }

            public override Control? GetSelectControl(
               Control movingOverControl, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos)
            {
               var ctr = movingOverControl.MthGetAnchestorsAndMe().OfType<CTR>().FirstOrDefault();

               if (ctr != null) { return myIsToSelect(ctr, movingFloatForm, screenCursorPos) ? ctr : null; }
               else { return ctr; }
            }

            public override void Dock(
               Control movingOverControl, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos, TargetType markerFormTarget) =>
               myDock((CTR)movingOverControl, movingFloatForm, screenCursorPos, markerFormTarget);

            protected abstract bool myIsToSelect(
               CTR movingOverControl, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos);

            protected abstract void myDock(
               CTR movingOverControl, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos, TargetType markerFormTarget);
         }

         public class Widget : Specialized<GateDockWidgetCtrl>
         {
            public Widget(GateDockMainForm mainForm) : base(mainForm) { }

            public override void MarkerMove(
               ExtendedRectMarkerForm markerForm,
               Control controlMovingFormIsOver,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos)
            {
               var rc = myGetWidgetStateAndRect(controlMovingFormIsOver, screenCursorPos).screenRect;

               if (rc.HasValue)
               {
                  myAddIconForSingle(markerForm, true, rc);
               }
               else
               {
                  markerForm.PpTargetNum = 0;
               }
            }

            protected override void myDock(
               GateDockWidgetCtrl movingOverWidget,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos,
               TargetType markerFormTarget)
            {
               var sta = myGetWidgetStateAndRect(movingOverWidget, screenCursorPos).stateFlags;
               var wdg = movingFloatForm.PpAssociatedWidget;

               if (wdg != null)
               {
                  if ((sta & GateDockWidgetStateFlags.group) != 0)
                  {
                     MainForm.MthWidgetShow(
                        wdg,
                        movingOverWidget.PpDockState & ~GateDockWidgetStateFlags.dock |
                           GateDockWidgetStateFlags.group);
                  }
                  else { MainForm.MthWidgetShow(wdg, sta); }
               }
            }

            protected override bool myIsToSelect(
               GateDockWidgetCtrl movingOverWidget,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos) =>
               movingFloatForm.PpAssociatedWidget != null && movingOverWidget.MthGetAnchestors().Any(c => c is DockableAreaCtrl);
         }

         public class WidgetGroup : Specialized<GateDockWidgetGroupCtrl>
         {
            public WidgetGroup(GateDockMainForm mainForm) : base(mainForm) { }

            public override void MarkerMove(
               ExtendedRectMarkerForm markerForm,
               Control controlMovingFormIsOver,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos)
            {
               var rc = myGetWidgetStateAndRect(controlMovingFormIsOver, screenCursorPos).screenRect;

               if (rc.HasValue)
               {
                  myAddIconForSingle(markerForm, true, rc);
               }
               else
               {
                  markerForm.PpTargetNum = 0;
               }
            }

            protected override void myDock(
               GateDockWidgetGroupCtrl movingOverWidget,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos,
               TargetType markerFormTarget)
            {
               var sta = myGetWidgetStateAndRect(movingOverWidget, screenCursorPos).stateFlags;
               var wdg = movingFloatForm.PpAssociatedWidget;

               if (wdg != null)
               {
                  if ((sta & GateDockWidgetStateFlags.group) != 0)
                  {
                     MainForm.MthWidgetHide(wdg);
                     movingOverWidget.MthWidgetAdd(wdg);
                  }
                  else { MainForm.MthWidgetShow(wdg, sta, null); }
               }
            }

            protected override bool myIsToSelect(
               GateDockWidgetGroupCtrl movingOverGroup, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos) =>
               movingFloatForm.PpAssociatedWidget != null && movingOverGroup.MthGetAnchestors().Any(c => c is DockableAreaCtrl);
         }

         /// <summary>
         /// Strategy when floating pass over a docking 
         /// </summary>
         public class DocuTab : Specialized<GateDockTabCtrl>
         {
            public DocuTab(GateDockMainForm mainForm) : base(mainForm) { }

            public override void MarkerMove(
               ExtendedRectMarkerForm markerForm,
               Control movingOverTab,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos)
            {
               var is_wdg = movingFloatForm.PpAssociatedWidget != null;
               var ctr_dok_are = movingOverTab.MthGetAnchestor<DockableAreaCtrl>();

               markerForm.PpAssociatedControl = movingOverTab;

               if (ctr_dok_are == null)
               {
                  /// moving over a floating <see cref="GateDockTabCtrl"/>
                  var tab = movingOverTab.ConvertOrCrash<GateDockTabCtrl>();

                  myAddIconForSingle(markerForm, false, tab.GetScreenRect());
               }
               else
               {
                  /// moving over <see cref="DockableAreaCtrl"/> of <see cref="GateDockMainForm"/>
                  var tup = myGetMarkerTuple(screenCursorPos, ctr_dok_are);
                  // is last tab
                  var is_lst_tab =
                     ReferenceEquals(
                     ctr_dok_are.PpSlotsAll.LastOrCrash(
                        s => s.Control != null &&
                           s.AnchorMode == DockableAreaCtrlSlotAnchorModeEnum.center).Control,
                     movingOverTab);

                  var is_l_2_r = ctr_dok_are.PpCenterDirectionEffective == DockableRowDirection.left_2_right;
                  var is_u_2_d = ctr_dok_are.PpCenterDirectionEffective ==
                     DockableRowDirection.up_2_down;
                  var is_r_d =
                     tup.stateFlags == GateDockWidgetStateFlags.right ||
                     tup.stateFlags == GateDockWidgetStateFlags.down;

                  //is a valid direction for tabbing 
                  var is_new_tab =
                     is_lst_tab && (
                        !ctr_dok_are.PpCenterDirectionEffective.HasValue && is_r_d ||
                        tup.stateFlags == GateDockWidgetStateFlags.right && is_l_2_r ||
                        tup.stateFlags == GateDockWidgetStateFlags.down && is_u_2_d);

                  if (tup.rect == null)
                  {
                     return;
                  }
                  else if (is_wdg)
                  {
                     if (is_new_tab)
                     {
                        myAddIconForTabAndDock(markerForm, tup.rect);
                     }
                     else if (tup.stateFlags != GateDockWidgetStateFlags.tabbed)
                     {
                        myAddIconForSingle(markerForm, true, tup.rect);
                     }
                     else
                     {
                        myAddIconForSingle(markerForm, is_wdg, movingOverTab.GetScreenRect());
                     }
                  }
                  else //tab
                  {
                     if (is_new_tab)
                     {
                        myAddIconForSingle(markerForm, false, tup.rect, true);
                     }
                     else
                     {
                        myAddIconForSingle(markerForm, false, movingOverTab.GetScreenRect());
                     }
                  }
               }
            }

            protected override void myDock(
               GateDockTabCtrl movingOverTab,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos,
               TargetType markerFormTarget)
            {
               var ass_ctr = movingFloatForm.PpAssociatedControl.NnOrCrash();
               var is_wdg = movingFloatForm.PpAssociatedWidget != null;
               var ctr_dok_are = movingOverTab.MthGetAnchestor<DockableAreaCtrl>();

               if (ctr_dok_are == null)
               {
                  ///moving over a floating <see cref="GateDockTabCtrl"/>
                  var tab = movingOverTab.ConvertOrCrash<GateDockTabCtrl>();
                  var cts = ass_ctr is GateDockWidgetCtrl wdg ?
                     [wdg] : ass_ctr.ConvertOrCrash<GateDockTabCtrl>().PpAllControls;

                  MainForm.MthTabPageMove(cts, tab);
               }
               else
               {
                  /// <see cref="TargetType.Tag"/> is used to signal a new tab is to create
                  var is_tab_new = markerFormTarget.Tag.ConvertOrCrash<bool>();
                  var tup = myGetMarkerTuple(screenCursorPos, ctr_dok_are);
                  var flg = tup.stateFlags != GateDockWidgetStateFlags.tabbed ?
                     tup.stateFlags | GateDockWidgetStateFlags.dock : tup.stateFlags;
                  var flg_dir = (flg & GateDockWidgetStateFlags.down) ==
                              GateDockWidgetStateFlags.down ? DockableRowDirection.up_2_down : DockableRowDirection.left_2_right;

                  if (is_wdg)
                  {
                     if (is_tab_new)
                     {
                        //adding new tab with the widget
                        MainForm.MthTabAdd([ass_ctr], GateDockTabStateEnum.docked, flg_dir);
                        MainForm.PpTabPageCurrent = ass_ctr;
                     }
                     else if (flg == GateDockWidgetStateFlags.tabbed)
                     {
                        //simply put at current tab
                        MainForm.MthTabPageMove([ass_ctr], movingOverTab);
                        MainForm.PpTabPageCurrent = ass_ctr;
                     }
                     else
                     {
                        MainForm.MthWidgetShow(ass_ctr.ConvertOrCrash<GateDockWidgetCtrl>(), flg);
                     }
                  }
                  else if (is_tab_new)
                  {
                     // float tab controls can contain more than 1 control
                     var cts = ass_ctr.ConvertOrCrash<GateDockTabCtrl>().PpAllControls;

                     movingOverTab.MthWidgetOrTabPageRemove(cts);

                     var tab = MainForm.MthTabAdd(cts, GateDockTabStateEnum.docked, flg_dir);

                     MainForm.PpTabPageCurrent = cts.FirstOrCrash();
                  }
                  else
                  {
                     var cts = ass_ctr.ConvertOrCrash<GateDockTabCtrl>().PpAllControls;

                     MainForm.MthTabPageMove(cts, movingOverTab);
                     MainForm.PpTabPageCurrent = cts.FirstOrCrash();
                  }
               }
            }

            protected override bool myIsToSelect(
               GateDockTabCtrl movingOverTab, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos) => true;
         }

         public class DockAreaOnly : Specialized<DockableAreaCtrl>
         {
            public DockAreaOnly(GateDockMainForm mainForm) : base(mainForm) { }

            public override void MarkerMove(
               ExtendedRectMarkerForm markerForm,
               Control controlMovingFormIsOver,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos)
            {
               var tup = myGetMarkerRect(
                  controlMovingFormIsOver.ConvertOrCrash<DockableAreaCtrl>(),
                  screenCursorPos,
                  movingFloatForm);

               myAddIconForSingle(
                  markerForm,
                  tup.stateFlags != GateDockWidgetStateFlags.tabbed,
                  tup.rect.NnOrCrash());
            }

            protected override void myDock(
               DockableAreaCtrl movingDockableAreaCtr,
               GateDockFloatContainerForm movingFloatForm,
               Point screenCursorPos,
               TargetType markerFormTarget)
            {
               if (movingFloatForm.PpAssociatedTabCtrl != null)
               {
                  MainForm.MthTapPagesUnfloat(movingFloatForm.PpAssociatedTabCtrl.PpAllControls);
               }
               else if (movingFloatForm.PpAssociatedWidget != null)
               {
                  var tup = myGetMarkerRect(movingDockableAreaCtr, screenCursorPos, movingFloatForm);
                  var flg = 
                     tup.stateFlags != GateDockWidgetStateFlags.tabbed ?
                        (GateDockWidgetStateFlags.dock | tup.stateFlags) : 
                        GateDockWidgetStateFlags.tabbed;

                  MainForm.MthWidgetShow(movingFloatForm.PpAssociatedWidget, flg);
               }
               else { throw new Crash(); }
            }

            protected override bool myIsToSelect(
               DockableAreaCtrl movingOverControl, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos) =>
               myGetMarkerRect(movingOverControl, screenCursorPos, movingFloatForm).rect.HasValue;

            private (GateDockWidgetStateFlags stateFlags, Rectangle? rect) myGetMarkerRect(
               DockableAreaCtrl dockCtrlMovingFormIsOver,
               Point screenCursorPos,
               GateDockFloatContainerForm movingFloatForm)
            {
               var tup = myGetMarkerTuple(screenCursorPos, dockCtrlMovingFormIsOver);
               var is_wdg = movingFloatForm.PpAssociatedWidget != null;

               if (is_wdg)
               {
                  if (tup.stateFlags != GateDockWidgetStateFlags.tabbed)
                  {
                     return (tup.stateFlags | GateDockWidgetStateFlags.dock, tup.rect);
                  }
                  else
                  {
                     return tup;
                  }
               }
               else if (tup.stateFlags == GateDockWidgetStateFlags.tabbed)
               {
                  return tup;
               }
               else
               {
                  return (GateDockWidgetStateFlags.invisible, null);
               }
            }
         }

         public abstract Control? GetSelectControl(Control movingOverControl, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos);

         public abstract void Dock(
            Control movingOverControl,
            GateDockFloatContainerForm movingFloatForm,
            Point screenCursorPos,
            TargetType markerFormTarget);

         public abstract void MarkerMove(
            ExtendedRectMarkerForm markerForm, Control controlMovingFormIsOver, GateDockFloatContainerForm movingFloatForm, Point screenCursorPos);

         public GateDockMainForm MainForm { get; }

         /// <summary>
         /// Returns a tuple  left-right-up-down rectangle of <see cref="DockableAreaCtrl"/> or (invisible,null)
         /// </summary>
         /// <param name="screenCursorPos">Cursor position in screen coordinates</param>
         /// <param name="dockableAreaCtrl"><see cref="DockableAreaCtrl"/> </param>
         /// <returns> 
         /// tuple indicating
         /// <see cref="GateDockWidgetStateFlags.left"/>,
         /// <see cref="GateDockWidgetStateFlags.right"/>,
         /// <see cref="GateDockWidgetStateFlags.up"/>,
         /// <see cref="GateDockWidgetStateFlags.dock"/>,
         /// <see cref="GateDockWidgetStateFlags.invisible"/>,
         /// <see cref="GateDockWidgetStateFlags.tabbed"/>,
         /// + <see cref="Rectangle"/> of marker's screen area
         /// </returns>
         private static (GateDockWidgetStateFlags stateFlags, Rectangle? rect) myGetMarkerTuple(
            Point screenCursorPos,
            DockableAreaCtrl dockableAreaCtrl)
         {
            foreach (var flg in new[] {
                  GateDockWidgetStateFlags.left,
                  GateDockWidgetStateFlags.right ,
                  GateDockWidgetStateFlags.up,
                  GateDockWidgetStateFlags.down})
            {
               var scr_rc = myGetBoardRectangle(dockableAreaCtrl.PpCenterRectangleScreen, flg);

               if (scr_rc.Contains(screenCursorPos)) { return (flg, scr_rc); }
            }

            var rc_dck_scr = dockableAreaCtrl.PpCenterRectangleScreen;

            if (rc_dck_scr.Contains(screenCursorPos)) { return (GateDockWidgetStateFlags.tabbed, rc_dck_scr); }
            else { return (GateDockWidgetStateFlags.invisible, null); }
         }

         /// <summary>
         /// Returns board rectangle from <paramref name="rect"/> basing on <paramref name="flags"/>
         /// </summary>
         /// <param name="rect"></param>
         /// <param name="flags">Shall be 
         /// <see cref="GateDockWidgetStateFlags.up"/>,
         /// <see cref="GateDockWidgetStateFlags.down"/>,
         /// <see cref="GateDockWidgetStateFlags.left"/>,
         /// <see cref="GateDockWidgetStateFlags.right"/> otw <see cref="Crash"/> 
         /// </param>
         /// <returns></returns>
         /// <exception cref="Crash"></exception>
         private static Rectangle myGetBoardRectangle(Rectangle rect, GateDockWidgetStateFlags flags)
         {
            if ((flags & GateDockWidgetStateFlags.left) != 0) { return new Rectangle(rect.Left, rect.Top, (int)(rect.Width * 0.2), rect.Height); }
            else if ((flags & GateDockWidgetStateFlags.right) != 0) { return new Rectangle(rect.Left + (int)(rect.Width * 0.8), rect.Top, (int)(rect.Width * 0.2), rect.Height); }
            else if ((flags & GateDockWidgetStateFlags.up) != 0) { return new Rectangle(rect.Left, rect.Top, rect.Width, (int)(rect.Height * 0.2)); }
            else if ((flags & GateDockWidgetStateFlags.down) != 0) { return new Rectangle(rect.Left, rect.Top + (int)(rect.Height * 0.8), rect.Width, (int)(rect.Height * 0.2)); }
            else { throw new Crash(); }
         }


         private static (GateDockWidgetStateFlags stateFlags, Rectangle? screenRect)
            myGetWidgetStateAndRect(Control controlMovingFormIsOver, Point screenCursorPos)
         {
            var dck_ctr = controlMovingFormIsOver.MthGetAnchestor<DockableAreaCtrl>().NnOrCrash();
            var scr_rc =
               controlMovingFormIsOver.Parent.NnOrCrash().
               RectangleToScreen(controlMovingFormIsOver.ClientRectangle);

            switch (dck_ctr.MthGetAnchorFromControl(controlMovingFormIsOver))
            {
               case DockableAreaCtrlSlotAnchorModeEnum.left: return (GateDockWidgetStateFlags.group_left, scr_rc);
               case DockableAreaCtrlSlotAnchorModeEnum.right: return (GateDockWidgetStateFlags.group_right, scr_rc);
               case DockableAreaCtrlSlotAnchorModeEnum.up: return (GateDockWidgetStateFlags.group_up, scr_rc);
               case DockableAreaCtrlSlotAnchorModeEnum.down: return (GateDockWidgetStateFlags.group_down, scr_rc);
               case DockableAreaCtrlSlotAnchorModeEnum.none:
               case DockableAreaCtrlSlotAnchorModeEnum.center:
               default: throw new Crash();
            }
         }

         private static void myAddIconForSingle(
            ExtendedRectMarkerForm markerForm,
            bool isForDocking,
            Rectangle? screenRect,
            bool isNewTab = false)
         {
            if (isNewTab && isForDocking) { throw new Crash(); }

            markerForm.PpTargetNum = 1;
            markerForm.PpTargets.FirstOrCrash().Image = isForDocking ? Resources.Docking : Resources.Tabbing;
            markerForm.PpTargets.FirstOrCrash().Tag = isNewTab;
            markerForm.PpAssociatedControlScreenRectangle = screenRect;
            markerForm.Refresh();
         }

         private static void myAddIconForTabAndDock(ExtendedRectMarkerForm markerForm, Rectangle? screenRect)
         {
            markerForm.PpTargetNum = 2;
            markerForm.PpAssociatedControlScreenRectangle = screenRect;
            markerForm.PpTargets.ElementAtOrCrash(0).Image = Resources.Docking;
            markerForm.PpTargets.ElementAtOrCrash(0).Tag = false;
            markerForm.PpTargets.ElementAtOrCrash(1).Image = Resources.Tabbing;
            markerForm.PpTargets.ElementAtOrCrash(1).Tag = true;
            markerForm.Refresh();
         }
      }
   }
}