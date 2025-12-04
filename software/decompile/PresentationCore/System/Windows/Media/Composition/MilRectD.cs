using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x02000018 RID: 24
	[StructLayout(LayoutKind.Explicit)]
	internal struct MilRectD
	{
		// Token: 0x0600003A RID: 58 RVA: 0x000848DE File Offset: 0x00082EDE
		internal MilRectD(double left, double top, double right, double bottom)
		{
			this._left = left;
			this._top = top;
			this._right = right;
			this._bottom = bottom;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000848FD File Offset: 0x00082EFD
		internal static MilRectD Empty
		{
			get
			{
				return new MilRectD(0.0, 0.0, 0.0, 0.0);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00084928 File Offset: 0x00082F28
		internal static MilRectD NaN
		{
			get
			{
				return new MilRectD(double.NaN, double.NaN, double.NaN, double.NaN);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00084954 File Offset: 0x00082F54
		internal Rect AsRect
		{
			get
			{
				if (this._right >= this._left && this._bottom >= this._top)
				{
					return new Rect(this._left, this._top, this._right - this._left, this._bottom - this._top);
				}
				return Rect.Empty;
			}
		}

		// Token: 0x04000047 RID: 71
		[FieldOffset(0)]
		internal double _left;

		// Token: 0x04000048 RID: 72
		[FieldOffset(8)]
		internal double _top;

		// Token: 0x04000049 RID: 73
		[FieldOffset(16)]
		internal double _right;

		// Token: 0x0400004A RID: 74
		[FieldOffset(24)]
		internal double _bottom;
	}
}
