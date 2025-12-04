using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000313 RID: 787
	internal abstract class HexOffsetFormatter
	{
		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001BCC RID: 7116 RVA: 0x0006E467 File Offset: 0x0006C667
		public HexOffsetFormat Format { get; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x0006E46F File Offset: 0x0006C66F
		public int FormattedLength { get; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x0006E477 File Offset: 0x0006C677
		public int OffsetBitSize
		{
			get
			{
				return this.bitSize;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x0006E47F File Offset: 0x0006C67F
		public bool LowerCaseHex
		{
			get
			{
				return this.lowerCaseHex;
			}
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0006E488 File Offset: 0x0006C688
		protected HexOffsetFormatter(int bitSize, bool lowerCaseHex, string prefix, string suffix, HexOffsetFormat format)
		{
			if (bitSize <= 0 || bitSize % 4 != 0)
			{
				throw new ArgumentOutOfRangeException("bitSize");
			}
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (suffix == null)
			{
				throw new ArgumentNullException("suffix");
			}
			this.FormattedLength = prefix.Length + bitSize / 4 + suffix.Length;
			this.prefix = prefix;
			this.suffix = suffix;
			this.bitSize = bitSize;
			this.lowerCaseHex = lowerCaseHex;
			this.Format = format;
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x0006E50C File Offset: 0x0006C70C
		public void FormatOffset(StringBuilder dest, HexPosition position)
		{
			ulong offset = position.ToUInt64() << 64 - this.bitSize;
			dest.Append(this.prefix);
			int i = 0;
			while (i < this.bitSize)
			{
				ulong nibble = offset >> 60 & 15UL;
				if (nibble < 10UL)
				{
					dest.Append((char)(48UL + nibble));
				}
				else
				{
					dest.Append((char)((this.lowerCaseHex ? 97UL : 65UL) + nibble - 10UL));
				}
				i += 4;
				offset <<= 4;
			}
			dest.Append(this.suffix);
		}

		// Token: 0x04000A61 RID: 2657
		private readonly string prefix;

		// Token: 0x04000A62 RID: 2658
		private readonly string suffix;

		// Token: 0x04000A63 RID: 2659
		private readonly int bitSize;

		// Token: 0x04000A64 RID: 2660
		private readonly bool lowerCaseHex;
	}
}
