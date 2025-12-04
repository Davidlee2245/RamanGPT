using System;

namespace System.Windows
{
	// Token: 0x020000DC RID: 220
	public static class ContentOperations
	{
		// Token: 0x06000688 RID: 1672 RVA: 0x00093DC9 File Offset: 0x000923C9
		public static DependencyObject GetParent(ContentElement reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			return reference._parent;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00093DE0 File Offset: 0x000923E0
		public static void SetParent(ContentElement reference, DependencyObject parent)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			DependencyObject parent2 = reference._parent;
			reference._parent = parent;
			reference.OnContentParentChanged(parent2);
		}
	}
}
