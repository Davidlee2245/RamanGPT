using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200032C RID: 812
	internal sealed class DoubleValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C4E RID: 7246 RVA: 0x0006FC4D File Offset: 0x0006DE4D
		public DoubleValueFormatter() : base(8, 22, HexValuesDisplayFormat.Double)
		{
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0006FC5A File Offset: 0x0006DE5A
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDouble(dest, flags, hexBytes.TryReadDouble(valueIndex));
		}
	}
}
