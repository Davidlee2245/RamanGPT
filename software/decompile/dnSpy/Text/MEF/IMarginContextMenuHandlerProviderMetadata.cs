using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.MEF
{
	// Token: 0x0200009C RID: 156
	[NullableContext(1)]
	public interface IMarginContextMenuHandlerProviderMetadata
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005F4 RID: 1524
		[DefaultValue(null)]
		IEnumerable<string> TextViewRoles { get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005F5 RID: 1525
		string MarginName { get; }
	}
}
