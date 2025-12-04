using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000286 RID: 646
	public readonly struct RawPropertyMapRow
	{
		// Token: 0x06001EE7 RID: 7911 RVA: 0x0005F073 File Offset: 0x0005D273
		public RawPropertyMapRow(uint Parent, uint PropertyList)
		{
			this.Parent = Parent;
			this.PropertyList = PropertyList;
		}

		// Token: 0x17000910 RID: 2320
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
						result = this.PropertyList;
					}
				}
				else
				{
					result = this.Parent;
				}
				return result;
			}
		}

		// Token: 0x04000C29 RID: 3113
		public readonly uint Parent;

		// Token: 0x04000C2A RID: 3114
		public readonly uint PropertyList;
	}
}
