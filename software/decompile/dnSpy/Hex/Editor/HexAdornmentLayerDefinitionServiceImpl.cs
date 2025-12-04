using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000427 RID: 1063
	[Export(typeof(HexAdornmentLayerDefinitionService))]
	internal sealed class HexAdornmentLayerDefinitionServiceImpl : HexAdornmentLayerDefinitionService
	{
		// Token: 0x0600234F RID: 9039 RVA: 0x00092440 File Offset: 0x00090640
		[ImportingConstructor]
		private HexAdornmentLayerDefinitionServiceImpl([ImportMany] IEnumerable<Lazy<HexAdornmentLayerDefinition, IAdornmentLayersMetadata>> adornmentLayerDefinitions)
		{
			this.adornmentLayerDefinitions = Orderer.Order<HexAdornmentLayerDefinition, IAdornmentLayersMetadata>(adornmentLayerDefinitions).ToArray<Lazy<HexAdornmentLayerDefinition, IAdornmentLayersMetadata>>();
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x0009245C File Offset: 0x0009065C
		public override MetadataAndOrder<IAdornmentLayersMetadata>? GetLayerDefinition(string name)
		{
			for (int i = 0; i < this.adornmentLayerDefinitions.Length; i++)
			{
				Lazy<HexAdornmentLayerDefinition, IAdornmentLayersMetadata> def = this.adornmentLayerDefinitions[i];
				if (StringComparer.Ordinal.Equals(name, def.Metadata.Name))
				{
					return new MetadataAndOrder<IAdornmentLayersMetadata>?(new MetadataAndOrder<IAdornmentLayersMetadata>(def.Metadata, i));
				}
			}
			return null;
		}

		// Token: 0x04000DB2 RID: 3506
		private readonly Lazy<HexAdornmentLayerDefinition, IAdornmentLayersMetadata>[] adornmentLayerDefinitions;
	}
}
