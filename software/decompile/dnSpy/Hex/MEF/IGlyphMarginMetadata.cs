using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Hex.MEF
{
	// Token: 0x02000360 RID: 864
	[NullableContext(1)]
	public interface IGlyphMarginMetadata
	{
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001DFB RID: 7675
		[DefaultValue(null)]
		IEnumerable<string> GlyphMargins { get; }
	}
}
