using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Hex.MEF
{
	// Token: 0x02000363 RID: 867
	[NullableContext(1)]
	public interface IMarginContextMenuHandlerProviderMetadata
	{
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001DFC RID: 7676
		[DefaultValue(null)]
		IEnumerable<string> TextViewRoles { get; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001DFD RID: 7677
		string MarginName { get; }
	}
}
