using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000134 RID: 308
	[ExportCommandInfoProvider(47000.0)]
	internal sealed class OutputTextPaneCommandInfoProvider : ICommandInfoProvider
	{
		// Token: 0x060009ED RID: 2541 RVA: 0x0002DD28 File Offset: 0x0002BF28
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-OutputTextPane"))
			{
				yield break;
			}
			yield return CommandShortcut.Control(Key.L, OutputTextPaneIds.ClearAll.ToCommandInfo());
			yield break;
		}
	}
}
