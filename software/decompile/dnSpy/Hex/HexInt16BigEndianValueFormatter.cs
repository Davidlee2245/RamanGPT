using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000331 RID: 817
	internal sealed class HexInt16BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C63 RID: 7267 RVA: 0x0006FEA5 File Offset: 0x0006E0A5
		public HexInt16BigEndianValueFormatter() : base(2, "-8000".Length, HexValuesDisplayFormat.HexInt16BigEndian)
		{
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x0006FEBA File Offset: 0x0006E0BA
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexInt16(dest, flags, hexBytes.TryReadInt16BigEndian(valueIndex));
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0006FECD File Offset: 0x0006E0CD
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0006FED0 File Offset: 0x0006E0D0
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexBigEndian(position, cellPosition, c);
		}
	}
}
