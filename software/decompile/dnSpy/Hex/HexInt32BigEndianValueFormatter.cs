using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000332 RID: 818
	internal sealed class HexInt32BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C67 RID: 7271 RVA: 0x0006FEDB File Offset: 0x0006E0DB
		public HexInt32BigEndianValueFormatter() : base(4, "-80000000".Length, HexValuesDisplayFormat.HexInt32BigEndian)
		{
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0006FEF0 File Offset: 0x0006E0F0
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexInt32(dest, flags, hexBytes.TryReadInt32BigEndian(valueIndex));
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x0006FF03 File Offset: 0x0006E103
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x0006FF06 File Offset: 0x0006E106
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexBigEndian(position, cellPosition, c);
		}
	}
}
