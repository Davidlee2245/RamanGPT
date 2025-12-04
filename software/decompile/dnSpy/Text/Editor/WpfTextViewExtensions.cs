using System;
using System.Windows.Input;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200017D RID: 381
	internal static class WpfTextViewExtensions
	{
		// Token: 0x06000CCE RID: 3278 RVA: 0x0003B67B File Offset: 0x0003987B
		public static TextEditorPosition GetTextEditorPosition(this IWpfTextView textView, bool openedFromKeyboard)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (openedFromKeyboard)
			{
				return WpfTextViewExtensions.GetTextEditorPosition(textView);
			}
			return WpfTextViewExtensions.GetTextEditorPositionFromMouse(textView);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0003B69C File Offset: 0x0003989C
		private static TextEditorPosition GetTextEditorPosition(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new TextEditorPosition(textView.Caret.Position.VirtualBufferPosition);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003B6D0 File Offset: 0x000398D0
		private static TextEditorPosition GetTextEditorPositionFromMouse(IWpfTextView textView)
		{
			if (!textView.VisualElement.IsVisible)
			{
				return null;
			}
			MouseLocation loc = MouseLocation.Create(textView, new MouseEventArgs(Mouse.PrimaryDevice, 0), true);
			if (loc.Point.Y < textView.ViewportTop || loc.Point.Y >= textView.ViewportBottom)
			{
				return null;
			}
			if (loc.Point.X < textView.ViewportLeft || loc.Point.X >= textView.ViewportRight)
			{
				return null;
			}
			return new TextEditorPosition(loc.Position);
		}
	}
}
