using System;

namespace System.Windows.Threading
{
	// Token: 0x02000178 RID: 376
	internal class PriorityItem<T>
	{
		// Token: 0x06000E93 RID: 3731 RVA: 0x00054308 File Offset: 0x00052908
		public PriorityItem(T data)
		{
			this._data = data;
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00054317 File Offset: 0x00052917
		public T Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0005431F File Offset: 0x0005291F
		public bool IsQueued
		{
			get
			{
				return this._chain != null;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x0005432A File Offset: 0x0005292A
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00054332 File Offset: 0x00052932
		internal PriorityItem<T> SequentialPrev
		{
			get
			{
				return this._sequentialPrev;
			}
			set
			{
				this._sequentialPrev = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x0005433B File Offset: 0x0005293B
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00054343 File Offset: 0x00052943
		internal PriorityItem<T> SequentialNext
		{
			get
			{
				return this._sequentialNext;
			}
			set
			{
				this._sequentialNext = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x0005434C File Offset: 0x0005294C
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x00054354 File Offset: 0x00052954
		internal PriorityChain<T> Chain
		{
			get
			{
				return this._chain;
			}
			set
			{
				this._chain = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x0005435D File Offset: 0x0005295D
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00054365 File Offset: 0x00052965
		internal PriorityItem<T> PriorityPrev
		{
			get
			{
				return this._priorityPrev;
			}
			set
			{
				this._priorityPrev = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x0005436E File Offset: 0x0005296E
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00054376 File Offset: 0x00052976
		internal PriorityItem<T> PriorityNext
		{
			get
			{
				return this._priorityNext;
			}
			set
			{
				this._priorityNext = value;
			}
		}

		// Token: 0x0400122D RID: 4653
		private T _data;

		// Token: 0x0400122E RID: 4654
		private PriorityItem<T> _sequentialPrev;

		// Token: 0x0400122F RID: 4655
		private PriorityItem<T> _sequentialNext;

		// Token: 0x04001230 RID: 4656
		private PriorityChain<T> _chain;

		// Token: 0x04001231 RID: 4657
		private PriorityItem<T> _priorityPrev;

		// Token: 0x04001232 RID: 4658
		private PriorityItem<T> _priorityNext;
	}
}
