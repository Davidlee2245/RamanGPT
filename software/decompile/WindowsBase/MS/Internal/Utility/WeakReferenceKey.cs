using System;

namespace MS.Internal.Utility
{
	// Token: 0x02000061 RID: 97
	internal class WeakReferenceKey<T>
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00032691 File Offset: 0x00030C91
		public WeakReferenceKey(T item)
		{
			Invariant.Assert(item != null);
			this._item = new WeakReference(item);
			this._hashCode = item.GetHashCode();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x000326CB File Offset: 0x00030CCB
		public T Item
		{
			get
			{
				return (T)((object)this._item.Target);
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000326E0 File Offset: 0x00030CE0
		public override bool Equals(object o)
		{
			if (o == this)
			{
				return true;
			}
			WeakReferenceKey<T> weakReferenceKey = o as WeakReferenceKey<T>;
			if (weakReferenceKey != null)
			{
				T item = this.Item;
				return item != null && this._hashCode == weakReferenceKey._hashCode && object.Equals(item, weakReferenceKey.Item);
			}
			return false;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00032736 File Offset: 0x00030D36
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x040008BD RID: 2237
		private WeakReference _item;

		// Token: 0x040008BE RID: 2238
		private int _hashCode;
	}
}
