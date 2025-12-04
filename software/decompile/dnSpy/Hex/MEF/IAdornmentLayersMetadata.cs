using System;
using System.ComponentModel;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.MEF
{
	// Token: 0x02000359 RID: 857
	public interface IAdornmentLayersMetadata : IOrderable
	{
		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001DF1 RID: 7665
		[DefaultValue(false)]
		bool IsOverlayLayer { get; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001DF2 RID: 7666
		[DefaultValue(HexLayerKind.Normal)]
		HexLayerKind LayerKind { get; }
	}
}
