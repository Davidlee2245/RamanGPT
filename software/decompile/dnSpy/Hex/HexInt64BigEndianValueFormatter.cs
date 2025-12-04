using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000333 RID: 819
	internal sealed class HexInt64BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C6B RID: 7275 RVA: 0x0006FF11 File Offset: 0x0006E111
		public HexInt64BigEndianValueFormatter() : base(8, "-8000000000000000".Length, HexValuesDisplayFormat.HexInt64BigEndian)
		{
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0006FF26 File Offset: 0x0006E126
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexInt64(dest, flags, hexBytes.TryReadInt64BigEndian(valueIndex));
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0006FF39 File Offset: 0x0006E139
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0006FF3C File Offset: 0x0006E13C
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexBigEndian(position, cellPosition, c);
		}
	}
}
