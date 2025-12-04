using System;
using System.Globalization;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001D4 RID: 468
	internal struct SimpleSegment : IEquatable<SimpleSegment>
	{
		// Token: 0x06000FB1 RID: 4017 RVA: 0x00046D6F File Offset: 0x00044F6F
		public SimpleSegment(int offset, int length)
		{
			this.Offset = offset;
			this.Length = length;
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00046D7F File Offset: 0x00044F7F
		public override int GetHashCode()
		{
			return this.Offset + 10301 * this.Length;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00046D94 File Offset: 0x00044F94
		public override bool Equals(object obj)
		{
			return obj is SimpleSegment && this.Equals((SimpleSegment)obj);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00046DAC File Offset: 0x00044FAC
		public bool Equals(SimpleSegment other)
		{
			return this.Offset == other.Offset && this.Length == other.Length;
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00046DCC File Offset: 0x00044FCC
		public static bool operator ==(SimpleSegment left, SimpleSegment right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00046DD6 File Offset: 0x00044FD6
		public static bool operator !=(SimpleSegment left, SimpleSegment right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00046DE4 File Offset: 0x00044FE4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[Offset=",
				this.Offset.ToString(CultureInfo.InvariantCulture),
				", Length=",
				this.Length.ToString(CultureInfo.InvariantCulture),
				"]"
			});
		}

		// Token: 0x040006B2 RID: 1714
		public static readonly SimpleSegment Invalid = new SimpleSegment(-1, -1);

		// Token: 0x040006B3 RID: 1715
		public readonly int Offset;

		// Token: 0x040006B4 RID: 1716
		public readonly int Length;
	}
}
