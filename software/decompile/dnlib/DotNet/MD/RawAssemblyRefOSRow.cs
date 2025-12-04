using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000296 RID: 662
	public readonly struct RawAssemblyRefOSRow
	{
		// Token: 0x06001F07 RID: 7943 RVA: 0x0005F5AF File Offset: 0x0005D7AF
		public RawAssemblyRefOSRow(uint OSPlatformId, uint OSMajorVersion, uint OSMinorVersion, uint AssemblyRef)
		{
			this.OSPlatformId = OSPlatformId;
			this.OSMajorVersion = OSMajorVersion;
			this.OSMinorVersion = OSMinorVersion;
			this.AssemblyRef = AssemblyRef;
		}

		// Token: 0x17000920 RID: 2336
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
				case 3:
					result = this.AssemblyRef;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C58 RID: 3160
		public readonly uint OSPlatformId;

		// Token: 0x04000C59 RID: 3161
		public readonly uint OSMajorVersion;

		// Token: 0x04000C5A RID: 3162
		public readonly uint OSMinorVersion;

		// Token: 0x04000C5B RID: 3163
		public readonly uint AssemblyRef;
	}
}
