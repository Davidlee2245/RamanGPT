using System;

namespace dnSpy.Controls
{
	// Token: 0x020006C2 RID: 1730
	internal sealed class StackedContentChildImpl : IStackedContentChild
	{
		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x000D166C File Offset: 0x000CF86C
		public object UIObject { get; }

		// Token: 0x06003454 RID: 13396 RVA: 0x000D1674 File Offset: 0x000CF874
		public StackedContentChildImpl(object uiObject)
		{
			this.UIObject = uiObject;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x000D1684 File Offset: 0x000CF884
		public static IStackedContentChild GetOrCreate(object uiObjectOwner, object uiObject)
		{
			IStackedContentChild scc = uiObjectOwner as IStackedContentChild;
			if (scc != null)
			{
				return scc;
			}
			return new StackedContentChildImpl(uiObject);
		}
	}
}
