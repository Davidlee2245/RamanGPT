using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000272 RID: 626
	public readonly struct RawTypeRefRow
	{
		// Token: 0x06001EBF RID: 7871 RVA: 0x0005EA75 File Offset: 0x0005CC75
		public RawTypeRefRow(uint ResolutionScope, uint Name, uint Namespace)
		{
			this.ResolutionScope = ResolutionScope;
			this.Name = Name;
			this.Namespace = Namespace;
		}

		// Token: 0x170008FC RID: 2300
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.ResolutionScope;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.Namespace;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000BF4 RID: 3060
		public readonly uint ResolutionScope;

		// Token: 0x04000BF5 RID: 3061
		public readonly uint Name;

		// Token: 0x04000BF6 RID: 3062
		public readonly uint Namespace;
	}
}
