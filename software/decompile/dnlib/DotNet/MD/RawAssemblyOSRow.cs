using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000293 RID: 659
	public readonly struct RawAssemblyOSRow
	{
		// Token: 0x06001F01 RID: 7937 RVA: 0x0005F438 File Offset: 0x0005D638
		public RawAssemblyOSRow(uint OSPlatformId, uint OSMajorVersion, uint OSMinorVersion)
		{
			this.OSPlatformId = OSPlatformId;
			this.OSMajorVersion = OSMajorVersion;
			this.OSMinorVersion = OSMinorVersion;
		}

		// Token: 0x1700091D RID: 2333
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.OSPlatformId;
					break;
				case 1:
					result = this.OSMajorVersion;
					break;
				case 2:
					result = this.OSMinorVersion;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C4A RID: 3146
		public readonly uint OSPlatformId;

		// Token: 0x04000C4B RID: 3147
		public readonly uint OSMajorVersion;

		// Token: 0x04000C4C RID: 3148
		public readonly uint OSMinorVersion;
	}
}
