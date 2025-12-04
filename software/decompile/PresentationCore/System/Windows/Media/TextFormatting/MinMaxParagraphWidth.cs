using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002A8 RID: 680
	public struct MinMaxParagraphWidth : IEquatable<MinMaxParagraphWidth>
	{
		// Token: 0x06001D85 RID: 7557 RVA: 0x000E0DD5 File Offset: 0x000DF3D5
		internal MinMaxParagraphWidth(double minWidth, double maxWidth)
		{
			this._minWidth = minWidth;
			this._maxWidth = maxWidth;
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x000E0DE5 File Offset: 0x000DF3E5
		public double MinWidth
		{
			get
			{
				return this._minWidth;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x000E0DED File Offset: 0x000DF3ED
		public double MaxWidth
		{
			get
			{
				return this._maxWidth;
			}
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000E0DF5 File Offset: 0x000DF3F5
		public override int GetHashCode()
		{
			return this._minWidth.GetHashCode() ^ this._maxWidth.GetHashCode();
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x000E0E0E File Offset: 0x000DF40E
		public bool Equals(MinMaxParagraphWidth value)
		{
			return this == value;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x000E0E1C File Offset: 0x000DF41C
		public override bool Equals(object obj)
		{
			return obj is MinMaxParagraphWidth && this == (MinMaxParagraphWidth)obj;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x000E0E39 File Offset: 0x000DF439
		public static bool operator ==(MinMaxParagraphWidth left, MinMaxParagraphWidth right)
		{
			return left._minWidth == right._minWidth && left._maxWidth == right._maxWidth;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x000E0E59 File Offset: 0x000DF459
		public static bool operator !=(MinMaxParagraphWidth left, MinMaxParagraphWidth right)
		{
			return !(left == right);
		}

		// Token: 0x040013D0 RID: 5072
		private double _minWidth;

		// Token: 0x040013D1 RID: 5073
		private double _maxWidth;
	}
}
