using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200028E RID: 654
	public readonly struct RawFieldRVARow
	{
		// Token: 0x06001EF7 RID: 7927 RVA: 0x0005F294 File Offset: 0x0005D494
		public RawFieldRVARow(uint RVA, uint Field)
		{
			this.RVA = RVA;
			this.Field = Field;
		}

		// Token: 0x17000918 RID: 2328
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
					result = this.RVA;
				}
				return result;
			}
		}

		// Token: 0x04000C3B RID: 3131
		public readonly uint RVA;

		// Token: 0x04000C3C RID: 3132
		public readonly uint Field;
	}
}
