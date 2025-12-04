using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B5 RID: 949
	[Export(typeof(HexFileStructureInfoProviderFactory))]
	[Name("PE")]
	[Order(Before = "Default")]
	internal sealed class PeHexFileStructureInfoProviderFactory : HexFileStructureInfoProviderFactory
	{
		// Token: 0x0600205D RID: 8285 RVA: 0x0007F89F File Offset: 0x0007DA9F
		public override HexFileStructureInfoProvider Create(HexView hexView)
		{
			return new PeHexFileStructureInfoProvider();
		}
	}
}
