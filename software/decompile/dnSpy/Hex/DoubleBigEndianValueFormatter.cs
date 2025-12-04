using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200033B RID: 827
	internal sealed class DoubleBigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C83 RID: 7299 RVA: 0x00070131 File Offset: 0x0006E331
		public DoubleBigEndianValueFormatter() : base(8, 22, HexValuesDisplayFormat.DoubleBigEndian)
		{
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x0007013E File Offset: 0x0006E33E
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDouble(dest, flags, hexBytes.TryReadDoubleBigEndian(valueIndex));
		}
	}
}
