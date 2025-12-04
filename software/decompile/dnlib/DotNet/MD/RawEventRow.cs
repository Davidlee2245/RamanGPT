using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000285 RID: 645
	public readonly struct RawEventRow
	{
		// Token: 0x06001EE5 RID: 7909 RVA: 0x0005F01C File Offset: 0x0005D21C
		public RawEventRow(ushort EventFlags, uint Name, uint EventType)
		{
			this.EventFlags = EventFlags;
			this.Name = Name;
			this.EventType = EventType;
		}

		// Token: 0x1700090F RID: 2319
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.EventFlags;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.EventType;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C26 RID: 3110
		public readonly ushort EventFlags;

		// Token: 0x04000C27 RID: 3111
		public readonly uint Name;

		// Token: 0x04000C28 RID: 3112
		public readonly uint EventType;
	}
}
