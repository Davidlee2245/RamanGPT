using System;
using System.ComponentModel;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x0200008E RID: 142
	public interface IAdornmentLayersMetadata : IOrderable
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005E3 RID: 1507
		[DefaultValue(false)]
		bool IsOverlayLayer { get; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005E4 RID: 1508
		[DefaultValue(LayerKind.Normal)]
		LayerKind LayerKind { get; }
	}
}
