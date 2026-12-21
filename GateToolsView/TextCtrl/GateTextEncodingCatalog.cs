using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Gate.ToolsView.TextCtrl
{
   /// <summary>
   /// Forces static class init
   /// </summary>
   internal static class EncodingProviderBootstrap
   {
      [ModuleInitializer]
      internal static void Init() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
   }

   /// <summary>
   /// Catalog of text encodings exposed to the user, for "Reopen with encoding" and "Convert to encoding".
   /// </summary>
   public static class GateTextEncodingCatalog
   {
      static GateTextEncodingCatalog()
      {
         // Since .NET Core legacy code pages (1252, 932, 936...) are not available without this provider.
         Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
      }

      /// <summary>
      /// System ANSI code page. Beware: in .NET Core+ Encoding.Default is UTF-8, not the system ANSI.
      /// </summary>
      public static Encoding Ansi { get; } = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage);

      private static GateTextEncodingInfo Cp(string group, string name, int codePage) =>
         new($"cp{codePage}", name, group, () => Encoding.GetEncoding(codePage));

      /// <summary>
      /// Unicode encodings plus ANSI: shown at the top level of the menu, without a script group.
      /// </summary>
      public static readonly GateTextEncodingInfo[] Primary =
      [
         new("ansi", "ANSI", null, () => Ansi),
         new("utf8", "UTF-8", null, () => new UTF8Encoding(false)),
         new("utf8bom", "UTF-8 with BOM", null, () => new UTF8Encoding(true)),
         new("utf16le", "UTF-16 LE (with BOM)", null, () => new UnicodeEncoding(false, true)),
         new("utf16be", "UTF-16 BE (with BOM)", null, () => new UnicodeEncoding(true, true)),
      ];

      /// <summary>
      /// Legacy single-byte and CJK multibyte encodings, grouped by script/language.
      /// Meaningful mainly for "Reopen with encoding".
      /// </summary>
      public static readonly GateTextEncodingInfo[] CharacterSets =
      [
         Cp("Western European", "Windows-1252", 1252),
         Cp("Western European", "ISO-8859-1 (Latin-1)", 28591),
         Cp("Western European", "ISO-8859-15 (Latin-9, with €)", 28605),
         Cp("Western European", "OEM 850 (Multilingual Latin)", 850),
         Cp("Western European", "OEM 437 (US)", 437),

         Cp("Central European", "Windows-1250", 1250),
         Cp("Central European", "ISO-8859-2", 28592),

         Cp("Cyrillic", "Windows-1251", 1251),
         Cp("Cyrillic", "KOI8-R", 20866),
         Cp("Cyrillic", "KOI8-U", 21866),
         Cp("Cyrillic", "ISO-8859-5", 28595),
         Cp("Cyrillic", "OEM 866", 866),

         Cp("Greek", "Windows-1253", 1253),
         Cp("Greek", "ISO-8859-7", 28597),

         Cp("Turkish", "Windows-1254", 1254),

         Cp("Hebrew", "Windows-1255", 1255),

         Cp("Arabic", "Windows-1256", 1256),
         Cp("Arabic", "ISO-8859-6", 28596),

         Cp("Baltic", "Windows-1257", 1257),
         Cp("Baltic", "ISO-8859-4", 28594),

         Cp("Vietnamese", "Windows-1258", 1258),

         Cp("Thai", "Windows-874", 874),

         Cp("Japanese", "Shift-JIS", 932),
         Cp("Japanese", "EUC-JP", 51932),
         Cp("Japanese", "ISO-2022-JP", 50220),

         Cp("Simplified Chinese", "GBK", 936),
         Cp("Simplified Chinese", "GB18030", 54936),

         Cp("Traditional Chinese", "Big5", 950),

         Cp("Korean", "EUC-KR", 949),
      ];

      /// <summary>
      /// Reduced set for "Convert to": converting to an 8-bit code page loses data
      /// when the text contains characters outside its alphabet.
      /// </summary>
      public static readonly GateTextEncodingInfo[] ConvertTargets =
         [.. Primary, Cp("Western European", "Windows-1252", 1252)];

      /// <summary>
      /// 
      /// </summary>
      public static GateTextEncodingInfo[] All { get; } = Primary.Concat(CharacterSets).ToArray();

      /// <summary>
      /// Compares two encodings, also telling apart UTF-8 with/without BOM (same CodePage).
      /// </summary>
      public static bool Same(Encoding a, Encoding b) =>
         a.CodePage == b.CodePage && a.GetPreamble().Length == b.GetPreamble().Length;

      public static string DisplayNameOf(Encoding enc) =>
         All.FirstOrDefault(i => Same(i.Encoding, enc))?.DisplayName ?? enc.EncodingName;

      public static GateTextEncodingInfo? FindById(string id) =>
         All.FirstOrDefault(i => i.Id == id);

      /// <summary>
      /// Checks whether the text can be represented in the encoding
      /// (e.g. Cyrillic text in Windows-1252 cannot).
      /// </summary>
      public static bool CanEncode(string text, Encoding enc, out int badIndex)
      {
         var strict = Encoding.GetEncoding(enc.CodePage, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

         try { strict.GetByteCount(text); badIndex = -1; return true; }
         catch (EncoderFallbackException ex) { badIndex = ex.Index; return false; }
      }
   }
}