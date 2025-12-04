using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200031F RID: 799
	internal sealed class HexSByteValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C24 RID: 7204 RVA: 0x0006F8D3 File Offset: 0x0006DAD3
		public HexSByteValueFormatter() : base(1, "-80".Length, HexValuesDisplayFormat.HexSByte)
		{
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x0006F8E7 File Offset: 0x0006DAE7
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexSByte(dest, flags, hexBytes.TryReadSByte(valueIndex));
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x0006F8FA File Offset: 0x0006DAFA
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x0006F8FD File Offset: 0x0006DAFD
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditSignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
