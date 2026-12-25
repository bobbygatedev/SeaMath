using Gate.Dock.DockApp;
using Gate.Dock.DockFactories;
using Gate.Dock.DockSkin;
using Gate.Dock.DockWidget;
using Gate.Tools.Extensions;
using Gate.ToolsView.ConIO;
using Gate.ToolsView.ControlObserve;
using Gate.ToolsView.Extensions;
using Gate.ToolsView.MenuCommand;
using ScintillaNET.Gate;

namespace Gate.SeaMathGatePadPlugin
{
   /// <summary>
   /// Represents a dockable widget that provides a SeaMath console interface within the application's gate pad
   /// environment.
   /// </summary>
   /// <remarks>The SeaMathGatePadConsoleWidget hosts a console control for direct command input and output,
   /// integrating with the application's docking and skinning system. The console font remains fixed and is not
   /// affected by skin changes. This widget is typically created via its associated Factory class and is intended for
   /// use within the application's dockable UI framework.</remarks>
   public partial class SeaMathGatePadConsoleWidget : GateDockWidgetCtrl
   {
      private readonly Control[] myNephews;

      /// <summary>
      /// 
      /// </summary>
      public SeaMathGatePadConsoleWidget()
      {
         var ctr = new ConsoleControl();

         InitializeComponent();
         PpBody = PpConsoleView = ctr;
         ctr.PpIsUseDirectCommandsAction = true;
         PpSkinChildCtrlDispatcher = new InnerSkinDispatcher(this);
         myNephews = this.MthGetNephewsAndMe();
      }

      public class Factory : GateDockWidgetFactory
      {
         public Factory(GateDockApp app) : base(app) { }

         public override string MenuCmdId => "SeaMath.Widget.Console";

         public override string CmdCaption => "&SeaMath Console";

         public override string WidgetTitle => "SeaMath Console";

         public override GateDockWidgetStateFlags DefaultState => GateDockWidgetStateFlags.group_down;

         public override Keys ShortCut => Keys.Control | Keys.W;

         public override Keys ShortCut2 => Keys.Control | Keys.C;

         public override string ContentDescriptor => "Seamath console";

         public override string CtrlGuid => "F708429E-7A48-44B6-8CCA-0A6B2131554E";

         public override void AddExtraMenus(CmdContainer cmdContainer) { }

         protected override GateDockWidgetCtrl myMakeWidget() => new SeaMathGatePadConsoleWidget();
      }

      /// <summary>
      /// Avoid modify on console font (it remains set by <see cref="Gate.ToolsView.ConIO.ConsoleControl"/>). 
      /// </summary>
      private class InnerSkinDispatcher : GateDockWidgetSkinDispatcher
      {
         public InnerSkinDispatcher(SeaMathGatePadConsoleWidget parent) : base(parent) { }

         protected override void myUpdateWidgetControls(GateDockSkin skin, Control control)
         {
            //avoid font is updated (default value courier new,12 is preserved)
            if (control is IConsoleControl cwc || control is UserControl)
            {
               var fnt = control.Font;

               base.myUpdateWidgetControls(skin, control);
               control.Font = fnt;
            }
            else
            {
               base.myUpdateWidgetControls(skin, control);
            }
         }
      }

      public ConsoleControl PpConsoleView { get; }

      protected override void myActionOnAnyFocusedChangeInApp(
         ControlObservableFocusedAllForms sender, Control? oldFocusedControl, Control? focusedControl)
      {
         if (ReferenceEquals(focusedControl, this) ||
            !(focusedControl is ScintillaExtension) && myNephews.ContainsRef(focusedControl))
         {
            PpConsoleView.MthBringToFront();
            PpConsoleView.MthGetNephew<ScintillaExtension>().NnOrCrash().Focus();
         }
         else
         {
            base.myActionOnAnyFocusedChangeInApp(sender, oldFocusedControl, focusedControl);
         }
      }
   }
}