using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200029E RID: 670
	public readonly struct RawDocumentRow
	{
		// Token: 0x06001F18 RID: 7960 RVA: 0x0005F8BB File Offset: 0x0005DABB
		public RawDocumentRow(uint Name, uint HashAlgorithm, uint Hash, uint Language)
		{
			this.Name = Name;
			this.HashAlgorithm = HashAlgorithm;
			this.Hash = Hash;
			this.Language = Language;
		}

		// Token: 0x17000928 RID: 2344
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Name;
					break;
				case 1:
					result = this.HashAlgorithm;
					break;
				case 2:
					result = this.Hash;
					break;
				case 3:
					result = this.Language;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C73 RID: 3187
		public readonly uint Name;

		// Token: 0x04000C74 RID: 3188
		public readonly uint HashAlgorithm;

		// Token: 0x04000C75 RID: 3189
		public readonly uint Hash;

		// Token: 0x04000C76 RID: 3190
		public readonly uint Language;
	}
}
