using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200032D RID: 813
	internal sealed class Bit8ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C50 RID: 7248 RVA: 0x0006FC6D File Offset: 0x0006DE6D
		public Bit8ValueFormatter() : base(1, "11111111".Length, HexValuesDisplayFormat.Bit8)
		{
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0006FC84 File Offset: 0x0006DE84
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			int b = hexBytes.TryReadByte(valueIndex);
			if (b < 0)
			{
				return base.WriteInvalid(dest);
			}
			int i = 0;
			while (i < 8)
			{
				dest.Append(((b & 128) != 0) ? '1' : '0');
				i++;
				b <<= 1;
			}
			return 0;
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x0006FCCD File Offset: 0x0006DECD
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x0006FCD0 File Offset: 0x0006DED0
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditBit(position, cellPosition, c);
		}
	}
}
