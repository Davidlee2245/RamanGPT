using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003A0 RID: 928
	public sealed class CommandBindingCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06002671 RID: 9841 RVA: 0x00084533 File Offset: 0x00082B33
		public CommandBindingCollection()
		{
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x0010AD82 File Offset: 0x00109382
		public CommandBindingCollection(IList commandBindings)
		{
			if (commandBindings != null && commandBindings.Count > 0)
			{
				this.AddRange(commandBindings);
			}
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x0010AD9D File Offset: 0x0010939D
		void ICollection.CopyTo(Array array, int index)
		{
			if (this._innerCBList != null)
			{
				((ICollection)this._innerCBList).CopyTo(array, index);
			}
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x0010ADB4 File Offset: 0x001093B4
		bool IList.Contains(object key)
		{
			return this.Contains(key as CommandBinding);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x0010ADC4 File Offset: 0x001093C4
		int IList.IndexOf(object value)
		{
			CommandBinding commandBinding = value as CommandBinding;
			if (commandBinding == null)
			{
				return -1;
			}
			return this.IndexOf(commandBinding);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x0010ADE4 File Offset: 0x001093E4
		void IList.Insert(int index, object value)
		{
			this.Insert(index, value as CommandBinding);
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x0010ADF3 File Offset: 0x001093F3
		int IList.Add(object commandBinding)
		{
			return this.Add(commandBinding as CommandBinding);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x0010AE01 File Offset: 0x00109401
		void IList.Remove(object commandBinding)
		{
			this.Remove(commandBinding as CommandBinding);
		}

		// Token: 0x1700076A RID: 1898
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				CommandBinding commandBinding = value as CommandBinding;
				if (commandBinding == null)
				{
					throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsCommandBindings"));
				}
				this[index] = commandBinding;
			}
		}

		// Token: 0x1700076B RID: 1899
		public CommandBinding this[int index]
		{
			get
			{
				if (this._innerCBList == null)
				{
					return null;
				}
				return this._innerCBList[index];
			}
			set
			{
				if (this._innerCBList != null)
				{
					this._innerCBList[index] = value;
				}
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0010AE76 File Offset: 0x00109476
		public int Add(CommandBinding commandBinding)
		{
			if (commandBinding != null)
			{
				if (this._innerCBList == null)
				{
					this._innerCBList = new List<CommandBinding>(1);
				}
				this._innerCBList.Add(commandBinding);
				return 0;
			}
			throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsCommandBindings"));
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x0010AEAC File Offset: 0x001094AC
		public void AddRange(ICollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (collection.Count > 0)
			{
				if (this._innerCBList == null)
				{
					this._innerCBList = new List<CommandBinding>(collection.Count);
				}
				foreach (object obj in collection)
				{
					CommandBinding commandBinding = obj as CommandBinding;
					if (commandBinding == null)
					{
						throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsCommandBindings"));
					}
					this._innerCBList.Add(commandBinding);
				}
			}
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0010AF27 File Offset: 0x00109527
		public void Insert(int index, CommandBinding commandBinding)
		{
			if (commandBinding == null)
			{
				throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsCommandBindings"));
			}
			if (this._innerCBList != null)
			{
				this._innerCBList.Insert(index, commandBinding);
				return;
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x0010AF52 File Offset: 0x00109552
		public void Remove(CommandBinding commandBinding)
		{
			if (this._innerCBList != null && commandBinding != null)
			{
				this._innerCBList.Remove(commandBinding);
			}
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x0010AF6C File Offset: 0x0010956C
		public void RemoveAt(int index)
		{
			if (this._innerCBList != null)
			{
				this._innerCBList.RemoveAt(index);
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x0010AF82 File Offset: 0x00109582
		public bool IsFixedSize
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002683 RID: 9859 RVA: 0x0010AF8A File Offset: 0x0010958A
		public bool IsSynchronized
		{
			get
			{
				return this._innerCBList != null && ((ICollection)this._innerCBList).IsSynchronized;
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002685 RID: 9861 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x0010AFA1 File Offset: 0x001095A1
		public int Count
		{
			get
			{
				if (this._innerCBList == null)
				{
					return 0;
				}
				return this._innerCBList.Count;
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x0010AFB8 File Offset: 0x001095B8
		public void Clear()
		{
			if (this._innerCBList != null)
			{
				this._innerCBList.Clear();
				this._innerCBList = null;
			}
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0010AFD4 File Offset: 0x001095D4
		public int IndexOf(CommandBinding value)
		{
			if (this._innerCBList == null)
			{
				return -1;
			}
			return this._innerCBList.IndexOf(value);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x0010AFEC File Offset: 0x001095EC
		public bool Contains(CommandBinding commandBinding)
		{
			return this._innerCBList != null && commandBinding != null && this._innerCBList.Contains(commandBinding);
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0010B007 File Offset: 0x00109607
		public void CopyTo(CommandBinding[] commandBindings, int index)
		{
			if (this._innerCBList != null)
			{
				this._innerCBList.CopyTo(commandBindings, index);
			}
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x0010B01E File Offset: 0x0010961E
		public IEnumerator GetEnumerator()
		{
			if (this._innerCBList != null)
			{
				return this._innerCBList.GetEnumerator();
			}
			return new List<CommandBinding>(0).GetEnumerator();
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x0010B04C File Offset: 0x0010964C
		internal ICommand FindMatch(object targetElement, InputEventArgs inputEventArgs)
		{
			for (int i = 0; i < this.Count; i++)
			{
				RoutedCommand routedCommand = this[i].Command as RoutedCommand;
				if (routedCommand != null)
				{
					InputGestureCollection inputGesturesInternal = routedCommand.InputGesturesInternal;
					if (inputGesturesInternal != null && inputGesturesInternal.FindMatch(targetElement, inputEventArgs) != null)
					{
						return routedCommand;
					}
				}
			}
			return null;
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x0010B098 File Offset: 0x00109698
		internal CommandBinding FindMatch(ICommand command, ref int index)
		{
			while (index < this.Count)
			{
				int num = index;
				index = num + 1;
				CommandBinding commandBinding = this[num];
				if (commandBinding.Command == command)
				{
					return commandBinding;
				}
			}
			return null;
		}

		// Token: 0x04001C07 RID: 7175
		private List<CommandBinding> _innerCBList;
	}
}
