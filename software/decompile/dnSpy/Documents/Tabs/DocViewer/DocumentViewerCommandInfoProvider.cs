using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200060C RID: 1548
	[ExportCommandInfoProvider(47000.0)]
	internal sealed class DocumentViewerCommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x06002F98 RID: 12184 RVA: 0x000C014E File Offset: 0x000BE34E
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				yield break;
			}
			yield return CommandShortcut.Create(Key.Tab, TextReferenceIds.MoveToNextReference.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Tab, TextReferenceIds.MoveToPreviousReference.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Return, TextReferenceIds.FollowReference.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Return, TextReferenceIds.FollowReferenceNewTab.ToCommandInfo());
			yield break;
		}
	}
}
