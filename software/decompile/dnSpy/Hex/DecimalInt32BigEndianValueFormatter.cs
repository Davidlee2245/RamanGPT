using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000338 RID: 824
	internal sealed class DecimalInt32BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C7B RID: 7291 RVA: 0x00070075 File Offset: 0x0006E275
		public DecimalInt32BigEndianValueFormatter() : base(4, DecimalInt32BigEndianValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalInt32BigEndian)
		{
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00070085 File Offset: 0x0006E285
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalInt32(dest, flags, hexBytes.TryReadInt32BigEndian(valueIndex));
		}

		// Token: 0x04000A87 RID: 2695
		private static readonly int MAX_LENGTH = int.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
