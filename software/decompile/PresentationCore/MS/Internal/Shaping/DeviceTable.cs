using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000194 RID: 404
	internal struct DeviceTable
	{
		// Token: 0x0600139D RID: 5021 RVA: 0x000BB137 File Offset: 0x000B9737
		private ushort StartSize(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x000BB145 File Offset: 0x000B9745
		private ushort EndSize(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x000BB155 File Offset: 0x000B9755
		private ushort DeltaFormat(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x000BB165 File Offset: 0x000B9765
		private ushort DeltaValue(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 6 + (int)(Index * 2));
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x000BB17C File Offset: 0x000B977C
		public int Value(FontTable Table, ushort PixelsPerEm)
		{
			if (this.IsNull())
			{
				return 0;
			}
			ushort num = this.StartSize(Table);
			ushort num2 = this.EndSize(Table);
			if (PixelsPerEm < num || PixelsPerEm > num2)
			{
				return 0;
			}
			ushort num3 = PixelsPerEm - num;
			ushort index;
			ushort num4;
			ushort num5;
			switch (this.DeltaFormat(Table))
			{
			case 1:
				index = (ushort)(num3 >> 3);
				num4 = 16 + 2 * (num3 & 7);
				num5 = 30;
				break;
			case 2:
				index = (ushort)(num3 >> 2);
				num4 = 16 + 4 * (num3 & 3);
				num5 = 28;
				break;
			case 3:
				index = (ushort)(num3 >> 1);
				num4 = 16 + 8 * (num3 & 1);
				num5 = 24;
				break;
			default:
				return 0;
			}
			return this.DeltaValue(Table, index) << (int)num4 >> (int)num5;
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x000BB22A File Offset: 0x000B982A
		public DeviceTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x000BB233 File Offset: 0x000B9833
		private bool IsNull()
		{
			return this.offset == 0;
		}

		// Token: 0x04000D57 RID: 3415
		private const int offsetStartSize = 0;

		// Token: 0x04000D58 RID: 3416
		private const int offsetEndSize = 2;

		// Token: 0x04000D59 RID: 3417
		private const int offsetDeltaFormat = 4;

		// Token: 0x04000D5A RID: 3418
		private const int offsetDeltaValueArray = 6;

		// Token: 0x04000D5B RID: 3419
		private const int sizeDeltaValue = 2;

		// Token: 0x04000D5C RID: 3420
		private int offset;
	}
}
