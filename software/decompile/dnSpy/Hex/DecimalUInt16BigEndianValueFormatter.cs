using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000334 RID: 820
	internal sealed class DecimalUInt16BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C6F RID: 7279 RVA: 0x0006FF47 File Offset: 0x0006E147
		public DecimalUInt16BigEndianValueFormatter() : base(2, DecimalUInt16BigEndianValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalUInt16BigEndian)
		{
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0006FF57 File Offset: 0x0006E157
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalUInt16(dest, flags, hexBytes.TryReadUInt16BigEndian(valueIndex));
		}

		// Token: 0x04000A83 RID: 2691
		private static readonly int MAX_LENGTH = ushort.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
