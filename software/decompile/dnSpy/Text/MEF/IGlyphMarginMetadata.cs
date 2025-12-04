using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000098 RID: 152
	[NullableContext(1)]
	public interface IGlyphMarginMetadata
	{
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005F2 RID: 1522
		[DefaultValue(null)]
		IEnumerable<string> GlyphMargins { get; }
	}
}
