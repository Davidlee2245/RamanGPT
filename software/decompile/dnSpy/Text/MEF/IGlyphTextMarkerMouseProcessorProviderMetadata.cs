using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x0200009B RID: 155
	[NullableContext(1)]
	public interface IGlyphTextMarkerMouseProcessorProviderMetadata : IOrderable
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F3 RID: 1523
		[DefaultValue(null)]
		IEnumerable<string> TextViewRoles { get; }
	}
}
