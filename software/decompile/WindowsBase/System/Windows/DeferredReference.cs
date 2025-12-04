using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000140 RID: 320
	[FriendAccessAllowed]
	internal abstract class DeferredReference
	{
		// Token: 0x06000B2F RID: 2863
		internal abstract object GetValue(BaseValueSourceInternal valueSource);

		// Token: 0x06000B30 RID: 2864
		internal abstract Type GetValueType();
	}
}
