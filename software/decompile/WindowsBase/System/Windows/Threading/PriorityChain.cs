using System;

namespace System.Windows.Threading
{
	// Token: 0x02000177 RID: 375
	internal class PriorityChain<T>
	{
		// Token: 0x06000E8A RID: 3722 RVA: 0x000542B5 File Offset: 0x000528B5
		public PriorityChain(DispatcherPriority priority)
		{
			this._priority = priority;
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x000542C4 File Offset: 0x000528C4
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x000542CC File Offset: 0x000528CC
		public DispatcherPriority Priority
		{
			get
			{
				return this._priority;
			}
			set
			{
				this._priority = value;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x000542D5 File Offset: 0x000528D5
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x000542DD File Offset: 0x000528DD
		public int Count
		{
			get
			{
				return this._count;
			}
			set
			{
				this._count = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x000542E6 File Offset: 0x000528E6
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x000542EE File Offset: 0x000528EE
		public PriorityItem<T> Head
		{
			get
			{
				return this._head;
			}
			set
			{
				this._head = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000542F7 File Offset: 0x000528F7
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x000542FF File Offset: 0x000528FF
		public PriorityItem<T> Tail
		{
			get
			{
				return this._tail;
			}
			set
			{
				this._tail = value;
			}
		}

		// Token: 0x04001229 RID: 4649
		private PriorityItem<T> _head;

		// Token: 0x0400122A RID: 4650
		private PriorityItem<T> _tail;

		// Token: 0x0400122B RID: 4651
		private DispatcherPriority _priority;

		// Token: 0x0400122C RID: 4652
		private int _count;
	}
}
