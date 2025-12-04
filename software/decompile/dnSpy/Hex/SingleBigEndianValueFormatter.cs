using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200033A RID: 826
	internal sealed class SingleBigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C81 RID: 7297 RVA: 0x00070111 File Offset: 0x0006E311
		public SingleBigEndianValueFormatter() : base(4, 13, HexValuesDisplayFormat.SingleBigEndian)
		{
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0007011E File Offset: 0x0006E31E
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatSingle(dest, flags, hexBytes.TryReadSingleBigEndian(valueIndex));
		}
	}
}
