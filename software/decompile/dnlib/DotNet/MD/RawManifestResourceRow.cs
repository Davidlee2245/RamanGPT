using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000299 RID: 665
	public readonly struct RawManifestResourceRow
	{
		// Token: 0x06001F0D RID: 7949 RVA: 0x0005F6F5 File Offset: 0x0005D8F5
		public RawManifestResourceRow(uint Offset, uint Flags, uint Name, uint Implementation)
		{
			this.Offset = Offset;
			this.Flags = Flags;
			this.Name = Name;
			this.Implementation = Implementation;
		}

		// Token: 0x17000923 RID: 2339
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Offset;
					break;
				case 1:
					result = this.Flags;
					break;
				case 2:
					result = this.Name;
					break;
				case 3:
					result = this.Implementation;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C64 RID: 3172
		public readonly uint Offset;

		// Token: 0x04000C65 RID: 3173
		public readonly uint Flags;

		// Token: 0x04000C66 RID: 3174
		public readonly uint Name;

		// Token: 0x04000C67 RID: 3175
		public readonly uint Implementation;
	}
}
