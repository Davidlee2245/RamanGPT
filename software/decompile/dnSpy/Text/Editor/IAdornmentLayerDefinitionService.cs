using System;
using dnSpy.Text.MEF;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000107 RID: 263
	internal interface IAdornmentLayerDefinitionService
	{
		// Token: 0x060008DB RID: 2267
		MetadataAndOrder<IAdornmentLayersMetadata>? GetLayerDefinition(string name);
	}
}
