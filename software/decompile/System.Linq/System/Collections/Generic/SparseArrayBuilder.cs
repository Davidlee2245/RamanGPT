using System;

namespace System.Collections.Generic
{
	// Token: 0x0200000E RID: 14
	internal struct SparseArrayBuilder<T>
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00009CBA File Offset: 0x00008CBA
		public SparseArrayBuilder(bool initialize)
		{
			this = default(SparseArrayBuilder<T>);
			this._builder = new LargeArrayBuilder<T>(true);
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00009CCF File Offset: 0x00008CCF
		public int Count
		{
			get
			{
				return checked(this._builder.Count + this._reservedCount);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00009CE3 File Offset: 0x00008CE3
		public ArrayBuilder<Marker> Markers
		{
			get
			{
				return this._markers;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00009CEB File Offset: 0x00008CEB
		public void AddRange(IEnumerable<T> items)
		{
			this._builder.AddRange(items);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00009CFC File Offset: 0x00008CFC
		public void CopyTo(T[] array, int arrayIndex, int count)
		{
			int num = 0;
			CopyPosition position = CopyPosition.Start;
			for (int i = 0; i < this._markers.Count; i++)
			{
				Marker marker = this._markers[i];
				int num2 = Math.Min(marker.Index - num, count);
				if (num2 > 0)
				{
					position = this._builder.CopyTo(position, array, arrayIndex, num2);
					arrayIndex += num2;
					num += num2;
					count -= num2;
				}
				if (count == 0)
				{
					return;
				}
				int num3 = Math.Min(marker.Count, count);
				arrayIndex += num3;
				num += num3;
				count -= num3;
			}
			if (count > 0)
			{
				this._builder.CopyTo(position, array, arrayIndex, count);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00009DA4 File Offset: 0x00008DA4
		public void Reserve(int count)
		{
			this._markers.Add(new Marker(count, this.Count));
			checked
			{
				this._reservedCount += count;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00009DCC File Offset: 0x00008DCC
		public bool ReserveOrAdd(IEnumerable<T> items)
		{
			int num;
			if (EnumerableHelpers.TryGetCount<T>(items, out num))
			{
				if (num > 0)
				{
					this.Reserve(num);
					return true;
				}
			}
			else
			{
				this.AddRange(items);
			}
			return false;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00009DF8 File Offset: 0x00008DF8
		public T[] ToArray()
		{
			if (this._markers.Count == 0)
			{
				return this._builder.ToArray();
			}
			T[] array = new T[this.Count];
			this.CopyTo(array, 0, array.Length);
			return array;
		}

		// Token: 0x04000015 RID: 21
		private LargeArrayBuilder<T> _builder;

		// Token: 0x04000016 RID: 22
		private ArrayBuilder<Marker> _markers;

		// Token: 0x04000017 RID: 23
		private int _reservedCount;
	}
}
