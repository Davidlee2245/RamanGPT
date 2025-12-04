using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000288 RID: 648
	public readonly struct RawPropertyRow
	{
		// Token: 0x06001EEB RID: 7915 RVA: 0x0005F0D4 File Offset: 0x0005D2D4
		public RawPropertyRow(ushort PropFlags, uint Name, uint Type)
		{
			this.PropFlags = PropFlags;
			this.Name = Name;
			this.Type = Type;
		}

		// Token: 0x17000912 RID: 2322
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.PropFlags;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.Type;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C2C RID: 3116
		public readonly ushort PropFlags;

		// Token: 0x04000C2D RID: 3117
		public readonly uint Name;

		// Token: 0x04000C2E RID: 3118
		public readonly uint Type;
	}
}
