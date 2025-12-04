using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000195 RID: 405
	internal struct ValueRecordTable
	{
		// Token: 0x060013A4 RID: 5028 RVA: 0x000BB23E File Offset: 0x000B983E
		public static ushort Size(ushort Format)
		{
			return ValueRecordTable.BitCount[(int)(Format & 15)] + ValueRecordTable.BitCount[Format >> 4 & 15];
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x000BB258 File Offset: 0x000B9858
		public void AdjustPos(FontTable Table, LayoutMetrics Metrics, ref LayoutOffset GlyphOffset, ref int GlyphAdvance)
		{
			int num = this.offset;
			if ((this.format & 1) != 0)
			{
				GlyphOffset.dx += Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, (int)Table.GetShort(num));
				num += 2;
			}
			if ((this.format & 2) != 0)
			{
				GlyphOffset.dy += Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmHeight, (int)Table.GetShort(num));
				num += 2;
			}
			if ((this.format & 4) != 0)
			{
				GlyphAdvance += Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, (int)Table.GetShort(num));
				num += 2;
			}
			if ((this.format & 8) != 0)
			{
				GlyphAdvance += Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmHeight, (int)Table.GetShort(num));
				num += 2;
			}
			if ((this.format & 16) != 0)
			{
				int num2 = (int)Table.GetOffset(num);
				if (num2 != 0)
				{
					DeviceTable deviceTable = new DeviceTable(this.baseTableOffset + num2);
					GlyphOffset.dx += deviceTable.Value(Table, Metrics.PixelsEmWidth);
				}
				num += 2;
			}
			if ((this.format & 32) != 0)
			{
				int num3 = (int)Table.GetOffset(num);
				if (num3 != 0)
				{
					DeviceTable deviceTable2 = new DeviceTable(this.baseTableOffset + num3);
					GlyphOffset.dy += deviceTable2.Value(Table, Metrics.PixelsEmHeight);
				}
				num += 2;
			}
			if ((this.format & 64) != 0)
			{
				if (Metrics.Direction == TextFlowDirection.LTR || Metrics.Direction == TextFlowDirection.RTL)
				{
					int num4 = (int)Table.GetOffset(num);
					if (num4 != 0)
					{
						DeviceTable deviceTable3 = new DeviceTable(this.baseTableOffset + num4);
						GlyphAdvance += deviceTable3.Value(Table, Metrics.PixelsEmWidth);
					}
				}
				num += 2;
			}
			if ((this.format & 128) != 0)
			{
				if (Metrics.Direction == TextFlowDirection.TTB || Metrics.Direction == TextFlowDirection.BTT)
				{
					int num5 = (int)Table.GetOffset(num);
					if (num5 != 0)
					{
						DeviceTable deviceTable4 = new DeviceTable(this.baseTableOffset + num5);
						GlyphAdvance += deviceTable4.Value(Table, Metrics.PixelsEmHeight);
					}
				}
				num += 2;
			}
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x000BB450 File Offset: 0x000B9A50
		public ValueRecordTable(int Offset, int BaseTableOffset, ushort Format)
		{
			this.offset = Offset;
			this.baseTableOffset = BaseTableOffset;
			this.format = Format;
		}

		// Token: 0x04000D5D RID: 3421
		private const ushort XPlacmentFlag = 1;

		// Token: 0x04000D5E RID: 3422
		private const ushort YPlacmentFlag = 2;

		// Token: 0x04000D5F RID: 3423
		private const ushort XAdvanceFlag = 4;

		// Token: 0x04000D60 RID: 3424
		private const ushort YAdvanceFlag = 8;

		// Token: 0x04000D61 RID: 3425
		private const ushort XPlacementDeviceFlag = 16;

		// Token: 0x04000D62 RID: 3426
		private const ushort YPlacementDeviceFlag = 32;

		// Token: 0x04000D63 RID: 3427
		private const ushort XAdvanceDeviceFlag = 64;

		// Token: 0x04000D64 RID: 3428
		private const ushort YAdvanceDeviceFlag = 128;

		// Token: 0x04000D65 RID: 3429
		private static ushort[] BitCount = new ushort[]
		{
			0,
			2,
			2,
			4,
			2,
			4,
			4,
			6,
			2,
			4,
			4,
			6,
			4,
			6,
			6,
			8
		};

		// Token: 0x04000D66 RID: 3430
		private ushort format;

		// Token: 0x04000D67 RID: 3431
		private int baseTableOffset;

		// Token: 0x04000D68 RID: 3432
		private int offset;
	}
}
