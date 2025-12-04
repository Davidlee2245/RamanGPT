using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200031D RID: 797
	internal sealed class HexUInt32ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C1A RID: 7194 RVA: 0x0006F792 File Offset: 0x0006D992
		public HexUInt32ValueFormatter() : base(4, "FFFFFFFF".Length, HexValuesDisplayFormat.HexUInt32)
		{
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0006F7A6 File Offset: 0x0006D9A6
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatHexUInt32(dest, flags, hexBytes.TryReadUInt32(valueIndex));
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x0006F7BC File Offset: 0x0006D9BC
		public override HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			if (cellPosition >= 8)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			HexPosition newPos = bufferSpan.Start.Position + (ulong)((long)(4 - cellPosition / 2 - 1 & 3));
			if (newPos >= HexPosition.MaxEndPosition)
			{
				return base.GetBufferSpan(bufferSpan, cellPosition);
			}
			return new HexBufferSpan(new HexBufferPoint(bufferSpan.Buffer, newPos), 1UL);
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x0006F824 File Offset: 0x0006DA24
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0006F827 File Offset: 0x0006DA27
		protected override PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return base.EditUnsignedHexLittleEndian(position, cellPosition, c);
		}
	}
}
