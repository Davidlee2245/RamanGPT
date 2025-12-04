using System;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000405 RID: 1029
	internal sealed class HexMethodReference
	{
		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x0008DC10 File Offset: 0x0008BE10
		public HexBufferFile File { get; }

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x0008DC18 File Offset: 0x0008BE18
		public uint Token { get; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x0008DC20 File Offset: 0x0008BE20
		public uint? Offset { get; }

		// Token: 0x06002282 RID: 8834 RVA: 0x0008DC28 File Offset: 0x0008BE28
		public HexMethodReference(HexBufferFile file, uint token, uint? offset)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.File = file;
			this.Token = token;
			this.Offset = offset;
		}
	}
}
