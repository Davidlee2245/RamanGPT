using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000297 RID: 663
	public readonly struct RawFileRow
	{
		// Token: 0x06001F09 RID: 7945 RVA: 0x0005F61C File Offset: 0x0005D81C
		public RawFileRow(uint Flags, uint Name, uint HashValue)
		{
			this.Flags = Flags;
			this.Name = Name;
			this.HashValue = HashValue;
		}

		// Token: 0x17000921 RID: 2337
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Flags;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.HashValue;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C5C RID: 3164
		public readonly uint Flags;

		// Token: 0x04000C5D RID: 3165
		public readonly uint Name;

		// Token: 0x04000C5E RID: 3166
		public readonly uint HashValue;
	}
}
