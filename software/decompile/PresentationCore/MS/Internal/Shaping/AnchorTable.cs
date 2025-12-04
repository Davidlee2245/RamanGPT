using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000193 RID: 403
	internal struct AnchorTable
	{
		// Token: 0x06001393 RID: 5011 RVA: 0x000BAE93 File Offset: 0x000B9493
		private short XCoordinate(FontTable Table)
		{
			return Table.GetShort(this.offset + 2);
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x000BAEA3 File Offset: 0x000B94A3
		private short YCoordinate(FontTable Table)
		{
			return Table.GetShort(this.offset + 4);
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x000BAEB3 File Offset: 0x000B94B3
		private ushort Format2AnchorPoint(FontTable Table)
		{
			Invariant.Assert(this.format == 2);
			return Table.GetUShort(this.offset + 6);
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x000BAED4 File Offset: 0x000B94D4
		private DeviceTable Format3XDeviceTable(FontTable Table)
		{
			Invariant.Assert(this.format == 3);
			int @ushort = (int)Table.GetUShort(this.offset + 6);
			if (@ushort != 0)
			{
				return new DeviceTable(this.offset + @ushort);
			}
			return new DeviceTable(0);
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x000BAF18 File Offset: 0x000B9518
		private DeviceTable Format3YDeviceTable(FontTable Table)
		{
			Invariant.Assert(this.format == 3);
			int @ushort = (int)Table.GetUShort(this.offset + 8);
			if (@ushort != 0)
			{
				return new DeviceTable(this.offset + @ushort);
			}
			return new DeviceTable(0);
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x000BAF59 File Offset: 0x000B9559
		public bool NeedContourPoint(FontTable Table)
		{
			return this.format == 2;
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x000BAF64 File Offset: 0x000B9564
		public ushort ContourPointIndex(FontTable Table)
		{
			Invariant.Assert(this.NeedContourPoint(Table));
			return this.Format2AnchorPoint(Table);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x000BAF7C File Offset: 0x000B957C
		public LayoutOffset AnchorCoordinates(FontTable Table, LayoutMetrics Metrics, LayoutOffset ContourPoint)
		{
			LayoutOffset result = default(LayoutOffset);
			switch (this.format)
			{
			case 1:
				result.dx = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, (int)this.XCoordinate(Table));
				result.dy = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmHeight, (int)this.YCoordinate(Table));
				break;
			case 2:
				if (ContourPoint.dx == -2147483648)
				{
					result.dx = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, (int)this.XCoordinate(Table));
					result.dy = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmHeight, (int)this.YCoordinate(Table));
				}
				else
				{
					result.dx = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, ContourPoint.dx);
					result.dy = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, ContourPoint.dy);
				}
				break;
			case 3:
				result.dx = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmWidth, (int)this.XCoordinate(Table)) + this.Format3XDeviceTable(Table).Value(Table, Metrics.PixelsEmWidth);
				result.dy = Positioning.DesignToPixels(Metrics.DesignEmHeight, Metrics.PixelsEmHeight, (int)this.YCoordinate(Table)) + this.Format3YDeviceTable(Table).Value(Table, Metrics.PixelsEmHeight);
				break;
			default:
				result.dx = 0;
				result.dx = 0;
				break;
			}
			return result;
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x000BB101 File Offset: 0x000B9701
		public AnchorTable(FontTable Table, int Offset)
		{
			this.offset = Offset;
			if (this.offset != 0)
			{
				this.format = Table.GetUShort(this.offset);
				return;
			}
			this.format = 0;
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x000BB12C File Offset: 0x000B972C
		public bool IsNull()
		{
			return this.offset == 0;
		}

		// Token: 0x04000D4F RID: 3407
		private const int offsetFormat = 0;

		// Token: 0x04000D50 RID: 3408
		private const int offsetXCoordinate = 2;

		// Token: 0x04000D51 RID: 3409
		private const int offsetYCoordinate = 4;

		// Token: 0x04000D52 RID: 3410
		private const int offsetFormat2AnchorPoint = 6;

		// Token: 0x04000D53 RID: 3411
		private const int offsetFormat3XDeviceTable = 6;

		// Token: 0x04000D54 RID: 3412
		private const int offsetFormat3YDeviceTable = 8;

		// Token: 0x04000D55 RID: 3413
		private int offset;

		// Token: 0x04000D56 RID: 3414
		private ushort format;
	}
}
