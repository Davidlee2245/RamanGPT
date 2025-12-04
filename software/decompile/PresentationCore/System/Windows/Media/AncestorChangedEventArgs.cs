using System;

namespace System.Windows.Media
{
	// Token: 0x020003FE RID: 1022
	internal class AncestorChangedEventArgs
	{
		// Token: 0x06002B76 RID: 11126 RVA: 0x0011B987 File Offset: 0x00119F87
		public AncestorChangedEventArgs(DependencyObject subRoot, DependencyObject oldParent)
		{
			this._subRoot = subRoot;
			this._oldParent = oldParent;
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x0011B99D File Offset: 0x00119F9D
		public DependencyObject Ancestor
		{
			get
			{
				return this._subRoot;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06002B78 RID: 11128 RVA: 0x0011B9A5 File Offset: 0x00119FA5
		public DependencyObject OldParent
		{
			get
			{
				return this._oldParent;
			}
		}

		// Token: 0x04001DC9 RID: 7625
		private DependencyObject _subRoot;

		// Token: 0x04001DCA RID: 7626
		private DependencyObject _oldParent;
	}
}
