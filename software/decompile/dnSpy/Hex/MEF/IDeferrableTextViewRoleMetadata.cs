using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dnSpy.Hex.MEF
{
	// Token: 0x0200035F RID: 863
	[NullableContext(1)]
	public interface IDeferrableTextViewRoleMetadata : ITextViewRoleMetadata
	{
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001DFA RID: 7674
		[DefaultValue(null)]
		string OptionName { get; }
	}
}
