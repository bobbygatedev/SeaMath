using Gate.Tools.Extensions;
using Gate.ToolsView.MenuCommand;

namespace Gate.ToolsView.TextCtrl
{
   /// <summary>
   /// Menu builder for Encoding submenu(s)
   /// </summary>
   public abstract class GateTextEncodingMenuBuilder : CmdMenuBuilder
   {
      public const string MENU_TEXT_ENCODING = "MENU_TEXT_ENCODING";
      public const string MENU_TITLE_DEFAULT = "Encoding";

      private GateTextEncodingInfo? myEncodingInfo;

      public GateTextEncodingMenuBuilder(string? id = null, string? refCaption = null) :
         base(id ?? MENU_TEXT_ENCODING, refCaption ?? MENU_TITLE_DEFAULT)
      {
      }
      
      protected abstract void myActionOnEncodingInfoChange(GateTextEncodingInfo? encodingInfo);

      public GateTextEncodingInfo? EncodingInfo
      {
         get => myEncodingInfo;

         set
         {
            myEncodingInfo = value;

            var all_cms = Object.NnOrCrash().AllCmds;
            var cmd_sel = all_cms.FirstOrDefault(c => c.Id == myEncodingInfo?.Id);

            foreach (var cmd in all_cms)
            {
               cmd.IsChecked = ReferenceEquals(cmd_sel,cmd);
            }

            myActionOnEncodingInfoChange(GateTextEncodingCatalog.All.FirstOrDefault(i => i.Id == cmd_sel?.Id));
         }
      }

      protected override void myCustomInit(CmdMenu cmdMenu)
      {
         foreach (var enc_inf in GateTextEncodingCatalog.Primary)
         {
            var cmd = new Cmd(enc_inf.Id, enc_inf.DisplayName);

            cmdMenu.AddCommand(cmd, false);
            cmd.Action = c => { EncodingInfo = enc_inf; };
         }

         cmdMenu.AddSeparator(false);

         foreach (var grp in GateTextEncodingCatalog.CharacterSets.GroupBy(i => i.Group))
         {
            var sub_men = new CmdMenu(false, grp.Key);

            cmdMenu.AddSubMenu(sub_men, false, grp.Key, grp.Key);

            foreach (var enc_inf in grp)
            {
               var cmd = new Cmd(enc_inf.Id, enc_inf.DisplayName);

               sub_men.AddCommand(cmd, false);
               cmd.Action = c => { EncodingInfo = enc_inf; };
            }
         }
      }

      protected override Image? myGetCmdImage(Cmd cmd) => null;
   }
}
