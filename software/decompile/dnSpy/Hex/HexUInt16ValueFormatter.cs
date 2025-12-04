using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200031C RID: 796
	internal sealed class HexUInt16ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C15 RID: 7189 RVA: 0x0006F6F4 File Offset: 0x0006D8F4
		public HexUInt16ValueFormatter() : base(2, "FFFF".Length, HexValuesDisplayFormat.HexUInt16)
		{
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x0006F708 File Offset: 0x0006D908
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexUInt16(dest, flags, hexBytes.TryReadUInt16(valueIndex));
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x0006F71C File Offset: 0x0006D91C
		public override HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			if (cellPosition >= 4)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			HexPosition newPos = bufferSpan.Start.Position + (ulong)((long)(2 - cellPosition / 2 - 1 & 1));
			if (newPos >= HexPosition.MaxEndPosition)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			return new HexBufferSpan(new HexBufferPoint(bufferSpan.Buffer, newPos), 1UL);
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x0006F784 File Offset: 0x0006D984
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0006F787 File Offset: 0x0006D987
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
