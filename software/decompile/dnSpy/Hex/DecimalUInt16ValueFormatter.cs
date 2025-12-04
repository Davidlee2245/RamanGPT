using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000324 RID: 804
	internal sealed class DecimalUInt16ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C37 RID: 7223 RVA: 0x0006FA19 File Offset: 0x0006DC19
		public DecimalUInt16ValueFormatter() : base(2, DecimalUInt16ValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalUInt16)
		{
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x0006FA29 File Offset: 0x0006DC29
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalUInt16(dest, flags, hexBytes.TryReadUInt16(valueIndex));
		}

		// Token: 0x04000A7C RID: 2684
		private static readonly int MAX_LENGTH = ushort.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
