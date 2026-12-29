using Gate.Tools;
using Gate.ToolsView.ControlFeature;
using Gate.ToolsView.ControlFeature.Extensions;
using Gate.ToolsView.Extensions;
using System.Drawing.Drawing2D;

namespace Gate.ToolsView.Extended
{
   /// <summary>
   /// Displays a coloured border and a transparent center.
   /// </summary>
   public partial class ExtendedRectMarkerForm : Form
   {
      private InnerFormAssociation myFormAssociation;
      private CtrlFeatureBorder myFeatureBorder;
      private int myTargetNum = 0;
      private readonly List<TargetType> myListTargets = new List<TargetType>();

      public ExtendedRectMarkerForm()
      {
         this.AddFeature<FormFeatureAlwaysOnTop>();
         this.AddFeature<FormFeatureTransparent>();
         this.AddFeature<CtrlFeatureMessageTransparent>();

         InitializeComponent();

         DoubleBuffered = true;
         SetStyle(ControlStyles.Selectable, false);
         SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
         FormBorderStyle = FormBorderStyle.None;

         myFeatureBorder = this.AddFeature<CtrlFeatureBorder>();
         myFeatureBorder.BorderColor = Color.Yellow;
         myFeatureBorder.BorderWidth = 5.0f;
         myFeatureBorder.BorderDashStyle = DashStyle.DashDot;

         Refresh();
         myFormAssociation = new InnerFormAssociation(this);
      }

      /// <summary>
      /// Represent a point inside marker used as target for any action
      /// </summary>
      public class TargetType
      {
         public TargetType(ExtendedRectMarkerForm parent, Rectangle rectangle)
         {
            Parent = parent;
            Rectangle = rectangle;
         }

         public ExtendedRectMarkerForm Parent { get; }

         public Rectangle Rectangle { get; }

         public Rectangle RectangleScreen => Parent.RectangleToScreen(Rectangle);

         public Color Color { get; set; } = Color.Red;

         public Bitmap? Image { get; set; }

         public object? Tag { get; set; }
      }

      private class InnerFormAssociation
      {
         private readonly ExtendedRectMarkerForm myMarkerForm;
         private Control? myAssociatedControl = null;
         private Form? myAssociatedParentForm = null;
         private Rectangle? myScreenRectangle = null;

         public InnerFormAssociation(ExtendedRectMarkerForm parent) => myMarkerForm = parent;

         public Control? AssociatedControl
         {
            get => myAssociatedControl;
            set
            {
               if (myAssociatedControl != value)
               {
                  if (value != null && myAssociatedControl != null) { throw new Gate.Tools.ToolsException("Already associated control!"); }
                  else if (value != null)
                  {
                     myAssociatedControl = value;
                     myAssociatedParentForm = value?.MthGetParentForm();

                     if (myAssociatedParentForm != null)
                     {
                        myAssociatedParentForm.FormClosed += (s, e) => myMarkerForm.Close();
                        myAssociatedParentForm.Resize += MyAssociatedForm_Resize;
                        myAssociatedParentForm.Move += MyAssociatedForm_Move;
                     }

                     if (myAssociatedControl != myAssociatedParentForm)
                     {
                        myAssociatedControl.Resize += MyAssociatedControl_Resize;
                        myAssociatedControl.Move += MyAssociatedControl_Move;
                     }

                     myMarkerForm.Show();
                     myMarkerForm.Owner = myAssociatedParentForm;
                     myAlignToDisplayScreen();
                  }
                  else { myDeAssociate(); }
               }
            }
         }

         public Rectangle? ScreenRectangle
         {
            get => myScreenRectangle;

            set
            {
               myScreenRectangle = value;
               myAlignToDisplayScreen();
            }
         }

         private void myDeAssociate()
         {
            (myAssociatedParentForm ?? throw new Crash()).Resize -= MyAssociatedForm_Resize;
            myAssociatedParentForm.Move -= MyAssociatedForm_Move;

            if (myAssociatedControl != myAssociatedParentForm)
            {
               (myAssociatedControl ?? throw new Crash()).Resize -= MyAssociatedControl_Resize;
               myAssociatedControl.Move -= MyAssociatedControl_Move;
            }

            myAssociatedParentForm = null;
            myAssociatedControl = null;
         }

