using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000C4 RID: 196
	[FriendAccessAllowed]
	internal class SizeLimitedCache<K, V>
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x0008F4F8 File Offset: 0x0008DAF8
		public SizeLimitedCache(int maximumItems)
		{
			if (maximumItems <= 0)
			{
				throw new ArgumentOutOfRangeException("maximumItems");
			}
			this._maximumItems = maximumItems;
			this._permanentCount = 0;
			this._begin = new SizeLimitedCache<K, V>.Node(default(K), default(V), false);
			this._end = new SizeLimitedCache<K, V>.Node(default(K), default(V), false);
			this._begin.Next = this._end;
			this._end.Previous = this._begin;
			this._nodeLookup = new Dictionary<K, SizeLimitedCache<K, V>.Node>();
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0008F591 File Offset: 0x0008DB91
		public int MaximumItems
		{
			get
			{
				return this._maximumItems;
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0008F59C File Offset: 0x0008DB9C
		public void Add(K key, V resource, bool isPermanent)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			if (!this._nodeLookup.ContainsKey(key))
			{
				SizeLimitedCache<K, V>.Node node = new SizeLimitedCache<K, V>.Node(key, resource, isPermanent);
				if (!isPermanent)
				{
					if (this.IsFull())
					{
						this.RemoveOldest();
					}
					this.InsertAtEnd(node);
				}
				else
				{
					this._permanentCount++;
				}
				this._nodeLookup[key] = node;
				return;
			}
			SizeLimitedCache<K, V>.Node node2 = this._nodeLookup[key];
			if (!node2.IsPermanent)
			{
				this.RemoveFromList(node2);
			}
			if (!node2.IsPermanent && isPermanent)
			{
				this._permanentCount++;
			}
			else if (node2.IsPermanent && !isPermanent)
			{
				this._permanentCount--;
				if (this.IsFull())
				{
					this.RemoveOldest();
				}
			}
			node2.IsPermanent = isPermanent;
			node2.Resource = resource;
			if (!isPermanent)
			{
				this.InsertAtEnd(node2);
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0008F694 File Offset: 0x0008DC94
		public void Remove(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!this._nodeLookup.ContainsKey(key))
			{
				return;
			}
			SizeLimitedCache<K, V>.Node node = this._nodeLookup[key];
			this._nodeLookup.Remove(key);
			if (!node.IsPermanent)
			{
				this.RemoveFromList(node);
				return;
			}
			this._permanentCount--;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0008F6FC File Offset: 0x0008DCFC
		public V Get(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!this._nodeLookup.ContainsKey(key))
			{
				return default(V);
			}
			SizeLimitedCache<K, V>.Node node = this._nodeLookup[key];
			if (!node.IsPermanent)
			{
				this.RemoveFromList(node);
				this.InsertAtEnd(node);
			}
			return node.Resource;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0008F760 File Offset: 0x0008DD60
		private void RemoveOldest()
		{
			SizeLimitedCache<K, V>.Node next = this._begin.Next;
			this._nodeLookup.Remove(next.Key);
			this.RemoveFromList(next);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0008F792 File Offset: 0x0008DD92
		private void InsertAtEnd(SizeLimitedCache<K, V>.Node node)
		{
			node.Next = this._end;
			node.Previous = this._end.Previous;
			node.Previous.Next = node;
			this._end.Previous = node;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0008F7C9 File Offset: 0x0008DDC9
		private void RemoveFromList(SizeLimitedCache<K, V>.Node node)
		{
			node.Previous.Next = node.Next;
			node.Next.Previous = node.Previous;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0008F7ED File Offset: 0x0008DDED
		private bool IsFull()
		{
			return this._nodeLookup.Count - this._permanentCount >= this._maximumItems;
		}

		// Token: 0x040004B9 RID: 1209
		private int _maximumItems;

		// Token: 0x040004BA RID: 1210
		private int _permanentCount;

		// Token: 0x040004BB RID: 1211
		private SizeLimitedCache<K, V>.Node _begin;

		// Token: 0x040004BC RID: 1212
		private SizeLimitedCache<K, V>.Node _end;

		// Token: 0x040004BD RID: 1213
		private Dictionary<K, SizeLimitedCache<K, V>.Node> _nodeLookup;

		// Token: 0x020000C5 RID: 197
		private class Node
		{
			// Token: 0x06000419 RID: 1049 RVA: 0x0008F80C File Offset: 0x0008DE0C
			public Node(K key, V resource, bool isPermanent)
			{
				this.Key = key;
				this.Resource = resource;
				this.IsPermanent = isPermanent;
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x0600041A RID: 1050 RVA: 0x0008F829 File Offset: 0x0008DE29
			// (set) Token: 0x0600041B RID: 1051 RVA: 0x0008F831 File Offset: 0x0008DE31
			public K Key
			{
				get
				{
					return this._key;
				}
				set
				{
					this._key = value;
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x0600041C RID: 1052 RVA: 0x0008F83A File Offset: 0x0008DE3A
			// (set) Token: 0x0600041D RID: 1053 RVA: 0x0008F842 File Offset: 0x0008DE42
			public V Resource
			{
				get
				{
					return this._resource;
				}
				set
				{
					this._resource = value;
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x0600041E RID: 1054 RVA: 0x0008F84B File Offset: 0x0008DE4B
			// (set) Token: 0x0600041F RID: 1055 RVA: 0x0008F853 File Offset: 0x0008DE53
			public bool IsPermanent
			{
				get
				{
					return this._isPermanent;
				}
				set
				{
					this._isPermanent = value;
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000420 RID: 1056 RVA: 0x0008F85C File Offset: 0x0008DE5C
			// (set) Token: 0x06000421 RID: 1057 RVA: 0x0008F864 File Offset: 0x0008DE64
			public SizeLimitedCache<K, V>.Node Next
			{
				get
				{
					return this._next;
				}
				set
				{
					this._next = value;
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000422 RID: 1058 RVA: 0x0008F86D File Offset: 0x0008DE6D
			// (set) Token: 0x06000423 RID: 1059 RVA: 0x0008F875 File Offset: 0x0008DE75
			public SizeLimitedCache<K, V>.Node Previous
			{
				get
				{
					return this._previous;
				}
				set
				{
					this._previous = value;
				}
			}

			// Token: 0x040004BE RID: 1214
			private V _resource;

			// Token: 0x040004BF RID: 1215
			private K _key;

			// Token: 0x040004C0 RID: 1216
			private bool _isPermanent;

			// Token: 0x040004C1 RID: 1217
			private SizeLimitedCache<K, V>.Node _next;

			// Token: 0x040004C2 RID: 1218
			private SizeLimitedCache<K, V>.Node _previous;
		}
	}
}
