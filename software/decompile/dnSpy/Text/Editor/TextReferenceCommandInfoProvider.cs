using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200015E RID: 350
	[ExportCommandInfoProvider(48000.0)]
	internal sealed class TextReferenceCommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x06000B96 RID: 2966 RVA: 0x00035E5B File Offset: 0x0003405B
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("ANALYZABLE"))
			{
				yield break;
			}
			yield return CommandShortcut.CtrlShift(Key.Down, TextReferenceIds.MoveToNextReference.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Up, TextReferenceIds.MoveToPreviousReference.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Down, TextReferenceIds.MoveToNextDefinition.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Up, TextReferenceIds.MoveToPreviousDefinition.ToCommandInfo());
			yield return CommandShortcut.Create(Key.F12, TextReferenceIds.FollowReference.ToCommandInfo());
			yield return CommandShortcut.Control(Key.F12, TextReferenceIds.FollowReferenceNewTab.ToCommandInfo());
			yield break;
		}
	}
}