         private void myAlignToDisplayScreen()
         {
            if (myAssociatedControl != null)
            {
               var cnt_loc = myAssociatedControl.Location;
               var cnt_siz = myAssociatedControl.DisplayRectangle.Size;

               if (myScreenRectangle.HasValue)
               {
                  cnt_loc = myScreenRectangle.Value.Location;
                  cnt_siz = myScreenRectangle.Value.Size;
               }

               myMarkerForm.Location = cnt_loc;
               myMarkerForm.Size = cnt_siz;
            }
         }

         private void MyAssociatedControl_Move(object? sender, EventArgs e) => myAlignToDisplayScreen();

         private void MyAssociatedControl_Resize(object? sender, EventArgs e) => myAlignToDisplayScreen();

         private void MyAssociatedForm_Move(object? sender, EventArgs e) => myAlignToDisplayScreen();

         private void MyAssociatedForm_Resize(object? sender, EventArgs e) => myAlignToDisplayScreen();
      }

      /// <summary>
      /// 
      /// </summary>
      public Control? PpAssociatedControl { get => myFormAssociation.AssociatedControl; set => myFormAssociation.AssociatedControl = value; }

      /// <summary>
      /// Rectangle inside the associated control
      /// </summary>
      public Rectangle? PpAssociatedControlScreenRectangle
      {
         get => myFormAssociation.ScreenRectangle;
         set => myFormAssociation.ScreenRectangle = value;
      }

      /// <summary>
      /// 
      /// </summary>
      public Color PpBorderColor { get => myFeatureBorder.BorderColor; set => myFeatureBorder.BorderColor = value; }

      /// <summary>
      /// 
      /// </summary>
      public float PpBorderWidth { get => myFeatureBorder.BorderWidth; set => myFeatureBorder.BorderWidth = value; }

      /// <summary>
      /// Width/Heigth of <see cref="TargetType.Rectangle"/>
      /// </summary>
      public int PpTargetSquareSize { get; set; } = 25;

      /// <summary>
      /// Marker target <see cref="TargetType"/>
      /// </summary>
      public TargetType[] PpTargets => myListTargets.ToArray();

      public int PpTargetNum
      {
         get => myTargetNum;

         set
         {
            value = Math.Max(0, value);

            myListTargets.Clear();

            if ((myTargetNum = value) > 0)
            {
               var ns = myTargetNum + 1;
               var sz = new Size(PpTargetSquareSize, PpTargetSquareSize);
               var hss = PpTargetSquareSize / 2;

               var dim = Width > Height ? Width : Height;
               var d = dim / (myTargetNum + 1);

               for (var i = 1; i <= myTargetNum; i++)
               {
                  var rc = Width > Height ?
                     new Rectangle(new Point(i * d - hss, Height / 2 - hss), sz) :
                     new Rectangle(new Point(Width / 2 - hss, i * d - hss), sz);

                  myListTargets.Add(new TargetType(this, rc));
               }
            }
         }
      }

      public Color PpTargetSquareColor { get; set; } = Color.Red;

      public float PpTargetSquarePenWidth { get; set; } = 4.0f;

      protected override void OnPaint(PaintEventArgs e)
      {
         base.OnPaint(e);

         var pen = new Pen(PpTargetSquareColor, PpTargetSquarePenWidth);

         foreach (var tgt in PpTargets)
         {
            if (tgt.Image != null)
            {
               e.Graphics.DrawImage(tgt.Image, tgt.Rectangle);
            }
            else
            {
               var rc = tgt.Rectangle;

               e.Graphics.DrawRectangle(pen, rc);
               e.Graphics.DrawLine(pen, new Point(rc.Left, rc.Top), new PointF(rc.Right, rc.Bottom));
               e.Graphics.DrawLine(pen, new Point(rc.Left, rc.Bottom), new PointF(rc.Right, rc.Top));
            }
         }
      }

      protected override void OnFormClosing(FormClosingEventArgs e)
      {
         myFeatureBorder.BorderColor = Color.Transparent;
         Refresh();

         base.OnFormClosing(e);
      }

      protected override void OnFormClosed(FormClosedEventArgs e)
      {
         PpAssociatedControl = null;

         base.OnFormClosed(e);
      }
   }
}
