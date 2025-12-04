using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000335 RID: 821
	internal sealed class DecimalUInt32BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C72 RID: 7282 RVA: 0x0006FF95 File Offset: 0x0006E195
		public DecimalUInt32BigEndianValueFormatter() : base(4, DecimalUInt32BigEndianValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalUInt32BigEndian)
		{
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0006FFA5 File Offset: 0x0006E1A5
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalUInt32(dest, flags, hexBytes.TryReadUInt32BigEndian(valueIndex));
		}

		// Token: 0x04000A84 RID: 2692
		private static readonly int MAX_LENGTH = uint.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
