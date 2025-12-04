using System;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000461 RID: 1121
	internal sealed class OffsetHexMouseProcessor : HexMouseProcessor
	{
		// Token: 0x0600256E RID: 9582 RVA: 0x0009DD31 File Offset: 0x0009BF31
		public OffsetHexMouseProcessor(OffsetCursorProvider offsetCursorProvider, WpfHexView wpfHexView)
		{
			if (offsetCursorProvider == null)
			{
				throw new ArgumentNullException("offsetCursorProvider");
			}
			this.offsetCursorProvider = offsetCursorProvider;
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x0009DD65 File Offset: 0x0009BF65
		private HexMouseLocation GetMouseLocation(MouseEventArgs e)
		{
			return HexMouseLocation.Create(this.wpfHexView, e, false);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x0009DD74 File Offset: 0x0009BF74
		public override void PostprocessMouseMove(MouseEventArgs e)
		{
			this.UpdateMouse(e);
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x0009DD7D File Offset: 0x0009BF7D
		public override void PostprocessMouseEnter(MouseEventArgs e)
		{
			this.UpdateMouse(e);
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x0009DD88 File Offset: 0x0009BF88
		private void UpdateMouse(MouseEventArgs e)
		{
			if (!this.wpfHexView.BufferLines.ShowOffset)
			{
				return;
			}
			HexMouseLocation loc = this.GetMouseLocation(e);
			if (this.wpfHexView.BufferLines.OffsetSpan.Contains(loc.Position))
			{
				this.offsetCursorProvider.CursorInfo = new HexCursorInfo(Cursors.Arrow, PredefinedHexCursorPriorities.Offset);
				return;
			}
			this.ResetCursorInfo();
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x0009DDF4 File Offset: 0x0009BFF4
		private void ResetCursorInfo()
		{
			this.offsetCursorProvider.CursorInfo = default(HexCursorInfo);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x0009DE15 File Offset: 0x0009C015
		public override void PostprocessMouseLeave(MouseEventArgs e)
		{
			this.ResetCursorInfo();
		}

		// Token: 0x04000E80 RID: 3712
		private readonly OffsetCursorProvider offsetCursorProvider;

		// Token: 0x04000E81 RID: 3713
		private readonly WpfHexView wpfHexView;
	}
}
