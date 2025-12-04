using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200013B RID: 315
	[ExportCommandInfoProvider(47000.0)]
	internal sealed class ReplCommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x06000A24 RID: 2596 RVA: 0x0002EF0C File Offset: 0x0002D10C
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-ReplEditor"))
			{
				yield break;
			}
			yield return CommandShortcut.CtrlShift(Key.C, ReplIds.CopyCode.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Return, ReplIds.Submit.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Return, ReplIds.NewLineDontSubmit.ToCommandInfo());
			yield return CommandShortcut.Control(Key.L, ReplIds.ClearScreen.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Up, ReplIds.SelectPreviousCommand.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Down, ReplIds.SelectNextCommand.ToCommandInfo());
			yield return CommandShortcut.CtrlAlt(Key.Up, ReplIds.SelectSameTextPreviousCommand.ToCommandInfo());
			yield return CommandShortcut.CtrlAlt(Key.Down, ReplIds.SelectSameTextNextCommand.ToCommandInfo());
			yield break;
		}
	}
}
