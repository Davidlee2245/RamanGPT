using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000327 RID: 807
	internal sealed class DecimalSByteValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C40 RID: 7232 RVA: 0x0006FAF6 File Offset: 0x0006DCF6
		public DecimalSByteValueFormatter() : base(1, DecimalSByteValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalSByte)
		{
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0006FB06 File Offset: 0x0006DD06
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalSByte(dest, flags, hexBytes.TryReadSByte(valueIndex));
		}

		// Token: 0x04000A7F RID: 2687
		private static readonly int MAX_LENGTH = sbyte.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
