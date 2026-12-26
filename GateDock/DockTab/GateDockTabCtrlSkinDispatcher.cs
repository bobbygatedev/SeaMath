using Gate.Dock.DockSkin;
using Gate.Dock.DockTab;

namespace Gate.Dock.DockDocu
{
   public class GateDockTabCtrlSkinDispatcher : GateDockSkinChildCtrlDispatcher
   {
      private readonly UpdateVisitor2 myUpdateVisitor = new UpdateVisitor2();

      public GateDockTabCtrlSkinDispatcher(GateDockTabCtrl parent) : base(parent) { }

      protected class UpdateVisitor2 : UpdateVisitor
      {
         public virtual void Visit(GateDockSkin skin, GateDockTabCtrl control)
         {
            control.BackColor = skin.Params.BackFrameColor.Value;
            control.ForeColor = skin.Params.ForeColor.Value;
            control.Font = skin.Params.ControlsFont.Value;
            control.PpButtonBackColorSelected = skin.Params.TabSelectedColor.Value;
            control.PpButtonBackColorVisibleOnly = skin.Params.TabVisibleOnlyColor.Value;
            control.PpButtonForeColorSelected = skin.Params.ForeColor.Value;
            control.PpButtonForeColorVisibleOnly = skin.Params.ForeColor.Value;
         }
      }

      protected override void myUpdate(GateDockSkin? skin, Control control) => myUpdateVisitor.Visit(skin, (dynamic)control);
   }
}

