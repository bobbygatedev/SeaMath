namespace Gate.Tools.Text.Encode
{
   public enum GateTextEncodingCompareMode
   {
      /// <summary>CodePage + preamble (BOM). UTF-8 with BOM != UTF-8 without BOM.</summary>
      identity = 0,

      /// <summary>CodePage only. UTF-8 with BOM == UTF-8 without BOM.</summary>
      code_page = 1,
   }
}