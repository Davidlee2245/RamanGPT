using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200032E RID: 814
	internal sealed class HexUInt16BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C54 RID: 7252 RVA: 0x0006FCDB File Offset: 0x0006DEDB
		public HexUInt16BigEndianValueFormatter() : base(2, "FFFF".Length, HexValuesDisplayFormat.HexUInt16BigEndian)
		{
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0006FCF0 File Offset: 0x0006DEF0
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexUInt16(dest, flags, hexBytes.TryReadUInt16BigEndian(valueIndex));
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x0006FD04 File Offset: 0x0006DF04
		public override HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			if (cellPosition >= 4)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			HexPosition newPos = bufferSpan.Start.Position + (ulong)((long)(cellPosition / 2));
			if (newPos >= HexPosition.MaxEndPosition)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			return new HexBufferSpan(new HexBufferPoint(bufferSpan.Buffer, newPos), 1UL);
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x0006FD66 File Offset: 0x0006DF66
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x0006FD69 File Offset: 0x0006DF69
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexBigEndian(position, cellPosition, c);
		}
	}
}
