using Gate.Tools;
using Gate.Tools.Extensions;
using Gate.ToolsView.ControlFeature;
using Gate.ToolsView.Extended;
using Gate.ToolsView.Native;

namespace Gate.Dock
{
   public partial class GateDockMainForm
   {
      /// <summary>
      /// 
      /// </summary>
      private class InnerFloatingMovingHandler
      {
         private Control? myControlMovingFormIsOver = null;
         private InnerControlMovingOverStrategy[] myMovingOverStrategies;
         private InnerControlMovingOverStrategy? myCurrentMovingOverStrategy = null;
         private ExtendedRectMarkerForm? myMarkerForm = null;
         private Point? myLastCursorPos;

         public InnerFloatingMovingHandler(GateDockMainForm mainForm)
         {
            MainForm = mainForm;
            myMovingOverStrategies = [
               new InnerControlMovingOverStrategy.DocuTab(mainForm) ,
               new InnerControlMovingOverStrategy.WidgetGroup(mainForm) ,
               new InnerControlMovingOverStrategy.Widget(mainForm) ,
               new InnerControlMovingOverStrategy.DockAreaOnly(mainForm) ];
         }

         public GateDockMainForm MainForm { get; private set; }

         public GateDockFloatContainerForm? MovingForm { get; private set; } = null;

         public Control? ControlMovingFormIsOver => myControlMovingFormIsOver;

         public void SetControlMovingOver(Control? control, GateDockFloatContainerForm? floatContainerForm)
         {
            if (control != myControlMovingFormIsOver)
            {
               if (myControlMovingFormIsOver != null)
               {
                  myMarkerForm?.Dispose();
                  myMarkerForm = null;
               }

               myControlMovingFormIsOver = control;

               if (myControlMovingFormIsOver != null)
               {
                  myMarkerForm = new ExtendedRectMarkerForm();
                  myMarkerForm.PpAssociatedControl = control;
                  myMarkerForm.PpTargetSquareSize = 40;
               }
            }
         }

         public void OnNewFloatForm(GateDockFloatContainerForm floatForm)
         {
            if (floatForm.PpTrackState == FormFeatureCustomCaptionResizeAndTrack.TrackState.moving) { AnyForm_OnTrackingStart(floatForm); }
            else { floatForm.OnTrackingStart += AnyForm_OnTrackingStart; }

            floatForm.Move += AnyForm_Move;
            floatForm.OnTrackingEnd += AnyForm_OnTrackingStop;
            floatForm.FormClosed += AnyForm_FormClosed;
         }

         private void AnyForm_OnTrackingStop(object? sender, bool isByEscape)
         {
            if (!isByEscape)
            {
               var to_dck = ControlMovingFormIsOver;
               var tgt = to_dck != null && myLastCursorPos.HasValue ?
                  myMarkerForm.NnOrCrash().PpTargets.
                     FirstOrDefault(t => t.RectangleScreen.Contains(myLastCursorPos.Value)) :
                  null;

               if (to_dck != null && myLastCursorPos.HasValue && tgt != null)
               {
                  var str = myCurrentMovingOverStrategy.NnOrCrash();

                  str.Dock(to_dck, MovingForm.NnOrCrash(), myLastCursorPos.Value, tgt.NnOrCrash());
               }
            }

            myMarkerForm?.Dispose();
            myMarkerForm = null;
            SetControlMovingOver(null, MovingForm);
            MovingForm = null;
            myLastCursorPos = null;
         }

         private void AnyForm_OnTrackingStart(object? sender) => MovingForm = sender as GateDockFloatContainerForm;

         private void AnyForm_FormClosed(object? sender, FormClosedEventArgs e)
         {
            var frm = sender.ConvertOrCrash<GateDockFloatContainerForm>();

            MovingForm = null;
            myLastCursorPos = null;
            frm.Move -= AnyForm_Move;
            frm.FormClosed -= AnyForm_FormClosed;
            frm.OnTrackingStart -= AnyForm_OnTrackingStart;
            frm.OnTrackingEnd -= AnyForm_OnTrackingStop;
         }

         private void AnyForm_Move(object? sender, EventArgs e)
         {
            if (sender == MovingForm)
            {
               //screen curso position
               var scr_pos = Cursor.Position;
               var cwr_u_me = NativeZOrderHelper.GetControlWrapperUnderMe(MovingForm, scr_pos);
               var dck_ctr = null as Control;

               myCurrentMovingOverStrategy = null;

               if (cwr_u_me != null && cwr_u_me.WinFormControl != null)
               {
                  myCurrentMovingOverStrategy =
                     myMovingOverStrategies.FirstOrDefault(s =>
                     (dck_ctr = s.GetSelectControl(
                        cwr_u_me.WinFormControl, MovingForm.NnOrCrash(), scr_pos)) != null);
               }

               SetControlMovingOver(dck_ctr, MovingForm);
               myCurrentMovingOverStrategy?.MarkerMove(
                  myMarkerForm.NnOrCrash(),
                  ControlMovingFormIsOver.NnOrCrash(),
                  MovingForm.NnOrCrash(),
                  (myLastCursorPos = scr_pos).Value);
            }
         }
      }
   }
}