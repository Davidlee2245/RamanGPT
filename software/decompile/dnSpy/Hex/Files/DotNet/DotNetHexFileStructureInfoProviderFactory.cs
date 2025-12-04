using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C1 RID: 961
	[Export(typeof(HexFileStructureInfoProviderFactory))]
	[Name("DotNet")]
	[Order(Before = "Default")]
	internal sealed class DotNetHexFileStructureInfoProviderFactory : HexFileStructureInfoProviderFactory
	{
		// Token: 0x060020F3 RID: 8435 RVA: 0x00082EB4 File Offset: 0x000810B4
		public override HexFileStructureInfoProvider Create(HexView hexView)
		{
			return new DotNetHexFileStructureInfoProvider();
		}
	}
}
