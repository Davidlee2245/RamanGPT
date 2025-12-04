using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000325 RID: 805
	internal sealed class DecimalUInt32ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C3A RID: 7226 RVA: 0x0006FA65 File Offset: 0x0006DC65
		public DecimalUInt32ValueFormatter() : base(4, DecimalUInt32ValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalUInt32)
		{
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x0006FA75 File Offset: 0x0006DC75
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalUInt32(dest, flags, hexBytes.TryReadUInt32(valueIndex));
		}

		// Token: 0x04000A7D RID: 2685
		private static readonly int MAX_LENGTH = uint.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
