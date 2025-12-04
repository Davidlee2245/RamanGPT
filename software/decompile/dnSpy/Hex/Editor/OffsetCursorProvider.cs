using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000466 RID: 1126
	internal sealed class OffsetCursorProvider
	{
		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x06002580 RID: 9600 RVA: 0x0009DF48 File Offset: 0x0009C148
		// (remove) Token: 0x06002581 RID: 9601 RVA: 0x0009DF80 File Offset: 0x0009C180
		public event EventHandler CursorInfoChanged;

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x0009DFB5 File Offset: 0x0009C1B5
		// (set) Token: 0x06002583 RID: 9603 RVA: 0x0009DFBD File Offset: 0x0009C1BD
		public HexCursorInfo CursorInfo
		{
			get
			{
				return this.cursorInfo;
			}
			set
			{
				if (this.cursorInfo != value)
				{
					this.cursorInfo = value;
					EventHandler cursorInfoChanged = this.CursorInfoChanged;
					if (cursorInfoChanged == null)
					{
						return;
					}
					cursorInfoChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x04000E86 RID: 3718
		private HexCursorInfo cursorInfo;
	}
}
