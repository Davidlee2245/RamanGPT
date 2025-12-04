using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000321 RID: 801
	internal sealed class HexInt32ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C2C RID: 7212 RVA: 0x0006F93D File Offset: 0x0006DB3D
		public HexInt32ValueFormatter() : base(4, "-80000000".Length, HexValuesDisplayFormat.HexInt32)
		{
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x0006F951 File Offset: 0x0006DB51
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexInt32(dest, flags, hexBytes.TryReadInt32(valueIndex));
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x0006F964 File Offset: 0x0006DB64
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0006F967 File Offset: 0x0006DB67
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
