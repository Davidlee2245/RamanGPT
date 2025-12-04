using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000094 RID: 148
	[NullableContext(1)]
	public interface IContentTypeDefinitionMetadata
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005E9 RID: 1513
		[DefaultValue(null)]
		IEnumerable<string> BaseDefinition { get; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005EA RID: 1514
		string Name { get; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005EB RID: 1515
		[DefaultValue(null)]
		string MimeType { get; }
	}
}
