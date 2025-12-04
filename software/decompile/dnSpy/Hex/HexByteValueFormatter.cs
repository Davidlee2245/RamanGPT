using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200031B RID: 795
	internal sealed class HexByteValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C11 RID: 7185 RVA: 0x0006F6A1 File Offset: 0x0006D8A1
		public HexByteValueFormatter() : base(1, "FF".Length, HexValuesDisplayFormat.HexByte)
		{
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x0006F6B8 File Offset: 0x0006D8B8
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			int b = hexBytes.TryReadByte(valueIndex);
			if (b < 0)
			{
				return base.WriteInvalid(dest);
			}
			base.WriteHexByte(dest, flags, (byte)b);
			return 0;
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x0006F6E6 File Offset: 0x0006D8E6
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x0006F6E9 File Offset: 0x0006D8E9
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
