using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000281 RID: 641
	public readonly struct RawFieldLayoutRow
	{
		// Token: 0x06001EDD RID: 7901 RVA: 0x0005EF5B File Offset: 0x0005D15B
		public RawFieldLayoutRow(uint OffSet, uint Field)
		{
			this.OffSet = OffSet;
			this.Field = Field;
		}

		// Token: 0x1700090B RID: 2315
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index != 0)
				{
					if (index != 1)
					{
						result = 0U;
					}
					else
					{
						result = this.Field;
					}
				}
				else
				{
					result = this.OffSet;
				}
				return result;
			}
		}

		// Token: 0x04000C20 RID: 3104
		public readonly uint OffSet;

		// Token: 0x04000C21 RID: 3105
		public readonly uint Field;
	}
}
