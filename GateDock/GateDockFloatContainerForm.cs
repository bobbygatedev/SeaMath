using Gate.Dock.DockTab;
using Gate.Dock.DockWidget;
using Gate.Tools;
using Gate.ToolsView.ControlFeature;
using Gate.ToolsView.ControlFeature.Extensions;
using Gate.ToolsView.ControlObserve;
using Gate.ToolsView.Extended;
using Gate.ToolsView.Extensions;
using System.ComponentModel;
using static Gate.ToolsView.ControlFeature.FormFeatureCustomCaptionResizeAndTrack;

namespace Gate.Dock
{
   /// <summary>
   /// Form for containing dock-control when in state float.
   /// </summary>
   public partial class GateDockFloatContainerForm : Form
   {
      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      public delegate void OnTrackStartHandler(object? sender);

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="isByEscape"></param>
      public delegate void OnTrackEndHandler(object? sender, bool isByEscape);

      /// <summary>
      /// 
      /// </summary>
      public event OnTrackStartHandler? OnTrackingStart;

      /// <summary>
      /// 
      /// </summary>
      public event OnTrackEndHandler? OnTrackingEnd;

      /// <summary>
      /// 
      /// </summary>
      private FormFeatureCustomCaptionResizeAndTrack myFormFeatureCustomCaptionResizeAndTrack;

      /// <summary>
      /// 
      /// </summary>
      private CtrlFeatureBorder myFeatureBorder;

      /// <summary>
      /// 
      /// </summary>
      private ControlObservableChild myObservableChild;

      /// <summary>
      /// Constructor.
      /// </summary>
      public GateDockFloatContainerForm()
      {
         myFormFeatureCustomCaptionResizeAndTrack = this.AddFeature<FormFeatureCustomCaptionResizeAndTrack>();
         myFeatureBorder = this.AddFeature<CtrlFeatureBorder>();
         myObservableChild = new ControlObservableChild(this);
         myObservableChild.OnControlAdded += MyObservableChild_OnControlAdded;
         myObservableChild.OnControlRemoved += MyObservableChild_OnControlRemoved;

         InitializeComponent();

         myFormFeatureCustomCaptionResizeAndTrack.OnStateChanged += PpFeature_OnStateChanged;
         PpBorderWidth = 1;
      }

      /// <summary>
      /// Track state of form.
      /// </summary>
      public TrackState PpTrackState => myFormFeatureCustomCaptionResizeAndTrack.State;

      /// <summary>
      /// Border color.
      /// </summary>
      public Color PpBorderColor
      {
         get => myFeatureBorder.BorderColor;
         set => myFeatureBorder.BorderColor = value;
      }

      /// <summary>
      ///  width in pixel of border.
      /// </summary>
      public float PpBorderWidth
      {
         get => myFeatureBorder.BorderWidth;
         set => myFeatureBorder.BorderWidth = value;
      }

      /// <summary>
      /// Main form.
      /// </summary>
      public GateDockMainForm? PpMainFrm
      {
         get
         {
            if (PpAssociatedWidget != null) { return PpAssociatedWidget.PpMainFrm; }
            else if (PpAssociatedTabCtrl != null) { return PpAssociatedTabCtrl.PpMainFrm; }
            else { return null; }
         }
      }

      /// <summary>
      /// Associated widget if form is associated to widget.
      /// </summary>
      /// <remarks>If <see cref="GateDockWidgetCtrl"/> is placed inside a 
      /// <see cref="GateDockTabCtrl"/> will return null. </remarks>
      public GateDockWidgetCtrl? PpAssociatedWidget => 
         PpAssociatedTabCtrl == null ? 
         this.MthGetNephew<GateDockWidgetCtrl>() : null;

      /// <summary>
      /// 
      /// </summary>
      public GateDockTabCtrl? PpAssociatedTabCtrl => this.MthGetNephew<GateDockTabCtrl>();

      /// <summary>
      /// 
      /// </summary>
      public Control? PpAssociatedControl => PpAssociatedWidget ?? PpAssociatedTabCtrl as Control;

      /// <summary>
      /// 
      /// </summary>
      public bool PpIsInTaskBar
      {
         get => myFormFeatureCustomCaptionResizeAndTrack.IsInTaskBar;
         set => myFormFeatureCustomCaptionResizeAndTrack.IsInTaskBar = value;
      }

      /// <summary>
      /// Added for avoiding assigning twice <see cref="CustomCaptionCtrl.PpFormBound"/>
      /// </summary>
      public CustomCaptionCtrl? PpCaptionControl { get; private set; }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="captionRelLocation">Relative to caption location where mouse points while tracking (if null or outside caption bounds center caption is set).</param>
      public void MthStartTracking(Point? captionRelLocation = null) =>
         myFormFeatureCustomCaptionResizeAndTrack.TrackStart(captionRelLocation);

      protected override void OnClosing(CancelEventArgs e)
      {
         if (PpAssociatedWidget != null) { PpAssociatedWidget.Parent = null; }

         Owner = null;
         base.OnClosing(e);
      }

      protected virtual void myDoActionOnTrackingEnd(object? sender, bool isByEscape) => OnTrackingEnd?.Invoke(this, isByEscape);

      protected virtual void myDoActionOnTrackingStart(object? sender) => OnTrackingStart?.Invoke(this);

      protected override bool ProcessCmdKey(ref Message msg, Keys keyData) =>
         PpMainFrm != null && PpMainFrm.PpCmdMainMenu != null ?
            PpMainFrm.PpCmdMainMenu.HandleKeyForShortcuts(keyData, false) :
            base.ProcessCmdKey(ref msg, keyData);

      private void PpFeature_OnStateChanged(object? sender, StateChangedArgs args)
      {
         switch (args.NewState)
         {
            case TrackState.normal:
               if (args.OldState == TrackState.moving) { myDoActionOnTrackingEnd(this, args.IsByEscape); }
               break;

            case TrackState.resize: break;
            case TrackState.moving:
               myDoActionOnTrackingStart(this);
               break;

            default: throw new Crash();
         }
      }

      private void MyObservableChild_OnControlRemoved(Control control)
      {
         if (ReferenceEquals(PpCaptionControl, control))
         {
            PpCaptionControl.PpFormBound = null;
         }
      }

      private void MyObservableChild_OnControlAdded(Control control)
      {
         ///in case i'm adding a widget and control is not in tab-control mode
         if (control is GateDockWidgetCtrl && PpAssociatedTabCtrl == null)
         {
            myFormFeatureCustomCaptionResizeAndTrack.IsAeroSnapEnable = false;
         }
         else if (control is CustomCaptionCtrl cap && PpCaptionControl == null)
         {
            PpCaptionControl = cap;
            cap.PpFormBound = this;
         }

         if (PpMainFrm != null) { Icon = PpMainFrm.Icon; }
      }
   }
}
