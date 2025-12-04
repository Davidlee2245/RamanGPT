using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000095 RID: 149
	[NullableContext(1)]
	public interface IWpfTextViewMarginMetadata : IOrderableContentTypeAndTextViewRoleMetadata, IContentTypeAndTextViewRoleMetadata, IContentTypeMetadata, ITextViewRoleMetadata, IOrderable
	{
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005EC RID: 1516
		string MarginContainer { get; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005ED RID: 1517
		[DefaultValue(1.0)]
		double GridCellLength { get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005EE RID: 1518
		[DefaultValue(GridUnitType.Auto)]
		GridUnitType GridUnitType { get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005EF RID: 1519
		[DefaultValue(null)]
		string OptionName { get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005F0 RID: 1520
		[DefaultValue(null)]
		IEnumerable<string> Replaces { get; }
	}
}
