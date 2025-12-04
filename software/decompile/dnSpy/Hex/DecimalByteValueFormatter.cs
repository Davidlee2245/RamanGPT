using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000323 RID: 803
	internal sealed class DecimalByteValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C34 RID: 7220 RVA: 0x0006F9A7 File Offset: 0x0006DBA7
		public DecimalByteValueFormatter() : base(1, DecimalByteValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalByte)
		{
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0006F9B8 File Offset: 0x0006DBB8
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			int b = hexBytes.TryReadByte(valueIndex);
			if (b < 0)
			{
				return base.WriteInvalid(dest);
			}
			return base.WriteFormattedValue(dest, b.ToString(HexValueFormatter.culture));
		}

		// Token: 0x04000A7B RID: 2683
		private static readonly int MAX_LENGTH = byte.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
