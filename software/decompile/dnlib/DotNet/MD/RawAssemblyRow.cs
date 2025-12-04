using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000291 RID: 657
	public readonly struct RawAssemblyRow
	{
		// Token: 0x06001EFD RID: 7933 RVA: 0x0005F330 File Offset: 0x0005D530
		public RawAssemblyRow(uint HashAlgId, ushort MajorVersion, ushort MinorVersion, ushort BuildNumber, ushort RevisionNumber, uint Flags, uint PublicKey, uint Name, uint Locale)
		{
			this.HashAlgId = HashAlgId;
			this.MajorVersion = MajorVersion;
			this.MinorVersion = MinorVersion;
			this.BuildNumber = BuildNumber;
			this.RevisionNumber = RevisionNumber;
			this.Flags = Flags;
			this.PublicKey = PublicKey;
			this.Name = Name;
			this.Locale = Locale;
		}

		// Token: 0x1700091B RID: 2331
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.HashAlgId;
					break;
				case 1:
					result = (uint)this.MajorVersion;
					break;
				case 2:
					result = (uint)this.MinorVersion;
					break;
				case 3:
					result = (uint)this.BuildNumber;
					break;
				case 4:
					result = (uint)this.RevisionNumber;
					break;
				case 5:
					result = this.Flags;
					break;
				case 6:
					result = this.PublicKey;
					break;
				case 7:
					result = this.Name;
					break;
				case 8:
					result = this.Locale;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C40 RID: 3136
		public readonly uint HashAlgId;

		// Token: 0x04000C41 RID: 3137
		public readonly ushort MajorVersion;

		// Token: 0x04000C42 RID: 3138
		public readonly ushort MinorVersion;

		// Token: 0x04000C43 RID: 3139
		public readonly ushort BuildNumber;

		// Token: 0x04000C44 RID: 3140
		public readonly ushort RevisionNumber;

		// Token: 0x04000C45 RID: 3141
		public readonly uint Flags;

		// Token: 0x04000C46 RID: 3142
		public readonly uint PublicKey;

		// Token: 0x04000C47 RID: 3143
		public readonly uint Name;

		// Token: 0x04000C48 RID: 3144
		public readonly uint Locale;
	}
}
