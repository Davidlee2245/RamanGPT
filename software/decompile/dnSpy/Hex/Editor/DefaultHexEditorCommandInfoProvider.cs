using System;
using System.Collections.Generic;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000420 RID: 1056
	[ExportCommandInfoProvider(50000.0)]
	internal sealed class DefaultHexEditorCommandInfoProvider : ICommandInfoProvider2, ICommandInfoProvider
	{
		// Token: 0x0600230C RID: 8972 RVA: 0x00090A06 File Offset: 0x0008EC06
		public IEnumerable<CommandShortcut> GetCommandShortcuts(object target)
		{
			if (!(target is HexView))
			{
				yield break;
			}
			yield return CommandShortcut.Create(Key.Back, HexEditorIds.BACKSPACE.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Back, HexEditorIds.BACKSPACE.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Tab, HexEditorIds.BACKTAB.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Next, HexEditorIds.BOTTOMLINE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Next, HexEditorIds.BOTTOMLINE_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Escape, HexEditorIds.CANCEL.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Delete, HexEditorIds.DELETE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.L, HexEditorIds.DELETELINE.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Down, HexEditorIds.DOWN.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Down, HexEditorIds.DOWN_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.End, HexEditorIds.END.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.End, HexEditorIds.END_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.End, HexEditorIds.EOL.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.End, HexEditorIds.EOL_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Home, HexEditorIds.BOL.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Home, HexEditorIds.BOL_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Home, HexEditorIds.HOME.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Home, HexEditorIds.HOME_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Left, HexEditorIds.LEFT.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Left, HexEditorIds.LEFT_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Next, HexEditorIds.PAGEDN.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Next, HexEditorIds.PAGEDN_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Prior, HexEditorIds.PAGEUP.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Prior, HexEditorIds.PAGEUP_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Return, HexEditorIds.RETURN.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Right, HexEditorIds.RIGHT.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Right, HexEditorIds.RIGHT_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Down, HexEditorIds.SCROLLDN.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Up, HexEditorIds.SCROLLUP.ToCommandInfo());
			yield return CommandShortcut.Control(Key.A, HexEditorIds.SELECTALL.ToCommandInfo());
			yield return CommandShortcut.Control(Key.W, HexEditorIds.SELECTCURRENTWORD.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.W, HexEditorIds.SELECTCURRENTWORD.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Create(Key.A), HexEditorIds.SELSWAPANCHOR.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.A), HexEditorIds.SELSWAPANCHOR.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Tab, HexEditorIds.TAB.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Insert, HexEditorIds.TOGGLE_OVERTYPE_MODE.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Prior, HexEditorIds.TOPLINE.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Prior, HexEditorIds.TOPLINE_EXT.ToCommandInfo());
			yield return CommandShortcut.Create(Key.Up, HexEditorIds.UP.ToCommandInfo());
			yield return CommandShortcut.Shift(Key.Up, HexEditorIds.UP_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Right, HexEditorIds.WORDNEXT.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Right, HexEditorIds.WORDNEXT_EXT.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Left, HexEditorIds.WORDPREV.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Left, HexEditorIds.WORDPREV_EXT.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.OemPeriod, HexEditorIds.ZoomIn.ToCommandInfo());
			yield return CommandShortcut.Control(Key.OemPlus, HexEditorIds.ZoomIn.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Add, HexEditorIds.ZoomIn.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.OemComma, HexEditorIds.ZoomOut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.OemMinus, HexEditorIds.ZoomOut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.Subtract, HexEditorIds.ZoomOut.ToCommandInfo());
			yield return CommandShortcut.Control(Key.D0, HexEditorIds.ZoomReset.ToCommandInfo());
			yield return CommandShortcut.Control(Key.NumPad0, HexEditorIds.ZoomReset.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.OemComma, HexEditorIds.DECREASEFILTER.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.OemPeriod, HexEditorIds.INCREASEFILTER.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.I), HexEditorIds.QUICKINFO.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.I), HexEditorIds.QUICKINFO.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.C, HexEditorIds.CopyText.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.D8, HexEditorIds.CopyUtf8String.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.U, HexEditorIds.CopyUnicodeString.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.H, HexEditorIds.CopyCSharpArray.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.B, HexEditorIds.CopyVisualBasicArray.ToCommandInfo());
			yield return CommandShortcut.CtrlAlt(Key.O, HexEditorIds.CopyOffset.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.V, HexEditorIds.CopyValue.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.Q, HexEditorIds.CopyUInt32.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.O, HexEditorIds.CopyFileOffset.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.A, HexEditorIds.CopyAbsoluteFileOffset.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.R, HexEditorIds.CopyRVA.ToCommandInfo());
			yield return CommandShortcut.Control(Key.D8, HexEditorIds.PasteUtf8String.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.D8), HexEditorIds.PasteUtf8String7BitEncodedLengthPrefix.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.D8), HexEditorIds.PasteUtf8String7BitEncodedLengthPrefix.ToCommandInfo());
			yield return CommandShortcut.Control(Key.U, HexEditorIds.PasteUnicodeString.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Create(Key.U), HexEditorIds.PasteUnicodeString7BitEncodedLengthPrefix.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.K), KeyInput.Control(Key.U), HexEditorIds.PasteUnicodeString7BitEncodedLengthPrefix.ToCommandInfo());
			yield return CommandShortcut.Control(Key.B, HexEditorIds.PasteBlob.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.D, HexEditorIds.ShowAllBytes.ToCommandInfo());
			yield return CommandShortcut.Control(Key.D, HexEditorIds.ShowOnlySelectedBytes.ToCommandInfo());
			yield return CommandShortcut.Create(Key.F5, HexEditorIds.Refresh.ToCommandInfo());
			yield return CommandShortcut.CtrlShift(Key.A, HexEditorIds.SelectAllBytesBlock.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Up, HexEditorIds.MoveToPreviousValidStartEnd.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Up, HexEditorIds.MoveToPreviousValidStartEndExt.ToCommandInfo());
			yield return CommandShortcut.Alt(Key.Down, HexEditorIds.MoveToNextValidStartEnd.ToCommandInfo());
			yield return CommandShortcut.ShiftAlt(Key.Down, HexEditorIds.MoveToNextValidStartEndExt.ToCommandInfo());
			yield return CommandShortcut.Create(Key.F12, HexEditorIds.GoToCodeOrStructure.ToCommandInfo());
			yield return CommandShortcut.Control(Key.F12, HexEditorIds.FollowFieldValueReference.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.N), HexEditorIds.SelectNestedFile.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.F), HexEditorIds.SelectFile.ToCommandInfo());
			yield return CommandShortcut.Create(KeyInput.Control(Key.E), KeyInput.Control(Key.S), HexEditorIds.SelectStructure.ToCommandInfo());
			yield break;
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x00090A18 File Offset: 0x0008EC18
		public CommandInfo? CreateFromTextInput(object target, string text)
		{
			if (!(target is HexView))
			{
				return null;
			}
			if (text.Length == 0 || (text.Length == 1 && (text[0] == '\u001b' || text[0] == '\b')))
			{
				return null;
			}
			return new CommandInfo?(HexEditorIds.TYPECHAR.ToCommandInfo(text));
		}
	}
}
