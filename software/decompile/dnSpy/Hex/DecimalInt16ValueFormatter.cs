using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000328 RID: 808
	internal sealed class DecimalInt16ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C43 RID: 7235 RVA: 0x0006FB42 File Offset: 0x0006DD42
		public DecimalInt16ValueFormatter() : base(2, DecimalInt16ValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalInt16)
		{
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x0006FB52 File Offset: 0x0006DD52
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalInt16(dest, flags, hexBytes.TryReadInt16(valueIndex));
		}

		// Token: 0x04000A80 RID: 2688
		private static readonly int MAX_LENGTH = short.MinValue.ToString(HexValueFormatter.culture).Length;
	}
}
