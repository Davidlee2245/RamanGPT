using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DnSpy;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000402 RID: 1026
	[Export(typeof(HexFileStructureInfoProviderFactory))]
	[Name("dnSpy-DotNet")]
	[Order(Before = "Default")]
	internal sealed class DotNetHexFileStructureInfoProviderFactory : HexFileStructureInfoProviderFactory
	{
		// Token: 0x0600226A RID: 8810 RVA: 0x0008CF11 File Offset: 0x0008B111
		[ImportingConstructor]
		private DotNetHexFileStructureInfoProviderFactory(ToolTipCreatorFactory toolTipCreatorFactory)
		{
			this.toolTipCreatorFactory = toolTipCreatorFactory;
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x0008CF20 File Offset: 0x0008B120
		public override HexFileStructureInfoProvider Create(HexView hexView)
		{
			return new DotNetHexFileStructureInfoProvider(this.toolTipCreatorFactory);
		}

		// Token: 0x04000D60 RID: 3424
		private readonly ToolTipCreatorFactory toolTipCreatorFactory;
	}
}
