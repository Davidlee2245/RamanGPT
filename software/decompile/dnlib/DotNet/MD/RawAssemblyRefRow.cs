using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000294 RID: 660
	public readonly struct RawAssemblyRefRow
	{
		// Token: 0x06001F03 RID: 7939 RVA: 0x0005F490 File Offset: 0x0005D690
		public RawAssemblyRefRow(ushort MajorVersion, ushort MinorVersion, ushort BuildNumber, ushort RevisionNumber, uint Flags, uint PublicKeyOrToken, uint Name, uint Locale, uint HashValue)
		{
			this.MajorVersion = MajorVersion;
			this.MinorVersion = MinorVersion;
			this.BuildNumber = BuildNumber;
			this.RevisionNumber = RevisionNumber;
			this.Flags = Flags;
			this.PublicKeyOrToken = PublicKeyOrToken;
			this.Name = Name;
			this.Locale = Locale;
			this.HashValue = HashValue;
		}

		// Token: 0x1700091E RID: 2334
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.MajorVersion;
					break;
				case 1:
					result = (uint)this.MinorVersion;
					break;
				case 2:
					result = (uint)this.BuildNumber;
					break;
				case 3:
					result = (uint)this.RevisionNumber;
					break;
				case 4:
					result = this.Flags;
					break;
				case 5:
					result = this.PublicKeyOrToken;
					break;
				case 6:
					result = this.Name;
					break;
				case 7:
					result = this.Locale;
					break;
				case 8:
					result = this.HashValue;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C4D RID: 3149
		public readonly ushort MajorVersion;

		// Token: 0x04000C4E RID: 3150
		public readonly ushort MinorVersion;

		// Token: 0x04000C4F RID: 3151
		public readonly ushort BuildNumber;

		// Token: 0x04000C50 RID: 3152
		public readonly ushort RevisionNumber;

		// Token: 0x04000C51 RID: 3153
		public readonly uint Flags;

		// Token: 0x04000C52 RID: 3154
		public readonly uint PublicKeyOrToken;

		// Token: 0x04000C53 RID: 3155
		public readonly uint Name;

		// Token: 0x04000C54 RID: 3156
		public readonly uint Locale;

		// Token: 0x04000C55 RID: 3157
		public readonly uint HashValue;
	}
}
