namespace Gate.Dock.DockDocu
{
   partial class GateDockBinaryDocuCtrl
   {
      /// <summary> 
      /// Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary> 
      /// Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing)
      {
         if (disposing && (components != null))
         {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Component Designer generated code

      /// <summary> 
      /// Required method for Designer support - do not modify 
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         CtrlHexBox = new Be.Windows.Forms.HexBox();
         SuspendLayout();
         // 
         // CtrlHexBox
         // 
         CtrlHexBox.ColumnInfoVisible = true;
         CtrlHexBox.Dock = DockStyle.Fill;
         CtrlHexBox.Font = new Font("Consolas", 10F);
         CtrlHexBox.LineInfoVisible = true;
         CtrlHexBox.Location = new Point(0, 0);
         CtrlHexBox.Name = "CtrlHexBox";
         CtrlHexBox.ShadowSelectionColor = Color.FromArgb(100, 60, 188, 255);
         CtrlHexBox.Size = new Size(522, 361);
         CtrlHexBox.StringViewVisible = true;
         CtrlHexBox.TabIndex = 0;
         CtrlHexBox.VScrollBarVisible = true;
         CtrlHexBox.UseFixedBytesPerLine = true;
         // 
         // GateDockBinaryDocuCtrl
         // 
         AutoScaleDimensions = new SizeF(7F, 15F);
         AutoScaleMode = AutoScaleMode.Font;
         Controls.Add(CtrlHexBox);
         Name = "GateDockBinaryDocuCtrl";
         Size = new Size(522, 361);
         ResumeLayout(false);
      }

      #endregion

      private Be.Windows.Forms.HexBox CtrlHexBox;
   }
}
