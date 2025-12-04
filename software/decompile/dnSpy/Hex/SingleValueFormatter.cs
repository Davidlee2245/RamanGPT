using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200032B RID: 811
	internal sealed class SingleValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C4C RID: 7244 RVA: 0x0006FC2D File Offset: 0x0006DE2D
		public SingleValueFormatter() : base(4, 13, HexValuesDisplayFormat.Single)
		{
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x0006FC3A File Offset: 0x0006DE3A
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatSingle(dest, flags, hexBytes.TryReadSingle(valueIndex));
		}
	}
}
