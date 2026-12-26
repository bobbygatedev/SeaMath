using Gate.Dock.DockSkin;
using Gate.Tools.Extensions;
using Gate.ToolsView.MenuCommand;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using static Gate.ToolsView.Extended.CustomCaptionCtrl;

namespace Gate.Dock.DockWidget
{
   /// <summary>
   /// 
   /// </summary>
   public partial class GateDockWidgetCaption : UserControl, IGateDockCtrlWithSkin
   {
      /// <summary>
      /// 
      /// </summary>
      public event OnDockCaptionEventHandler? OnDockCaptionEvent;

      /// <summary>
      /// 
      /// </summary>
      private SkinChildCtrlDispatcher mySkinChildCtrlDispatcher;

      /// <summary>
      /// 
      /// </summary>
      private bool myIsWidgetSelected = false;

      /// <summary>
      /// 
      /// </summary>
      public GateDockWidgetCaption()
      {
         InitializeComponent();

         CtrlImageList.Images.Add(Properties.Resources.CtrlBtnDockState);
         CtrlButtonDockState.ImageIndex = 0;
         DoubleBuffered = true;
         mySkinChildCtrlDispatcher = new SkinChildCtrlDispatcher(this);
         Height = GateDockSkin.Constants.WIDGET_CAPTION_HEIGHT;
      }

      /// <summary>
      /// 
      /// </summary>
      public class SkinChildCtrlDispatcher : GateDockSkinChildCtrlDispatcher
      {
         private readonly GateDockWidgetCaption myParent;
         private readonly UpdateVisitor2 myUpdateVisitor;

         public SkinChildCtrlDispatcher(GateDockWidgetCaption parent) : base(parent)
         {
            myParent = parent;
            myUpdateVisitor = new UpdateVisitor2(this);
         }

         protected class UpdateVisitor2 : UpdateVisitor
         {
            public UpdateVisitor2(SkinChildCtrlDispatcher parent) => Parent = parent;

            public SkinChildCtrlDispatcher Parent { get; }

            public virtual void Visit(GateDockSkin skin, GateDockWidgetCaption dockWidgetCaption)
            {
               var men = dockWidgetCaption.CtrlMenuDropDown;

               men.PpBorderColor = skin.Params.MenuBackColor.Value;
               men.PpBackColorMargin = skin.Params.MenuBackColor.Value;
               men.PpCheckBoxBackground = skin.Params.MenuCheckBoxBackground.Value;
               men.BackColor = skin.Params.MenuBackColor.Value;
               men.ForeColor = skin.Params.ForeColor.Value;
               men.Font = skin.Params.ControlsFont.Value;

               base.Visit(skin, dockWidgetCaption);
            }

            public override void Visit(GateDockSkin skin, Control control)
            {
               base.Visit(skin, control);
               control.BackColor = Parent.myParent.PpIsWidgetSelected ? skin.Params.WidgetSelectedColor.Value : skin.Params.BackFrameColor.Value;
            }
         }

         protected override void myUpdate(GateDockSkin? skin, Control control) => myUpdateVisitor.Visit(skin, (dynamic)control);
      }

      /// <summary>
      /// 
      /// </summary>
      [AllowNull]
      public override string Text
      {
         get => CtrlCaption.PpText;
         set => CtrlCaption.PpText = value.Nn();
      }

      /// <summary>
      /// 
      /// </summary>
      [Browsable(false)]
      public GateDockSkin? PpSkin { get => PpSkinChildCtrlDispatcher.Skin; set => PpSkinChildCtrlDispatcher.Skin = value; }

      /// <summary>
      /// 
      /// </summary>
      public bool PpIsWidgetSelected
      {
         get => myIsWidgetSelected;
         set
         {
            myIsWidgetSelected = value;
            PpSkin = PpSkin;//force update of styles
         }
      }

      /// <summary>
      /// 
      /// </summary>
      public CmdMenu.Ref? PpCmdMenuRef
      {
         get => CtrlMenuDropDown.PpCmdMenuRef;

         set => CtrlMenuDropDown.PpCmdMenuRef = value;
      }

      /// <summary>
      /// 
      /// </summary>
      public SkinChildCtrlDispatcher PpSkinChildCtrlDispatcher
      {
         get => mySkinChildCtrlDispatcher;
         set
         {
            if (value != null) { mySkinChildCtrlDispatcher = value; }
            else { MessageBox.Show($"{GetType().Name}.PpSkinChildCtrlDispatcher can't be null"); }
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="e"></param>
      protected override void OnForeColorChanged(EventArgs e)
      {
         CtrlMenuDropDown.ForeColor = ForeColor;
         CtrlCaption.ForeColor = ForeColor;

         base.OnForeColorChanged(e);
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="e"></param>
      protected override void OnFontChanged(EventArgs e)
      {
         CtrlMenuDropDown.Font = Font;
         CtrlCaption.Font = Font;

         base.OnFontChanged(e);
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="eventType"></param>
      private void CtrlCaptionStrip_OnDockCaptionEvent(object? sender, EventType eventType) => OnDockCaptionEvent?.Invoke(sender, eventType);

      /// <summary>
      /// Widget get selected even by pressing drop down menu button.
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void CtrlButtonDockState_Click(object? sender, EventArgs e) => CtrlCaption.Focus();
   }
}
