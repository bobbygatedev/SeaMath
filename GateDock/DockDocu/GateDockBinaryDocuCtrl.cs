using Be.Windows.Forms;
using Gate.Dock.DockTab;
using Gate.Tools.Extensions;
using Gate.ToolsView.FileChange;

namespace Gate.Dock.DockDocu
{
   /// <summary>
   /// Provides a control for opening, editing, and saving binary documents.
   /// </summary>
   public partial class GateDockBinaryDocuCtrl : GateDockTabPageCtrl, IGateDockDocu
   {
      private string? myDocuPath;

      public event EventHandler? OnDocuPathChange;

      private readonly FileChangeObserver myFileChangeObserver = new FileChangeObserver();
      private string? myDocuName = "";
      private InnerUndoByteProvider? myUndoByteProvider;

      public GateDockBinaryDocuCtrl()
      {
         InitializeComponent();
         Disposed += (_, _) => CloseProvider();
      }

      private sealed class InnerUndoByteProvider : IByteProvider, IDisposable
      {
         private sealed record Edit(long Index, byte[] OldBytes, byte[] NewBytes);

         private readonly Stack<Edit> myUndo = new();
         private readonly Stack<Edit> myRedo = new();
         private DynamicFileByteProvider myInner;
         private Edit? mySavedEdit;
         private bool myForceModified;

         public event EventHandler? LengthChanged;
         public event EventHandler? Changed;

         public InnerUndoByteProvider(DynamicFileByteProvider inner)
         {
            myInner = inner;
            Attach();
         }

         public long Length => myInner.Length;
         public bool CanUndo => myUndo.Count > 0;
         public bool CanRedo => myRedo.Count > 0;
         public bool IsModified => myForceModified || TopEdit != mySavedEdit;

         private Edit? TopEdit => myUndo.TryPeek(out var edit) ? edit : null;

         public byte ReadByte(long index) => myInner.ReadByte(index);
         public bool SupportsWriteByte() => myInner.SupportsWriteByte();
         public bool SupportsInsertBytes() => myInner.SupportsInsertBytes();
         public bool SupportsDeleteBytes() => myInner.SupportsDeleteBytes();
         public bool HasChanges() => myInner.HasChanges();

         public void WriteByte(long index, byte value)
         {
            var old = myInner.ReadByte(index);
            if (old == value) { return; }

            Record(new Edit(index, new[] { old }, new[] { value }));
            myInner.WriteByte(index, value);
         }

         public void InsertBytes(long index, byte[] bs)
         {
            if (bs.Length == 0) { return; }

            Record(new Edit(index, Array.Empty<byte>(), (byte[])bs.Clone()));
            myInner.InsertBytes(index, bs);
         }

         public void DeleteBytes(long index, long length)
         {
            if (length <= 0) { return; }

            var old = new byte[length];
            for (long i = 0; i < length; i++) { old[i] = myInner.ReadByte(index + i); }

            Record(new Edit(index, old, Array.Empty<byte>()));
            myInner.DeleteBytes(index, length);
         }

         /// <returns>The position of the reverted edit, or null if there is nothing to undo.</returns>
         public long? Undo()
         {
            if (!myUndo.TryPop(out var edit)) { return null; }

            myRedo.Push(edit);
            Replace(edit.Index, edit.NewBytes, edit.OldBytes);
            return edit.Index;
         }

         /// <returns>The position of the restored edit, or null if there is nothing to redo.</returns>
         public long? Redo()
         {
            if (!myRedo.TryPop(out var edit)) { return null; }

            myUndo.Push(edit);
            Replace(edit.Index, edit.OldBytes, edit.NewBytes);
            return edit.Index;
         }

         public void ApplyChanges()
         {
            myInner.ApplyChanges();
            MarkSaved();
         }

         public void MarkSaved()
         {
            mySavedEdit = TopEdit;
            myForceModified = false;
         }

         public void MarkModified() => myForceModified = true;

         /// <summary>Switches to another file with the same content, keeping the undo history.</summary>
         public void ChangeSource(DynamicFileByteProvider inner)
         {
            Detach();
            myInner.Dispose();
            myInner = inner;
            Attach();
            MarkSaved();
         }

         public void Dispose()
         {
            Detach();
            myInner.Dispose();
         }

         private void Record(Edit edit)
         {
            myUndo.Push(edit);
            myRedo.Clear();
         }

         private void Replace(long index, byte[] current, byte[] replacement)
         {
            // Same size: overwrite in place, so the length does not change
            if (current.Length == replacement.Length)
            {
               for (var i = 0; i < replacement.Length; i++) { myInner.WriteByte(index + i, replacement[i]); }
               return;
            }

            if (current.Length > 0) { myInner.DeleteBytes(index, current.Length); }
            if (replacement.Length > 0) { myInner.InsertBytes(index, replacement); }
         }

         private void Attach()
         {
            myInner.Changed += OnInnerChanged;
            myInner.LengthChanged += OnInnerLengthChanged;
         }

         private void Detach()
         {
            myInner.Changed -= OnInnerChanged;
            myInner.LengthChanged -= OnInnerLengthChanged;
         }

