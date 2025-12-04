using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000322 RID: 802
	internal sealed class HexInt64ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C30 RID: 7216 RVA: 0x0006F972 File Offset: 0x0006DB72
		public HexInt64ValueFormatter() : base(8, "-8000000000000000".Length, HexValuesDisplayFormat.HexInt64)
		{
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x0006F986 File Offset: 0x0006DB86
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexInt64(dest, flags, hexBytes.TryReadInt64(valueIndex));
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x0006F999 File Offset: 0x0006DB99
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x0006F99C File Offset: 0x0006DB9C
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
