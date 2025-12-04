using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000320 RID: 800
	internal sealed class HexInt16ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C28 RID: 7208 RVA: 0x0006F908 File Offset: 0x0006DB08
		public HexInt16ValueFormatter() : base(2, "-8000".Length, HexValuesDisplayFormat.HexInt16)
		{
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x0006F91C File Offset: 0x0006DB1C
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexInt16(dest, flags, hexBytes.TryReadInt16(valueIndex));
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001C2A RID: 7210 RVA: 0x0006F92F File Offset: 0x0006DB2F
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x0006F932 File Offset: 0x0006DB32
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
