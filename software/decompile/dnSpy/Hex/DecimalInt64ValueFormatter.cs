using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200032A RID: 810
	internal sealed class DecimalInt64ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C49 RID: 7241 RVA: 0x0006FBDD File Offset: 0x0006DDDD
		public DecimalInt64ValueFormatter() : base(8, DecimalInt64ValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalInt64)
		{
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x0006FBED File Offset: 0x0006DDED
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalInt64(dest, flags, hexBytes.TryReadInt64(valueIndex));
		}

		// Token: 0x04000A82 RID: 2690
		private static readonly int MAX_LENGTH = long.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
