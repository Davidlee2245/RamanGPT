using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000337 RID: 823
	internal sealed class DecimalInt16BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C78 RID: 7288 RVA: 0x00070026 File Offset: 0x0006E226
		public DecimalInt16BigEndianValueFormatter() : base(2, DecimalInt16BigEndianValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalInt16BigEndian)
		{
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x00070036 File Offset: 0x0006E236
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalInt16(dest, flags, hexBytes.TryReadInt16BigEndian(valueIndex));
		}

		// Token: 0x04000A86 RID: 2694
		private static readonly int MAX_LENGTH = short.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
