using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000298 RID: 664
	public readonly struct RawExportedTypeRow
	{
		// Token: 0x06001F0B RID: 7947 RVA: 0x0005F673 File Offset: 0x0005D873
		public RawExportedTypeRow(uint Flags, uint TypeDefId, uint TypeName, uint TypeNamespace, uint Implementation)
		{
			this.Flags = Flags;
			this.TypeDefId = TypeDefId;
			this.TypeName = TypeName;
			this.TypeNamespace = TypeNamespace;
			this.Implementation = Implementation;
		}

		// Token: 0x17000922 RID: 2338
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
					result = this.TypeDefId;
					break;
				case 2:
					result = this.TypeName;
					break;
				case 3:
					result = this.TypeNamespace;
					break;
				case 4:
					result = this.Implementation;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C5F RID: 3167
		public readonly uint Flags;

		// Token: 0x04000C60 RID: 3168
		public readonly uint TypeDefId;

		// Token: 0x04000C61 RID: 3169
		public readonly uint TypeName;

		// Token: 0x04000C62 RID: 3170
		public readonly uint TypeNamespace;

		// Token: 0x04000C63 RID: 3171
		public readonly uint Implementation;
	}
}
