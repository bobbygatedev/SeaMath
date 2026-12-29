using Be.Windows.Forms;

namespace GateToolsViewTest;

public partial class BeHexForm : Form
{
   private HexBox hexBox;

   public BeHexForm()
   {
      InitializeComponent();

      hexBox = new HexBox
      {
         Dock = DockStyle.Fill,

         ReadOnly = false,
         StringViewVisible = true,
         LineInfoVisible = true,
         ColumnInfoVisible = true,

         UseFixedBytesPerLine = true,
         BytesPerLine = 16,

         VScrollBarVisible = true
      };

      panelEditor.Controls.Add(hexBox);
   }


   private void button1_Click(object sender, EventArgs e)
   {
      using var dlg = new OpenFileDialog();

      dlg.InitialDirectory = @"d:";

      if (dlg.ShowDialog() != DialogResult.OK)
         return;

      var provider = new DynamicFileByteProvider(dlg.FileName);

      hexBox.ByteProvider = provider;
   }
}