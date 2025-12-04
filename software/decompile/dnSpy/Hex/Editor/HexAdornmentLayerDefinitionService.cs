using System;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000426 RID: 1062
	internal abstract class HexAdornmentLayerDefinitionService
	{
		// Token: 0x0600234D RID: 9037
		public abstract MetadataAndOrder<IAdornmentLayersMetadata>? GetLayerDefinition(string name);
	}
}
