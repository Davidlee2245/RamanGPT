using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003CC RID: 972
	[Export(typeof(StructureProviderFactory))]
	[Name("DotNet")]
	[Order(After = "PE")]
	internal sealed class DotNetStructureProviderFactory : StructureProviderFactory
	{
		// Token: 0x06002167 RID: 8551 RVA: 0x000863BA File Offset: 0x000845BA
		public override StructureProvider Create(HexBufferFile file)
		{
			return new DotNetStructureProvider(file);
		}
	}
}
