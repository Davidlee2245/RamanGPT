using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.DnSpy.Metadata;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents
{
	// Token: 0x02000505 RID: 1285
	[Export(typeof(IDsDocumentServiceProvider))]
	internal sealed class DsDocumentServiceProvider : IDsDocumentServiceProvider
	{
		// Token: 0x060029A9 RID: 10665 RVA: 0x000ACFC8 File Offset: 0x000AB1C8
		[ImportingConstructor]
		private DsDocumentServiceProvider(IDsDocumentServiceSettings documentServiceSettings, [ImportMany] IDsDocumentProvider[] documentProviders, [ImportMany] Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>[] runtimeAsmResolvers)
		{
			this.documentServiceSettings = documentServiceSettings;
			this.documentProviders = documentProviders;
			this.runtimeAsmResolvers = runtimeAsmResolvers;
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x000ACFE5 File Offset: 0x000AB1E5
		public IDsDocumentService Create()
		{
			return new DsDocumentService(this.documentServiceSettings, this.documentProviders, this.runtimeAsmResolvers);
		}

		// Token: 0x0400100D RID: 4109
		private readonly IDsDocumentServiceSettings documentServiceSettings;

		// Token: 0x0400100E RID: 4110
		private readonly IDsDocumentProvider[] documentProviders;

		// Token: 0x0400100F RID: 4111
		private readonly Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>[] runtimeAsmResolvers;
	}
}
