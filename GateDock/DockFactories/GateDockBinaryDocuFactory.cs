using Gate.Dock.DockDocu;
using Gate.Dock.DockTab;
using Gate.ToolsView.MenuCommand;

namespace Gate.Dock.DockFactories
{
   /// <summary>
   /// Provides document docking functionality for binary documents.
   /// </summary>
   public class GateDockBinaryDocuFactory : GateDockDocuFactory
   {
      public GateDockBinaryDocuFactory() { }

      public override string DocuTypeGuid => "81BA5FE5-C86B-4174-8E86-2CB3108E8D55";

      public override string[] AssociatedExtensions => ["*.bin", "*.sys"];

      public override string ContentDescriptor => "Read-only view for binary content";

      public override string CtrlGuid => "1B3400EE-70D6-4EC0-8EB6-02F091B915A8";

      public override void AddExtraMenus(CmdContainer cmdContainer)
      {
         int a = 2;  
      }

      protected override GateDockTabPageCtrl myMakeTabPageControl() => new GateDockBinaryDocuCtrl();
   }
}
