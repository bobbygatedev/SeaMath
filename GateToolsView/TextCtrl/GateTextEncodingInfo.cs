using System.Text;

namespace Gate.ToolsView.TextCtrl
{
   /// <summary>
   /// Describes an encoding exposed to the user.
   /// </summary>
   /// <param name="Id">Stable identifier, to be used for persistence (unlike WebName it distinguishes BOM / no BOM).</param>
   /// <param name="DisplayName">Name shown in menus.</param>
   /// <param name="Group">Script/language group, or null for Unicode encodings (which are not tied to any script).</param>
   /// <param name="Factory">Creates the Encoding instance.</param>
   public sealed record GateTextEncodingInfo(string Id, string DisplayName, string? Group, Func<Encoding> Factory)
   {
      public Encoding Encoding { get; } = Factory();
   }
}