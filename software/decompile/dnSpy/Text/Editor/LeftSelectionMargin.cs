using System;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200011F RID: 287
	internal sealed class LeftSelectionMargin : WpfTextViewContainerMargin
	{
		// Token: 0x06000941 RID: 2369 RVA: 0x0002A0C8 File Offset: 0x000282C8
		public LeftSelectionMargin(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IWpfTextViewHost wpfTextViewHost, IEditorOperations editorOperations) : base(wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, "LeftSelection", false)
		{
			base.Cursor = Cursors.Arrow;
			this.wpfTextViewHost = wpfTextViewHost;
			if (editorOperations == null)
			{
				throw new ArgumentNullException("editorOperations");
			}
			this.editorOperations = editorOperations;
			wpfTextViewHost.TextView.ZoomLevelChanged += this.TextView_ZoomLevelChanged;
			base.Background = Brushes.Transparent;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002A12D File Offset: 0x0002832D
		private void TextView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			base.LayoutTransform = e.ZoomTransform;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002A13B File Offset: 0x0002833B
		protected override void DisposeInternal()
		{
			this.wpfTextViewHost.TextView.ZoomLevelChanged -= this.TextView_ZoomLevelChanged;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002A15C File Offset: 0x0002835C
		protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			if (base.CaptureMouse())
			{
				ITextViewLine line = MouseLocation.Create(this.wpfTextViewHost.TextView, e, false).TextViewLine;
				this.editorOperations.SelectLine(line, (Keyboard.Modifiers & ModifierKeys.Shift) > ModifierKeys.None);
				this.mouseCaptured = true;
				e.Handled = true;
				return;
			}
			base.OnMouseLeftButtonDown(e);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002A1B8 File Offset: 0x000283B8
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.mouseCaptured)
			{
				MouseLocation mouseLoc = MouseLocation.Create(this.wpfTextViewHost.TextView, e, false);
				ITextViewLine line = mouseLoc.TextViewLine;
				this.editorOperations.SelectLine(line, true);
				if (mouseLoc.Point.Y <= this.wpfTextViewHost.TextView.ViewportTop)
				{
					this.editorOperations.ScrollUpAndMoveCaretIfNecessary();
				}
				else if (mouseLoc.Point.Y >= this.wpfTextViewHost.TextView.ViewportBottom)
				{
					IWpfTextViewLine lastVisLine = this.wpfTextViewHost.TextView.TextViewLines.LastVisibleLine;
					if (!lastVisLine.IsLastDocumentLine() || lastVisLine.VisibilityState != VisibilityState.FullyVisible)
					{
						this.editorOperations.ScrollDownAndMoveCaretIfNecessary();
					}
				}
				e.Handled = true;
				return;
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002A285 File Offset: 0x00028485
		protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
		{
			if (this.mouseCaptured)
			{
				this.mouseCaptured = false;
				base.ReleaseMouseCapture();
				e.Handled = true;
				return;
			}
			base.OnMouseLeftButtonUp(e);
		}

		// Token: 0x0400030A RID: 778
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x0400030B RID: 779
		private readonly IEditorOperations editorOperations;

		// Token: 0x0400030C RID: 780
		private bool mouseCaptured;
	}
}
