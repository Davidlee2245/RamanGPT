using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D5 RID: 213
	[ExportCommandInfoProvider(50000.0)]
	internal sealed class DefaultTextEditorCommandInfoProvider : ICommandInfoProvider2, ICommandInfoProvider
	{
		// Token: 0x0600079A RID: 1946 RVA: 0x00022292 File Offset: 0x00020492
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			if (!(target is ITextView))
			{
				yield break;
			}
			yield return CommandShortcut.Create(Key.Back, TextEditorIds.BACKSPACE.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Back, TextEditorIds.BACKSPACE.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Tab, TextEditorIds.BACKTAB.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Next, TextEditorIds.BOTTOMLINE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Next, TextEditorIds.BOTTOMLINE_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Escape, TextEditorIds.CANCEL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.L, TextEditorIds.CUTLINE.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Delete, TextEditorIds.DELETE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.L, TextEditorIds.DELETELINE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Create(Key.Oem102), TextEditorIds.DELETEWHITESPACE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.Oem102), TextEditorIds.DELETEWHITESPACE.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Back, TextEditorIds.DELETEWORDLEFT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Delete, TextEditorIds.DELETEWORDRIGHT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Down, TextEditorIds.DOWN.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Down, TextEditorIds.DOWN_EXT.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Down, TextEditorIds.DOWN_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.End, TextEditorIds.END.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.End, TextEditorIds.END_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.End, TextEditorIds.EOL.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.End, TextEditorIds.EOL_EXT.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.End, TextEditorIds.EOL_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Home, TextEditorIds.BOL.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Home, TextEditorIds.BOL_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Oem6, TextEditorIds.GOTOBRACE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Oem6, TextEditorIds.GOTOBRACE_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.G, TextEditorIds.GOTOLINE.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Home, TextEditorIds.HOME.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Home, TextEditorIds.HOME_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Left, TextEditorIds.LEFT.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Left, TextEditorIds.LEFT_EXT.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Left, TextEditorIds.LEFT_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Down, TextEditorIds.MoveSelLinesDown.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Up, TextEditorIds.MoveSelLinesUp.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Return, TextEditorIds.OPENLINEABOVE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Return, TextEditorIds.OPENLINEBELOW.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Next, TextEditorIds.PAGEDN.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Next, TextEditorIds.PAGEDN_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Prior, TextEditorIds.PAGEUP.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Prior, TextEditorIds.PAGEUP_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Return, TextEditorIds.RETURN.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Right, TextEditorIds.RIGHT.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Right, TextEditorIds.RIGHT_EXT.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Right, TextEditorIds.RIGHT_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Down, TextEditorIds.SCROLLDN.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Up, TextEditorIds.SCROLLUP.ToCommandInfo());
			yield return CommandShortcut.Control(Key.A, TextEditorIds.SELECTALL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.W, TextEditorIds.SELECTCURRENTWORD.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.W, TextEditorIds.SELECTCURRENTWORD.ToCommandInfo());
			yield return CommandShortcut.Control(Key.U, TextEditorIds.SELLOWCASE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Create(Key.A), TextEditorIds.SELSWAPANCHOR.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.A), TextEditorIds.SELSWAPANCHOR.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Q, TextEditorIds.SELTABIFY.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Q, TextEditorIds.SELUNTABIFY.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.U, TextEditorIds.SELUPCASE.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Return, TextEditorIds.SmartBreakLine.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Tab, TextEditorIds.TAB.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Insert, TextEditorIds.TOGGLE_OVERTYPE_MODE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.D8, TextEditorIds.TOGGLEVISSPACE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.R), KeyInput.Control(Key.W), TextEditorIds.TOGGLEVISSPACE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Create(Key.S), TextEditorIds.TOGGLEVISSPACE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.S), TextEditorIds.TOGGLEVISSPACE.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Create(Key.W), TextEditorIds.TOGGLEWORDWRAP.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.W), TextEditorIds.TOGGLEWORDWRAP.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Right, TextEditorIds.COMPLETEWORD.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Space, TextEditorIds.COMPLETEWORD.ToCommandInfo());
			yield return CommandShortcut.CtrlAlt(Key.T, TextEditorIds.SHOWMEMBERLIST.ToCommandInfo());
			yield return CommandShortcut.Control(Key.J, TextEditorIds.SHOWMEMBERLIST.ToCommandInfo());
			yield return CommandShortcut.CtrlAlt(Key.Space, TextEditorIds.ToggleConsumeFirstCompletionMode.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Prior, TextEditorIds.TOPLINE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Prior, TextEditorIds.TOPLINE_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.T, TextEditorIds.TRANSPOSECHAR.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.T, TextEditorIds.TRANSPOSELINE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.T, TextEditorIds.TRANSPOSEWORD.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Up, TextEditorIds.UP.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Up, TextEditorIds.UP_EXT.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Up, TextEditorIds.UP_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Right, TextEditorIds.WORDNEXT.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Right, TextEditorIds.WORDNEXT_EXT.ToCommandInfo());
			yield return CommandShortcut.CtrlShiftAlt(Key.Right, TextEditorIds.WORDNEXT_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Left, TextEditorIds.WORDPREV.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Left, TextEditorIds.WORDPREV_EXT.ToCommandInfo());
			yield return CommandShortcut.CtrlShiftAlt(Key.Left, TextEditorIds.WORDPREV_EXT_COL.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.OemPeriod, TextEditorIds.ZoomIn.ToCommandInfo());
			yield return CommandShortcut.Control(Key.OemPlus, TextEditorIds.ZoomIn.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Add, TextEditorIds.ZoomIn.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.OemComma, TextEditorIds.ZoomOut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.OemMinus, TextEditorIds.ZoomOut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Subtract, TextEditorIds.ZoomOut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.D0, TextEditorIds.ZoomReset.ToCommandInfo());
			yield return CommandShortcut.Control(Key.NumPad0, TextEditorIds.ZoomReset.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.OemComma, TextEditorIds.DECREASEFILTER.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.OemPeriod, TextEditorIds.INCREASEFILTER.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.I), TextEditorIds.QUICKINFO.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.I), TextEditorIds.QUICKINFO.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Space, TextEditorIds.PARAMINFO.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.P), TextEditorIds.PARAMINFO.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.P), TextEditorIds.PARAMINFO.ToCommandInfo());
			yield break;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000222A4 File Offset: 0x000204A4
		public CommandInfo? CreateFromTextInput(object target, string text)
		{
			if (!(target is ITextView))
			{
				return null;
			}
			if (text.Length == 0 || (text.Length == 1 && (text[0] == '\u001b' || text[0] == '\b')))
			{
				return null;
			}
			return new CommandInfo?(TextEditorIds.TYPECHAR.ToCommandInfo(text));
		}
	}
}
