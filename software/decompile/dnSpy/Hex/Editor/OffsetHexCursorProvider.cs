using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000463 RID: 1123
	internal sealed class OffsetHexCursorProvider : HexCursorProvider
	{
		// Token: 0x140000AF RID: 175
		// (add) Token: 0x06002577 RID: 9591 RVA: 0x0009DE40 File Offset: 0x0009C040
		// (remove) Token: 0x06002578 RID: 9592 RVA: 0x0009DE78 File Offset: 0x0009C078
		public override event EventHandler CursorInfoChanged;

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002579 RID: 9593 RVA: 0x0009DEAD File Offset: 0x0009C0AD
		public override HexCursorInfo CursorInfo
		{
			get
			{
				return this.offsetCursorProvider.CursorInfo;
			}
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x0009DEBA File Offset: 0x0009C0BA
		public OffsetHexCursorProvider(OffsetCursorProvider offsetCursorProvider)
		{
			if (offsetCursorProvider == null)
			{
				throw new ArgumentNullException("offsetCursorProvider");
			}
			this.offsetCursorProvider = offsetCursorProvider;
			offsetCursorProvider.CursorInfoChanged += this.OffsetCursorProvider_CursorInfoChanged;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x0009DEEA File Offset: 0x0009C0EA
		private void OffsetCursorProvider_CursorInfoChanged(object sender, EventArgs e)
		{
			EventHandler cursorInfoChanged = this.CursorInfoChanged;
			if (cursorInfoChanged == null)
			{
				return;
			}
			cursorInfoChanged(this, EventArgs.Empty);
		}

		// Token: 0x04000E84 RID: 3716
		private readonly OffsetCursorProvider offsetCursorProvider;
	}
}
