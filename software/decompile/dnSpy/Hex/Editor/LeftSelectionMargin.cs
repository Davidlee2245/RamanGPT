using System;
using System.Windows.Input;
using System.Windows.Media;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Operations;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200045D RID: 1117
	internal sealed class LeftSelectionMargin : WpfHexViewContainerMargin
	{
		// Token: 0x06002561 RID: 9569 RVA: 0x0009DA28 File Offset: 0x0009BC28
		public LeftSelectionMargin(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, WpfHexViewHost wpfHexViewHost, HexEditorOperations editorOperations) : base(wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost, "hex-LeftSelection", false)
		{
			this.VisualElement.Cursor = Cursors.Arrow;
			this.wpfHexViewHost = wpfHexViewHost;
			if (editorOperations == null)
			{
				throw new ArgumentNullException("editorOperations");
			}
			this.editorOperations = editorOperations;
			wpfHexViewHost.HexView.ZoomLevelChanged += this.HexView_ZoomLevelChanged;
			base.Grid.Background = Brushes.Transparent;
			this.VisualElement.MouseLeftButtonDown += this.VisualElement_MouseLeftButtonDown;
			this.VisualElement.MouseLeftButtonUp += this.VisualElement_MouseLeftButtonUp;
			this.VisualElement.MouseMove += this.VisualElement_MouseMove;
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x0009DADC File Offset: 0x0009BCDC
		private void HexView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			this.VisualElement.LayoutTransform = e.ZoomTransform;
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x0009DAF0 File Offset: 0x0009BCF0
		protected override void DisposeCore()
		{
			this.wpfHexViewHost.HexView.ZoomLevelChanged -= this.HexView_ZoomLevelChanged;
			this.VisualElement.MouseLeftButtonDown -= this.VisualElement_MouseLeftButtonDown;
			this.VisualElement.MouseLeftButtonUp -= this.VisualElement_MouseLeftButtonUp;
			this.VisualElement.MouseMove -= this.VisualElement_MouseMove;
			base.DisposeCore();
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0009DB64 File Offset: 0x0009BD64
		private void VisualElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (this.VisualElement.CaptureMouse())
			{
				HexViewLine line = HexMouseLocation.Create(this.wpfHexViewHost.HexView, e, false).HexViewLine;
				this.editorOperations.SelectLine(line, (Keyboard.Modifiers & ModifierKeys.Shift) > ModifierKeys.None);
				this.mouseCaptured = true;
				e.Handled = true;
				return;
			}
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x0009DBBC File Offset: 0x0009BDBC
		private void VisualElement_MouseMove(object sender, MouseEventArgs e)
		{
			if (this.mouseCaptured)
			{
				HexMouseLocation mouseLoc = HexMouseLocation.Create(this.wpfHexViewHost.HexView, e, false);
				HexViewLine line = mouseLoc.HexViewLine;
				this.editorOperations.SelectLine(line, true);
				if (mouseLoc.Point.Y <= this.wpfHexViewHost.HexView.ViewportTop)
				{
					this.editorOperations.ScrollUpAndMoveCaretIfNecessary();
				}
				else if (mouseLoc.Point.Y >= this.wpfHexViewHost.HexView.ViewportBottom)
				{
					HexViewLine lastVisLine = this.wpfHexViewHost.HexView.HexViewLines.LastVisibleLine;
					if (!lastVisLine.IsLastDocumentLine() || lastVisLine.VisibilityState != VisibilityState.FullyVisible)
					{
						this.editorOperations.ScrollDownAndMoveCaretIfNecessary();
					}
				}
				e.Handled = true;
				return;
			}
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x0009DC82 File Offset: 0x0009BE82
		private void VisualElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mouseCaptured)
			{
				this.mouseCaptured = false;
				this.VisualElement.ReleaseMouseCapture();
				e.Handled = true;
				return;
			}
		}

		// Token: 0x04000E78 RID: 3704
		private readonly WpfHexViewHost wpfHexViewHost;

		// Token: 0x04000E79 RID: 3705
		private readonly HexEditorOperations editorOperations;

		// Token: 0x04000E7A RID: 3706
		private bool mouseCaptured;
	}
}
