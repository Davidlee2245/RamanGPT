using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000336 RID: 822
	internal sealed class DecimalUInt64BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C75 RID: 7285 RVA: 0x0006FFDD File Offset: 0x0006E1DD
		public DecimalUInt64BigEndianValueFormatter() : base(8, DecimalUInt64BigEndianValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalUInt64BigEndian)
		{
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x0006FFED File Offset: 0x0006E1ED
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalUInt64(dest, flags, hexBytes.TryReadUInt64BigEndian(valueIndex));
		}

		// Token: 0x04000A85 RID: 2693
		private static readonly int MAX_LENGTH = ulong.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
