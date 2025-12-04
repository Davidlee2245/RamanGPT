using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200028D RID: 653
	public readonly struct RawImplMapRow
	{
		// Token: 0x06001EF5 RID: 7925 RVA: 0x0005F228 File Offset: 0x0005D428
		public RawImplMapRow(ushort MappingFlags, uint MemberForwarded, uint ImportName, uint ImportScope)
		{
			this.MappingFlags = MappingFlags;
			this.MemberForwarded = MemberForwarded;
			this.ImportName = ImportName;
			this.ImportScope = ImportScope;
		}

		// Token: 0x17000917 RID: 2327
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.MappingFlags;
					break;
				case 1:
					result = this.MemberForwarded;
					break;
				case 2:
					result = this.ImportName;
					break;
				case 3:
					result = this.ImportScope;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C37 RID: 3127
		public readonly ushort MappingFlags;

		// Token: 0x04000C38 RID: 3128
		public readonly uint MemberForwarded;

		// Token: 0x04000C39 RID: 3129
		public readonly uint ImportName;

		// Token: 0x04000C3A RID: 3130
		public readonly uint ImportScope;
	}
}
