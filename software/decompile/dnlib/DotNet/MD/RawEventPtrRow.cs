using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000284 RID: 644
	public readonly struct RawEventPtrRow
	{
		// Token: 0x06001EE3 RID: 7907 RVA: 0x0005EFF7 File Offset: 0x0005D1F7
		public RawEventPtrRow(uint Event)
		{
			this.Event = Event;
		}

		// Token: 0x1700090E RID: 2318
		public uint this[int index]
		{
			get
			{
				uint result;
				if (index == 0)
				{
					result = this.Event;
				}
				else
				{
					result = 0U;
				}
				return result;
			}
		}

		// Token: 0x04000C25 RID: 3109
		public readonly uint Event;
	}
}
