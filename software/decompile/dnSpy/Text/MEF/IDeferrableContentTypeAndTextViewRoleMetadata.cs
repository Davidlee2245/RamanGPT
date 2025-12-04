using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.MEF
{
	// Token: 0x02000096 RID: 150
	public interface IDeferrableContentTypeAndTextViewRoleMetadata : IContentTypeAndTextViewRoleMetadata, IContentTypeMetadata, ITextViewRoleMetadata
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005F1 RID: 1521
		[Nullable(1)]
		[DefaultValue(null)]
		string OptionName { [NullableContext(1)] get; }
	}
}
