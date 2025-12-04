using System;
using System.Collections;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200005B RID: 91
	[FriendAccessAllowed]
	internal class CopyOnWriteList
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x00031E88 File Offset: 0x00030488
		public CopyOnWriteList() : this(null)
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00031E91 File Offset: 0x00030491
		public CopyOnWriteList(object syncRoot)
		{
			if (syncRoot == null)
			{
				syncRoot = new object();
			}
			this._syncRoot = syncRoot;
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00031EB8 File Offset: 0x000304B8
		public ArrayList List
		{
			get
			{
				object syncRoot = this._syncRoot;
				ArrayList readonlyWrapper;
				lock (syncRoot)
				{
					if (this._readonlyWrapper == null)
					{
						this._readonlyWrapper = ArrayList.ReadOnly(this._LiveList);
					}
					readonlyWrapper = this._readonlyWrapper;
				}
				return readonlyWrapper;
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00031F14 File Offset: 0x00030514
		public virtual bool Add(object obj)
		{
			object syncRoot = this._syncRoot;
			bool result;
			lock (syncRoot)
			{
				if (this.Find(obj) >= 0)
				{
					result = false;
				}
				else
				{
					result = this.Internal_Add(obj);
				}
			}
			return result;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00031F68 File Offset: 0x00030568
		public virtual bool Remove(object obj)
		{
			object syncRoot = this._syncRoot;
			bool result;
			lock (syncRoot)
			{
				int num = this.Find(obj);
				if (num < 0)
				{
					result = false;
				}
				else
				{
					result = this.RemoveAt(num);
				}
			}
			return result;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00031FBC File Offset: 0x000305BC
		protected object SyncRoot
		{
			get
			{
				return this._syncRoot;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00031FC4 File Offset: 0x000305C4
		protected ArrayList LiveList
		{
			get
			{
				return this._LiveList;
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00031FCC File Offset: 0x000305CC
		protected bool Internal_Add(object obj)
		{
			this.DoCopyOnWriteCheck();
			this._LiveList.Add(obj);
			return true;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00031FE2 File Offset: 0x000305E2
		protected bool Internal_Insert(int index, object obj)
		{
			this.DoCopyOnWriteCheck();
			this._LiveList.Insert(index, obj);
			return true;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00031FF8 File Offset: 0x000305F8
		private int Find(object obj)
		{
			for (int i = 0; i < this._LiveList.Count; i++)
			{
				if (obj == this._LiveList[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0003202D File Offset: 0x0003062D
		protected bool RemoveAt(int index)
		{
			if (index < 0 || index >= this._LiveList.Count)
			{
				return false;
			}
			this.DoCopyOnWriteCheck();
			this._LiveList.RemoveAt(index);
			return true;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00032056 File Offset: 0x00030656
		protected void DoCopyOnWriteCheck()
		{
			if (this._readonlyWrapper != null)
			{
				this._LiveList = (ArrayList)this._LiveList.Clone();
				this._readonlyWrapper = null;
			}
		}

		// Token: 0x040008B1 RID: 2225
		private object _syncRoot;

		// Token: 0x040008B2 RID: 2226
		private ArrayList _LiveList = new ArrayList();

		// Token: 0x040008B3 RID: 2227
		private ArrayList _readonlyWrapper;
	}
}
