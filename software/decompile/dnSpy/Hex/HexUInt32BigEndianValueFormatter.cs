using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200032F RID: 815
	internal sealed class HexUInt32BigEndianValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C59 RID: 7257 RVA: 0x0006FD74 File Offset: 0x0006DF74
		public HexUInt32BigEndianValueFormatter() : base(4, "FFFFFFFF".Length, HexValuesDisplayFormat.HexUInt32BigEndian)
		{
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x0006FD89 File Offset: 0x0006DF89
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexUInt32(dest, flags, hexBytes.TryReadUInt32BigEndian(valueIndex));
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x0006FD9C File Offset: 0x0006DF9C
		public override HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			if (cellPosition >= 8)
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

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x0006FDFE File Offset: 0x0006DFFE
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0006FE01 File Offset: 0x0006E001
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexBigEndian(position, cellPosition, c);
		}
	}
}
