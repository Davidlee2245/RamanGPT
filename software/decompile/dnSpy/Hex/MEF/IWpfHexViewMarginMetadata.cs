using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.MEF
{
	// Token: 0x0200035E RID: 862
	[NullableContext(1)]
	public interface IWpfHexViewMarginMetadata : IOrderableTextViewRoleMetadata, ITextViewRoleMetadata, IOrderable
	{
		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001DF5 RID: 7669
		string MarginContainer { get; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001DF6 RID: 7670
		[DefaultValue(1.0)]
		double GridCellLength { get; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001DF7 RID: 7671
		[DefaultValue(GridUnitType.Auto)]
		GridUnitType GridUnitType { get; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001DF8 RID: 7672
		[DefaultValue(null)]
		string OptionName { get; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001DF9 RID: 7673
		[DefaultValue(null)]
		IEnumerable<string> Replaces { get; }
	}
}
