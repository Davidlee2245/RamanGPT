using System;
using System.Collections;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200005C RID: 92
	[FriendAccessAllowed]
	internal class WeakReferenceList : CopyOnWriteList, IEnumerable
	{
		// Token: 0x06000433 RID: 1075 RVA: 0x00031E88 File Offset: 0x00030488
		public WeakReferenceList() : base(null)
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0003207D File Offset: 0x0003067D
		public WeakReferenceList(object syncRoot) : base(syncRoot)
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00032086 File Offset: 0x00030686
		public WeakReferenceListEnumerator GetEnumerator()
		{
			return new WeakReferenceListEnumerator(base.List);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00032093 File Offset: 0x00030693
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x000320A0 File Offset: 0x000306A0
		public bool Contains(object item)
		{
			object syncRoot = base.SyncRoot;
			bool result;
			lock (syncRoot)
			{
				if (this.FindWeakReference(item) >= 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x000320EC File Offset: 0x000306EC
		public int Count
		{
			get
			{
				int result = 0;
				object syncRoot = base.SyncRoot;
				lock (syncRoot)
				{
					result = base.LiveList.Count;
				}
				return result;
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00032138 File Offset: 0x00030738
		public override bool Add(object obj)
		{
			return this.Add(obj, false);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00032144 File Offset: 0x00030744
		public bool Add(object obj, bool skipFind)
		{
			object syncRoot = base.SyncRoot;
			bool result;
			lock (syncRoot)
			{
				if (skipFind)
				{
					if (base.LiveList.Count == base.LiveList.Capacity)
					{
						this.Purge();
					}
				}
				else if (this.FindWeakReference(obj) >= 0)
				{
					return false;
				}
				result = base.Internal_Add(new WeakReference(obj));
			}
			return result;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000321C0 File Offset: 0x000307C0
		public override bool Remove(object obj)
		{
			object syncRoot = base.SyncRoot;
			bool result;
			lock (syncRoot)
			{
				int num = this.FindWeakReference(obj);
				if (num < 0)
				{
					result = false;
				}
				else
				{
					result = base.RemoveAt(num);
				}
			}
			return result;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00032214 File Offset: 0x00030814
		public bool Insert(int index, object obj)
		{
			object syncRoot = base.SyncRoot;
			bool result;
			lock (syncRoot)
			{
				if (this.FindWeakReference(obj) >= 0)
				{
					result = false;
				}
				else
				{
					result = base.Internal_Insert(index, new WeakReference(obj));
				}
			}
			return result;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0003226C File Offset: 0x0003086C
		private int FindWeakReference(object obj)
		{
			bool flag = true;
			int result = -1;
			while (flag)
			{
				flag = false;
				ArrayList liveList = base.LiveList;
				for (int i = 0; i < liveList.Count; i++)
				{
					WeakReference weakReference = (WeakReference)liveList[i];
					if (weakReference.IsAlive)
					{
						if (obj == weakReference.Target)
						{
							result = i;
							break;
						}
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					this.Purge();
				}
			}
			return result;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000322D0 File Offset: 0x000308D0
		private void Purge()
		{
			ArrayList liveList = base.LiveList;
			int count = liveList.Count;
			int num = 0;
			while (num < count && ((WeakReference)liveList[num]).IsAlive)
			{
				num++;
			}
			if (num >= count)
			{
				return;
			}
			base.DoCopyOnWriteCheck();
			liveList = base.LiveList;
			for (int i = num + 1; i < count; i++)
			{
				if (((WeakReference)liveList[i]).IsAlive)
				{
					liveList[num++] = liveList[i];
				}
			}
			if (num < count)
			{
				liveList.RemoveRange(num, count - num);
				int num2 = num << 1;
				if (num2 < liveList.Capacity)
				{
					liveList.Capacity = num2;
				}
			}
		}
	}
}