         private void OnInnerChanged(object? sender, EventArgs e) => Changed?.Invoke(this, e);
         private void OnInnerLengthChanged(object? sender, EventArgs e) => LengthChanged?.Invoke(this, e);
      }


      public string? PpDocuPath
      {
         get => myDocuPath;
         set
         {
            if (!value.IsBlank()) { PpDocuName = Path.GetFileName(value); }

            var new_ph = value.ExtTrim();
            var is_cng = !string.Equals(myDocuPath, new_ph, StringComparison.OrdinalIgnoreCase);

            myFileChangeObserver.FilePath = myDocuPath = new_ph;

            if (is_cng) { OnDocuPathChange?.Invoke(this, EventArgs.Empty); }
         }
      }

      public string? PpDocuName
      {
         get => myDocuName;
         set
         {
            myDocuName = value;
            PpTitle = PpDocuName;
         }
      }

      public bool PpIsReadOnly { get => CtrlHexBox.ReadOnly; set => CtrlHexBox.ReadOnly = value; }

      public bool PpIsModified
      {
         get => myUndoByteProvider?.IsModified ?? false;
         set
         {
            if (value) { myUndoByteProvider?.MarkModified(); }
            else { myUndoByteProvider?.MarkSaved(); }
         }
      }

      public bool PpIsDocuNotEmpty => CtrlHexBox.ByteProvider != null;

      public void MthOpenFile(string path)
      {
         if (!File.Exists(path)) { return; }

         // Release the previous file first (it may be the same one)
         CloseProvider();

         myUndoByteProvider = new InnerUndoByteProvider(new DynamicFileByteProvider(path));

         PpDocuPath = path;

         CtrlHexBox.ByteProvider = myUndoByteProvider;
         PpIsReadOnly = myFileChangeObserver.IsReadOnly;
      }

      public void MthSaveFile(string path)
      {
         if (myUndoByteProvider == null) { return; }

         var sam_pth = IsCurrentPath(path);
         
         if (sam_pth && PpIsReadOnly)
         {
            throw new InvalidOperationException($"The file is read-only: {path}");
         }

         // Stop observing, so that our own writing is not reported as an external change
         myFileChangeObserver.FilePath = null;

         try
         {
            if (sam_pth)
            {
               myUndoByteProvider.ApplyChanges();
            }
            else
            {
               WriteTo(path);
               myUndoByteProvider.ChangeSource(new DynamicFileByteProvider(path));
               PpDocuPath = path;
            }
         }
         finally
         {
            myFileChangeObserver.FilePath = myDocuPath;
         }

         if (!sam_pth) { PpIsReadOnly = myFileChangeObserver.IsReadOnly; }

         CtrlHexBox.Invalidate();
      }

      public void MthSaveFileCopy(string path)
      {
         if (myUndoByteProvider == null) { return; }

         // A "copy" onto the open file is a normal save
         if (IsCurrentPath(path)) { MthSaveFile(path); }
         else { WriteTo(path); }
      }

      public void MthSelectAll()
      {
         if (myUndoByteProvider == null) { return; }

         CtrlHexBox.Select(0, myUndoByteProvider.Length);
         CtrlHexBox.Focus();
      }

      public void MthUndo()
      {
         if (myUndoByteProvider == null || PpIsReadOnly) { return; }

         ShowPosition(myUndoByteProvider.Undo());
      }

      public void MthRedo()
      {
         if (myUndoByteProvider == null || PpIsReadOnly) { return; }

         ShowPosition(myUndoByteProvider.Redo());
      }

      private void ShowPosition(long? index)
      {
         if (index == null || myUndoByteProvider == null) { return; }

         CtrlHexBox.Select(Math.Min(index.Value, myUndoByteProvider.Length), 0);
         CtrlHexBox.ScrollByteIntoView();
         CtrlHexBox.Invalidate();
      }

      private bool IsCurrentPath(string path) =>
         !myDocuPath.IsBlank() &&
         string.Equals(Path.GetFullPath(path), Path.GetFullPath(myDocuPath!), StringComparison.OrdinalIgnoreCase);

      private void WriteTo(string path)
      {
         // Write to a temporary file first: a failure does not damage an existing target
         var tmp_pth = $"{path}.{Guid.NewGuid().ToString("N")}.tmp";

         try
         {
            using (var str = new FileStream(tmp_pth, FileMode.CreateNew, FileAccess.Write))
            {
               var buf = new byte[64 * 1024];
               var cnt = 0;

               for (long i = 0; i < myUndoByteProvider!.Length; i++)
               {
                  buf[cnt++] = myUndoByteProvider.ReadByte(i);

                  if (cnt == buf.Length)
                  {
                     str.Write(buf, 0, cnt);
                     cnt = 0;
                  }
               }

               str.Write(buf, 0, cnt);
            }

            File.Move(tmp_pth, path, true);
         }
         finally
         {
            if (File.Exists(tmp_pth)) { File.Delete(tmp_pth); }
         }
      }

      private void CloseProvider()
      {
         CtrlHexBox.ByteProvider = null;
         myUndoByteProvider?.Dispose();
         myUndoByteProvider = null;
      }
   }
}
