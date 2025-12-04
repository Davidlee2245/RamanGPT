using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003BA RID: 954
	[Export(typeof(StructureProviderFactory))]
	[Name("PE")]
	internal sealed class PeStructureProviderFactory : StructureProviderFactory
	{
		// Token: 0x060020B8 RID: 8376 RVA: 0x00081343 File Offset: 0x0007F543
		[ImportingConstructor]
		private PeStructureProviderFactory([ImportMany] IEnumerable<Lazy<PeFileLayoutProvider, IOrderable>> peFileLayoutProviders)
		{
			this.peFileLayoutProviders = Orderer.Order<PeFileLayoutProvider, IOrderable>(peFileLayoutProviders).ToArray<Lazy<PeFileLayoutProvider, IOrderable>>();
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x0008135C File Offset: 0x0007F55C
		public override StructureProvider Create(HexBufferFile file)
		{
			return new PeStructureProvider(file, this.peFileLayoutProviders);
		}

		// Token: 0x04000C58 RID: 3160
		private readonly Lazy<PeFileLayoutProvider, IOrderable>[] peFileLayoutProviders;
	}
}
