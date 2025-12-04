using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Hex.MEF
{
	// Token: 0x0200035D RID: 861
	public interface IViewTaggerMetadata : INamedTaggerMetadata, ITaggerMetadata, INameAndReplacesMetadata
	{
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001DF4 RID: 7668
		[Nullable(1)]
		[DefaultValue(null)]
		IEnumerable<string> TextViewRoles { [NullableContext(1)] get; }
	}
}
