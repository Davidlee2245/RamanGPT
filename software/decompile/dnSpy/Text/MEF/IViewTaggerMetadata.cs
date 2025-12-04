using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000092 RID: 146
	public interface IViewTaggerMetadata : INamedTaggerMetadata, ITaggerMetadata, IContentTypeMetadata, INamedContentTypeMetadata, INameAndReplacesMetadata
	{
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005E6 RID: 1510
		[Nullable(1)]
		[DefaultValue(null)]
		IEnumerable<string> TextViewRoles { [NullableContext(1)] get; }
	}
}
