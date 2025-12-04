using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000329 RID: 809
	internal sealed class DecimalInt32ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C46 RID: 7238 RVA: 0x0006FB91 File Offset: 0x0006DD91
		public DecimalInt32ValueFormatter() : base(4, DecimalInt32ValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalInt32)
		{
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x0006FBA1 File Offset: 0x0006DDA1
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalInt32(dest, flags, hexBytes.TryReadInt32(valueIndex));
		}

		// Token: 0x04000A81 RID: 2689
		private static readonly int MAX_LENGTH = int.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
