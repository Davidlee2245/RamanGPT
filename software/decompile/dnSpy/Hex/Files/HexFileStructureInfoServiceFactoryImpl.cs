using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A8 RID: 936
	[Export(typeof(HexFileStructureInfoServiceFactory))]
	internal sealed class HexFileStructureInfoServiceFactoryImpl : HexFileStructureInfoServiceFactory
	{
		// Token: 0x06001FE3 RID: 8163 RVA: 0x0007CFAD File Offset: 0x0007B1AD
		[ImportingConstructor]
		private HexFileStructureInfoServiceFactoryImpl(HexBufferFileServiceFactory hexBufferFileServiceFactory, [ImportMany] IEnumerable<Lazy<HexFileStructureInfoProviderFactory, IOrderable>> hexFileStructureInfoProviderFactories)
		{
			this.hexBufferFileServiceFactory = hexBufferFileServiceFactory;
			this.hexFileStructureInfoProviderFactories = Orderer.Order<HexFileStructureInfoProviderFactory, IOrderable>(hexFileStructureInfoProviderFactories).ToArray<Lazy<HexFileStructureInfoProviderFactory, IOrderable>>();
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x0007CFD0 File Offset: 0x0007B1D0
		public override HexFileStructureInfoService Create(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return hexView.Properties.GetOrCreateSingletonProperty<HexFileStructureInfoServiceImpl>(typeof(HexFileStructureInfoServiceImpl), () => new HexFileStructureInfoServiceImpl(hexView, this.hexBufferFileServiceFactory, this.hexFileStructureInfoProviderFactories));
		}

		// Token: 0x04000BCB RID: 3019
		private readonly HexBufferFileServiceFactory hexBufferFileServiceFactory;

		// Token: 0x04000BCC RID: 3020
		private readonly Lazy<HexFileStructureInfoProviderFactory, IOrderable>[] hexFileStructureInfoProviderFactories;
	}
}
