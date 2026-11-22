using Gate.Dock;
using Gate.Dock.DockDocu;
using Gate.Dock.DockTab;
using Gate.Dock.DockWidget;

namespace GateToolsViewTest
{
   public class GateDockFloatContainerFormTest
   {
      [STAThread]
      static void Main()
      {
         var x = new GateDockFloatContainerForm();
         var w = new GateDockWidgetCtrl();
         var t = new GateDockTabCtrl();
         var p = new GateDockDocuTextCtrl();

         w.PpTitle = "Miao";
         w.Dock = DockStyle.Fill;
         t.Dock = DockStyle.Fill;
         x.Controls.Add(t);
         //        t.MthWidgetOrTabPageAdd([p]);
         t.MthWidgetOrTabPageAdd([p, w]);
         p.PpTitle = "text1";
         x.ShowDialog();
      }
   }
}

