using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace dnSpy.Hex.MEF
{
	// Token: 0x0200035B RID: 859
	[NullableContext(1)]
	public interface ITaggerMetadata
	{
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001DF3 RID: 7667
		IEnumerable<Type> TagTypes { get; }
	}
}
