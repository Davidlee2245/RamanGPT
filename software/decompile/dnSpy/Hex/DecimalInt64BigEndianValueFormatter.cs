using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000339 RID: 825
	internal sealed class DecimalInt64BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C7E RID: 7294 RVA: 0x000700C1 File Offset: 0x0006E2C1
		public DecimalInt64BigEndianValueFormatter() : base(8, DecimalInt64BigEndianValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalInt64BigEndian)
		{
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000700D1 File Offset: 0x0006E2D1
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalInt64(dest, flags, hexBytes.TryReadInt64BigEndian(valueIndex));
		}

		// Token: 0x04000A88 RID: 2696
		private static readonly int MAX_LENGTH = long.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
