using static Gate.ToolsView.MenuCommand.CmdMenu;

namespace Gate.ToolsView.TextCtrl
{
   /// <summary>
   /// New line type.
   /// </summary>
   public enum GateTextNewLineType
   {
      /// <summary>
      /// Windows: \r\n
      /// </summary>
      [CmdDef(Caption = "CR + LF")]
      crlf = 0,

      /// <summary>
      /// Unix / Linux / modern macOS: \n
      /// </summary>
      [CmdDef(Caption = "LF")]
      lf = 1,

      /// <summary>
      /// Mac classic: \r
      /// </summary>
      [CmdDef(Caption = "CR")]
      cr = 2,
   }
}