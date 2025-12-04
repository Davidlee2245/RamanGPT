using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000090 RID: 144
	[NullableContext(1)]
	public interface ITaggerMetadata : IContentTypeMetadata
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005E5 RID: 1509
		IEnumerable<Type> TagTypes { get; }
	}
}
