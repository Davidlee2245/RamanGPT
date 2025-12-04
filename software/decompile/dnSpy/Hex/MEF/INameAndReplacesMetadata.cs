using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Hex.MEF
{
	// Token: 0x02000358 RID: 856
	[NullableContext(1)]
	public interface INameAndReplacesMetadata
	{
		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001DEF RID: 7663
		[DefaultValue(null)]
		string Name { get; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001DF0 RID: 7664
		[DefaultValue(null)]
		IEnumerable<string> Replaces { get; }
	}
}
