using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DnSpy;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x020003FF RID: 1023
	[Export(typeof(HexFileStructureInfoProviderFactory))]
	[Name("Default")]
	internal sealed class DefaultHexFileStructureInfoProviderFactory : HexFileStructureInfoProviderFactory
	{
		// Token: 0x06002262 RID: 8802 RVA: 0x0008CDDE File Offset: 0x0008AFDE
		[ImportingConstructor]
		private DefaultHexFileStructureInfoProviderFactory(ToolTipCreatorFactory toolTipCreatorFactory, [ImportMany] IEnumerable<Lazy<HexFileImageReferenceProvider>> hexFileImageReferenceProviders)
		{
			this.toolTipCreatorFactory = toolTipCreatorFactory;
			this.hexFileImageReferenceProviders = hexFileImageReferenceProviders.ToArray<Lazy<HexFileImageReferenceProvider>>();
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x0008CDF9 File Offset: 0x0008AFF9
		public override HexFileStructureInfoProvider Create(HexView hexView)
		{
			return new DefaultHexFileStructureInfoProvider(this.toolTipCreatorFactory, this.hexFileImageReferenceProviders);
		}

		// Token: 0x04000D5C RID: 3420
		private readonly ToolTipCreatorFactory toolTipCreatorFactory;

		// Token: 0x04000D5D RID: 3421
		private readonly Lazy<HexFileImageReferenceProvider>[] hexFileImageReferenceProviders;
	}
}
