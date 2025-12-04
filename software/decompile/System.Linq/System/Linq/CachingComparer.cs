using System;

namespace System.Linq
{
	// Token: 0x0200005C RID: 92
	internal abstract class CachingComparer<TElement>
	{
		// Token: 0x0600039F RID: 927
		internal abstract int Compare(TElement element, bool cacheLower);

		// Token: 0x060003A0 RID: 928
		internal abstract void SetElement(TElement element);
	}
}
