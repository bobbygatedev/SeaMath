using Gate.Dock.DockSkin;
using Gate.Tools;
using Gate.Tools.Extensions;
using Gate.ToolsView.Dockable;
using Gate.ToolsView.Extended;
using Gate.ToolsView.Extensions;
using System.ComponentModel;
using System.Data;

namespace Gate.Dock.DockWidget
{
   /// <summary>
   /// 
   /// </summary>
   public partial class GateDockWidgetGroupCtrl : UserControl, IGateDockCtrlWithSkin
   {
      private GateDockMainForm? myMainFrm = null;

      public GateDockWidgetGroupCtrl()
      {
         InitializeComponent();
         PpSkinChildCtrlDispatcher = new SkinChildCtrlDispatcher(this);
         DoubleBuffered = true;
      }

      /// <summary>
      /// 
      /// </summary>
      public class SkinChildCtrlDispatcher : GateDockSkinChildCtrlDispatcher
      {
         public SkinChildCtrlDispatcher(GateDockWidgetGroupCtrl parent) : base(parent) { }

         protected override void myUpdate(GateDockSkin? skin, Control control)
         {
            var ctr = control as ExtendedTabbedCtrl;

            skin = skin.NnOrCrash();

            control.BackColor = skin.Params.BackFrameColor.Value;
            control.ForeColor = skin.Params.ForeColor.Value;

            if (ctr != null)
            {
               ctr.PpButtonForeColorVisibleOnly = skin.Params.ForeColor.Value;
               ctr.PpButtonForeColorSelected = skin.Params.ForeColor.Value;
               ctr.PpButtonBackColorSelected = skin.Params.WidgetSelectedColor.Value;
               ctr.PpButtonBackColorVisibleOnly = skin.Params.WidgetVisibleOnlyColor.Value;
            }
         }
      }

      /// <summary>
      /// Docking state of widget group (<see cref="GateDockWidgetStateFlags"/>)
      /// </summary>
      public GateDockWidgetStateFlags PpDockState
      {
         get
         {
            var dck_are = this.MthGetAnchestor<DockableAreaCtrl>();

            if (dck_are == null) { return GateDockWidgetStateFlags.invisible; }
            else
            {
               var anc = dck_are.MthGetAnchorFromControl(this);

               return myGetStateFromAnchor(anc);
            }
         }
      }

      /// <summary>
      /// 
      /// </summary>
      public DockableAreaCtrlSlotAnchorModeEnum PpAnchorMode { get; internal set; }

      /// <summary>
      /// 
      /// </summary>
      public GateDockWidgetCtrl[] PpWidgets => CtrlDockTabbed.PpTabs.Cast<GateDockWidgetCtrl>().ToArray();

      /// <summary>
      /// 
      /// </summary>
      public GateDockMainForm? PpMainFrm
      {
         get => myMainFrm;

         internal set
         {
            if (myMainFrm != value)
            {
               if (myMainFrm != null) { myMainFrm.OnSkinChange -= MyMainFrm_OnSkinChange; }

               myMainFrm = value;

               if (myMainFrm != null)
               {
                  PpSkin = myMainFrm.PpSkin;
                  myMainFrm.OnSkinChange += MyMainFrm_OnSkinChange;
               }
            }
         }
      }

      /// <summary>
      /// 
      /// </summary>
      [Browsable(false)]
      public GateDockSkin? PpSkin { get => PpSkinChildCtrlDispatcher.Skin; set => PpSkinChildCtrlDispatcher.Skin = value; }

      /// <summary>
      /// 
      /// </summary>
      public int PpSelectedIndex { get => CtrlDockTabbed.PpTabVisibleIdx; set => CtrlDockTabbed.PpTabVisibleIdx = value; }

      /// <summary>
      /// 
      /// </summary>
      public SkinChildCtrlDispatcher PpSkinChildCtrlDispatcher { get; set; }

      /// <summary>
      /// 
      /// </summary>
      public Size? PpSavedSize { get; private set; }

      /// <summary>
      /// Is widget is visible independently from dock-state (not necessary equal to Control.Visible)?
      /// </summary>
      public bool PpIsWidgetGroupVisible => ParentForm != null && ParentForm.Visible;

      public void MthWidgetAdd(params GateDockWidgetCtrl[] widgetCtrs)
      {
         foreach (var wdg in widgetCtrs)
         {
            CtrlDockTabbed.MthControlAdd(wdg);

            var but = CtrlDockTabbed.MthGetButton(wdg);

            but.PpText = wdg.PpTitle;
            wdg.OnTitleChange += Wdg_OnTitleChange;
         }
      }

      public void MthWidgetRemove(params GateDockWidgetCtrl[] widgets)
      {
         foreach (var wdg in widgets)
         {
            CtrlDockTabbed.MthControlRemove(wdg);
            wdg.OnTitleChange -= Wdg_OnTitleChange;
         }
      }

      public void MthWidgetBring2Front(GateDockWidgetCtrl widget)
      {
         if (PpWidgets.Contains(widget))
         {
            CtrlDockTabbed.PpTabVisible = widget;
            widget.Focus();
         }
      }

      internal void MthSaveLast()
      {
         var sav = PpSavedSize ?? DefaultSize;
         var is_dck = PpDockState.HasFlag(GateDockWidgetStateFlags.dock);

         if (PpIsWidgetGroupVisible && is_dck && ParentForm?.WindowState != FormWindowState.Minimized)
         {
            if (PpDockState is GateDockWidgetStateFlags.group_left or GateDockWidgetStateFlags.group_right)
            {
               sav.Width = Width;
            }
            else if (PpDockState is GateDockWidgetStateFlags.group_up or GateDockWidgetStateFlags.group_down)
            {
               sav.Height = Height;
            }
            else
            {
               throw new Crash();
            }
         }
      }

      private GateDockWidgetStateFlags myGetStateFromAnchor(DockableAreaCtrlSlotAnchorModeEnum anchor)
      {
         switch (anchor)
         {
            case DockableAreaCtrlSlotAnchorModeEnum.left: return GateDockWidgetStateFlags.group_left;
            case DockableAreaCtrlSlotAnchorModeEnum.right: return GateDockWidgetStateFlags.group_right;
            case DockableAreaCtrlSlotAnchorModeEnum.up: return GateDockWidgetStateFlags.group_up;
            case DockableAreaCtrlSlotAnchorModeEnum.down: return GateDockWidgetStateFlags.group_down;
            default: throw new Crash();
         }
      }

      private void MyMainFrm_OnSkinChange(object? sender, GateDockSkin? skin) => PpSkin = skin;

      private void Wdg_OnTitleChange(object? sender, EventArgs e)
      {
         var wdg = sender as GateDockWidgetCtrl ?? throw new Crash();
         var but = CtrlDockTabbed.MthGetButton(wdg);

         but.PpText = wdg.PpTitle;
      }

      /// <summary>
      /// Brings the newly selected widget tab to the front.
      /// </summary>
      /// <param name="sender">The control that raised the event.</param>
      /// <param name="newTabIdx">The index of the newly selected tab.</param>
      /// <param name="newTabbedControl">The control displayed in the newly selected tab.</param>
      private void CtrlDockTabbed_OnSelectedTabChanged(object sender, int newTabIdx, Control? newTabbedControl) =>
         (newTabbedControl as GateDockWidgetCtrl)?.Focus();
   }
}
