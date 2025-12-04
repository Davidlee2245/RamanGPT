using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004CD RID: 1229
	[ExportCommandInfoProvider(49999.0)]
	internal sealed class CommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x060027E8 RID: 10216 RVA: 0x000A6A76 File Offset: 0x000A4C76
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			if (!(target is HexView))
			{
				yield break;
			}
			yield return CommandShortcut.Control(Key.G, HexCommandIds.GoToPositionAbsolute.ToCommandInfo());
			yield return CommandShortcut.Control(Key.M, HexCommandIds.GoToMetadataTable.ToCommandInfo());
			yield return CommandShortcut.Control(Key.L, HexCommandIds.Select.ToCommandInfo());
			yield return CommandShortcut.CtrlAlt(Key.S, HexCommandIds.SaveSelection.ToCommandInfo());
			yield return CommandShortcut.Control(Key.R, HexCommandIds.ToggleUseRelativePositions.ToCommandInfo());
			yield break;
		}
	}
}
