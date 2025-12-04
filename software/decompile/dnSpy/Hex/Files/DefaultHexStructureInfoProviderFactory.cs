using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A1 RID: 929
	[Export(typeof(HexStructureInfoProviderFactory))]
	[Name("DefaultHexFileStructure")]
	internal sealed class DefaultHexStructureInfoProviderFactory : HexStructureInfoProviderFactory
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x0007BB5F File Offset: 0x00079D5F
		[ImportingConstructor]
		private DefaultHexStructureInfoProviderFactory(HexBufferFileServiceFactory hexBufferFileServiceFactory, HexFileStructureInfoServiceFactory hexFileStructureInfoServiceFactory)
		{
			this.hexBufferFileServiceFactory = hexBufferFileServiceFactory;
			this.hexFileStructureInfoServiceFactory = hexFileStructureInfoServiceFactory;
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x0007BB75 File Offset: 0x00079D75
		public override HexStructureInfoProvider Create(HexView hexView)
		{
			return new DefaultHexStructureInfoProvider(hexView, this.hexBufferFileServiceFactory, this.hexFileStructureInfoServiceFactory);
		}

		// Token: 0x04000BAB RID: 2987
		private readonly HexBufferFileServiceFactory hexBufferFileServiceFactory;

		// Token: 0x04000BAC RID: 2988
		private readonly HexFileStructureInfoServiceFactory hexFileStructureInfoServiceFactory;
	}
}
