using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;

namespace dnSpy.Commands
{
	// Token: 0x020006D3 RID: 1747
	[ExportCommandInfoProvider(100000.0)]
	internal sealed class DefaultCommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x060034BA RID: 13498 RVA: 0x000D3235 File Offset: 0x000D1435
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			yield return CommandShortcut.Control(Key.Z, StandardIds.Undo.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Back, StandardIds.Undo.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Y, StandardIds.Redo.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Z, StandardIds.Redo.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Back, StandardIds.Redo.ToCommandInfo());
			yield return CommandShortcut.Control(Key.X, StandardIds.Cut.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Delete, StandardIds.Cut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.C, StandardIds.Copy.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Insert, StandardIds.Copy.ToCommandInfo());
			yield return CommandShortcut.Control(Key.V, StandardIds.Paste.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Insert, StandardIds.Paste.ToCommandInfo());
			yield return CommandShortcut.Control(Key.F, StandardIds.Find.ToCommandInfo());
			yield return CommandShortcut.Control(Key.H, StandardIds.Replace.ToCommandInfo());
			yield return CommandShortcut.Control(Key.I, StandardIds.IncrementalSearchForward.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.I, StandardIds.IncrementalSearchBackward.ToCommandInfo());
			yield return CommandShortcut.Create(Key.F3, StandardIds.FindNext.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.F3, StandardIds.FindPrevious.ToCommandInfo());
			yield return CommandShortcut.Control(Key.F3, StandardIds.FindNextSelected.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.F3, StandardIds.FindPreviousSelected.ToCommandInfo());
			yield break;
		}
	}
}
