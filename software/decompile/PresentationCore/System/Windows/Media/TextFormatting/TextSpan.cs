using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200020F RID: 527
	public class TextSpan<T>
	{
		// Token: 0x060019A4 RID: 6564 RVA: 0x000D3385 File Offset: 0x000D1985
		public TextSpan(int length, T value)
		{
			this._length = length;
			this._value = value;
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x000D339B File Offset: 0x000D199B
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000D33A3 File Offset: 0x000D19A3
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04000FCF RID: 4047
		private int _length;

		// Token: 0x04000FD0 RID: 4048
		private T _value;
	}
}
