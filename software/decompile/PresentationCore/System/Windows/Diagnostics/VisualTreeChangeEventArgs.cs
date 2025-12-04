using System;

namespace System.Windows.Diagnostics
{
	// Token: 0x02000572 RID: 1394
	public class VisualTreeChangeEventArgs : EventArgs
	{
		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x0600383F RID: 14399 RVA: 0x00149F19 File Offset: 0x00148519
		// (set) Token: 0x06003840 RID: 14400 RVA: 0x00149F21 File Offset: 0x00148521
		public DependencyObject Parent { get; private set; }

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06003841 RID: 14401 RVA: 0x00149F2A File Offset: 0x0014852A
		// (set) Token: 0x06003842 RID: 14402 RVA: 0x00149F32 File Offset: 0x00148532
		public DependencyObject Child { get; private set; }

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06003843 RID: 14403 RVA: 0x00149F3B File Offset: 0x0014853B
		// (set) Token: 0x06003844 RID: 14404 RVA: 0x00149F43 File Offset: 0x00148543
		public int ChildIndex { get; private set; }

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06003845 RID: 14405 RVA: 0x00149F4C File Offset: 0x0014854C
		// (set) Token: 0x06003846 RID: 14406 RVA: 0x00149F54 File Offset: 0x00148554
		public VisualTreeChangeType ChangeType { get; private set; }

		// Token: 0x06003847 RID: 14407 RVA: 0x00149F5D File Offset: 0x0014855D
		public VisualTreeChangeEventArgs(DependencyObject parent, DependencyObject child, int childIndex, VisualTreeChangeType changeType)
		{
			this.Parent = parent;
			this.Child = child;
			this.ChildIndex = childIndex;
			this.ChangeType = changeType;
		}
	}
}
