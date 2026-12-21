using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Gate.Tools.Text.Encode
{
   /// <summary>
   /// Compares <see cref="Encoding"/> by value, ignoring fallbacks and instance identity.
   /// Usable as IEqualityComparer (Dictionary/HashSet) and IComparer (Sort).
   /// </summary>
   public sealed class GateTextEncodingComparer : IEqualityComparer<Encoding>, IComparer<Encoding>
   {
      public static readonly GateTextEncodingComparer Identity = new(GateTextEncodingCompareMode.identity);
      public static readonly GateTextEncodingComparer CodePage = new(GateTextEncodingCompareMode.code_page);

      private readonly GateTextEncodingCompareMode myMode;

      public GateTextEncodingComparer(GateTextEncodingCompareMode mode = GateTextEncodingCompareMode.identity) => myMode = mode;

      public bool Equals(Encoding? x, Encoding? y)
      {
         if (ReferenceEquals(x, y)) { return true; }
         if (x is null || y is null) { return false; }
         if (x.CodePage != y.CodePage) { return false; }

         return myMode == GateTextEncodingCompareMode.code_page ||
            x.GetPreamble().AsSpan().SequenceEqual(y.GetPreamble());
      }

      public int GetHashCode([DisallowNull] Encoding obj)
      {
         if (myMode == GateTextEncodingCompareMode.code_page) { return obj.CodePage; }

         // Must be consistent with Equals: same code page + same preamble => same hash.
         var hc = new HashCode();

         hc.Add(obj.CodePage);
         hc.AddBytes(obj.GetPreamble());

         return hc.ToHashCode();
      }

      /// <summary>Order by code page, then by preamble length (without BOM first).</summary>
      public int Compare(Encoding? x, Encoding? y)
      {
         if (ReferenceEquals(x, y)) { return 0; }
         if (x is null) { return -1; }
         if (y is null) { return 1; }

         var c = x.CodePage.CompareTo(y.CodePage);

         if (c != 0 || myMode == GateTextEncodingCompareMode.code_page) { return c; }

         var px = x.GetPreamble();
         var py = y.GetPreamble();

         c = px.Length.CompareTo(py.Length);

         return c != 0 ? c : px.AsSpan().SequenceCompareTo(py);
      }

      /// <summary>
      /// True when both encodings produce the same bytes for the given text (BOM excluded).
      /// Useful to know whether changing encoding actually alters the file.
      /// </summary>
      public static bool SameBytesFor(string text, Encoding a, Encoding b) =>
         a.GetBytes(text).AsSpan().SequenceEqual(b.GetBytes(text));
   }
}