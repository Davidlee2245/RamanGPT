using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003DE RID: 990
	internal sealed class MultiResourceStructureProvider : StructureProvider
	{
		// Token: 0x060021C5 RID: 8645 RVA: 0x00088D85 File Offset: 0x00086F85
		public MultiResourceStructureProvider(HexBufferFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x00088DA3 File Offset: 0x00086FA3
		public override bool Initialize()
		{
			this.multiFileResources = DotNetMultiFileResourcesImpl.TryRead(this.file);
			return this.multiFileResources != null;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x00088DBF File Offset: 0x00086FBF
		public override ComplexData GetStructure(HexPosition position)
		{
			DotNetMultiFileResourcesImpl dotNetMultiFileResourcesImpl = this.multiFileResources;
			if (dotNetMultiFileResourcesImpl == null)
			{
				return null;
			}
			return dotNetMultiFileResourcesImpl.GetStructure(position);
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x00088DD3 File Offset: 0x00086FD3
		public override ComplexData GetStructure(string id)
		{
			if (!(id == "MultiFileResource"))
			{
				return null;
			}
			DotNetMultiFileResourcesImpl dotNetMultiFileResourcesImpl = this.multiFileResources;
			if (dotNetMultiFileResourcesImpl == null)
			{
				return null;
			}
			return dotNetMultiFileResourcesImpl.Header;
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x00088DF5 File Offset: 0x00086FF5
		public override THeader GetHeaders<THeader>()
		{
			return this.multiFileResources as THeader;
		}

		// Token: 0x04000D0C RID: 3340
		private readonly HexBufferFile file;

		// Token: 0x04000D0D RID: 3341
		private DotNetMultiFileResourcesImpl multiFileResources;
	}
}
