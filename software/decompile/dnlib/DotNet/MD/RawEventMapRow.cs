using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000283 RID: 643
	public readonly struct RawEventMapRow
	{
		// Token: 0x06001EE1 RID: 7905 RVA: 0x0005EFBC File Offset: 0x0005D1BC
		public RawEventMapRow(uint Parent, uint EventList)
		{
			this.Parent = Parent;
			this.EventList = EventList;
		}

		// Token: 0x1700090D RID: 2317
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
						result = this.EventList;
					}
				}
				else
				{
					result = this.Parent;
				}
				return result;
			}
		}

		// Token: 0x04000C23 RID: 3107
		public readonly uint Parent;

		// Token: 0x04000C24 RID: 3108
		public readonly uint EventList;
	}
}
