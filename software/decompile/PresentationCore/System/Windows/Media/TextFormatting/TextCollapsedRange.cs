using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000225 RID: 549
	public sealed class TextCollapsedRange
	{
		// Token: 0x06001AC0 RID: 6848 RVA: 0x000D7A94 File Offset: 0x000D6094
		internal TextCollapsedRange(int cp, int length, double width)
		{
			this._cp = cp;
			this._length = length;
			this._width = width;
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x000D7AB1 File Offset: 0x000D60B1
		public int TextSourceCharacterIndex
		{
			get
			{
				return this._cp;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x000D7AB9 File Offset: 0x000D60B9
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x000D7AC1 File Offset: 0x000D60C1
		public double Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x04001096 RID: 4246
		private int _cp;

		// Token: 0x04001097 RID: 4247
		private int _length;

		// Token: 0x04001098 RID: 4248
		private double _width;
	}
}
