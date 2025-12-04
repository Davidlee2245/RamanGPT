using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000717 RID: 1815
	[ExportCommandInfoProvider(46000.0)]
	internal sealed class DocumentViewerCommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x060036F9 RID: 14073 RVA: 0x000D7CD1 File Offset: 0x000D5ED1
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				yield break;
			}
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.W), BookmarkIds.ShowBookmarkWindow.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.L), BookmarkIds.ClearBookmarks.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Control(Key.C), BookmarkIds.ClearBookmarks.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Create(Key.C), BookmarkIds.ClearBookmarks.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.F2, BookmarkIds.ClearBookmarks.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Control(Key.E), BookmarkIds.EnableBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Create(Key.E), BookmarkIds.EnableBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.K), BookmarkIds.ToggleBookmark.ToCommandInfo());
			yield return CommandShortcut.Control(Key.F2, BookmarkIds.ToggleBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Control(Key.T), BookmarkIds.ToggleBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Create(Key.T), BookmarkIds.ToggleBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.T), BookmarkIds.ToggleBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.T), BookmarkIds.ToggleBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(Key.F2, BookmarkIds.NextBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.N), BookmarkIds.NextBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.N), BookmarkIds.NextBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Control(Key.N), BookmarkIds.NextBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Create(Key.N), BookmarkIds.NextBookmark.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.F2, BookmarkIds.PreviousBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.P), BookmarkIds.PreviousBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.P), BookmarkIds.PreviousBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Control(Key.P), BookmarkIds.PreviousBookmark.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.B), KeyInput.Create(Key.P), BookmarkIds.PreviousBookmark.ToCommandInfo());
			yield break;
		}
	}
}
