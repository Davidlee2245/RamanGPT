using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200031E RID: 798
	internal sealed class HexUInt64ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C1F RID: 7199 RVA: 0x0006F832 File Offset: 0x0006DA32
		public HexUInt64ValueFormatter() : base(8, "FFFFFFFFFFFFFFFF".Length, HexValuesDisplayFormat.HexUInt64)
		{
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x0006F846 File Offset: 0x0006DA46
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexUInt64(dest, flags, hexBytes.TryReadUInt64(valueIndex));
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x0006F85C File Offset: 0x0006DA5C
		public override HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			if (cellPosition >= 16)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			HexPosition newPos = bufferSpan.Start.Position + (ulong)((long)(8 - cellPosition / 2 - 1 & 7));
			if (newPos >= HexPosition.MaxEndPosition)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			return new HexBufferSpan(new HexBufferPoint(bufferSpan.Buffer, newPos), 1UL);
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x0006F8C5 File Offset: 0x0006DAC5
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x0006F8C8 File Offset: 0x0006DAC8
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
