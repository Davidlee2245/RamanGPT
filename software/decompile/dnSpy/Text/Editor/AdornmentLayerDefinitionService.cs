using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000BE RID: 190
	[Export(typeof(IAdornmentLayerDefinitionService))]
	internal sealed class AdornmentLayerDefinitionService : IAdornmentLayerDefinitionService
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x00020374 File Offset: 0x0001E574
		[ImportingConstructor]
		private AdornmentLayerDefinitionService([ImportMany] IEnumerable<Lazy<AdornmentLayerDefinition, IAdornmentLayersMetadata>> adornmentLayerDefinitions)
		{
			this.adornmentLayerDefinitions = Orderer.Order<AdornmentLayerDefinition, IAdornmentLayersMetadata>(adornmentLayerDefinitions).ToArray<Lazy<AdornmentLayerDefinition, IAdornmentLayersMetadata>>();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00020390 File Offset: 0x0001E590
		public MetadataAndOrder<IAdornmentLayersMetadata>? GetLayerDefinition(string name)
		{
			for (int i = 0; i < this.adornmentLayerDefinitions.Length; i++)
			{
				Lazy<AdornmentLayerDefinition, IAdornmentLayersMetadata> def = this.adornmentLayerDefinitions[i];
				if (StringComparer.Ordinal.Equals(name, def.Metadata.Name))
				{
					return new MetadataAndOrder<IAdornmentLayersMetadata>?(new MetadataAndOrder<IAdornmentLayersMetadata>(def.Metadata, i));
				}
			}
			return null;
		}

		// Token: 0x0400024A RID: 586
		private readonly Lazy<AdornmentLayerDefinition, IAdornmentLayersMetadata>[] adornmentLayerDefinitions;
	}
}
