using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000330 RID: 816
	internal sealed class HexUInt64BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C5E RID: 7262 RVA: 0x0006FE0C File Offset: 0x0006E00C
		public HexUInt64BigEndianValueFormatter() : base(8, "FFFFFFFFFFFFFFFF".Length, HexValuesDisplayFormat.HexUInt64BigEndian)
		{
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x0006FE21 File Offset: 0x0006E021
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexUInt64(dest, flags, hexBytes.TryReadUInt64BigEndian(valueIndex));
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x0006FE34 File Offset: 0x0006E034
		public override HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			if (cellPosition >= 16)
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

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x0006FE97 File Offset: 0x0006E097
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x0006FE9A File Offset: 0x0006E09A
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexBigEndian(position, cellPosition, c);
		}
	}
}
