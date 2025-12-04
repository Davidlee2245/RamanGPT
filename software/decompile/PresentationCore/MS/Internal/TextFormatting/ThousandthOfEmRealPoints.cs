using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000293 RID: 659
	internal sealed class ThousandthOfEmRealPoints : IList<Point>, ICollection<Point>, IEnumerable<Point>, IEnumerable
	{
		// Token: 0x06001CD9 RID: 7385 RVA: 0x000DE2E0 File Offset: 0x000DC8E0
		internal ThousandthOfEmRealPoints(double emSize, int capacity)
		{
			this.InitArrays(emSize, capacity);
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000DE2F0 File Offset: 0x000DC8F0
		internal ThousandthOfEmRealPoints(double emSize, IList<Point> pointValues)
		{
			this.InitArrays(emSize, pointValues.Count);
			for (int i = 0; i < this.Count; i++)
			{
				this._xArray[i] = pointValues[i].X;
				this._yArray[i] = pointValues[i].Y;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x000DE357 File Offset: 0x000DC957
		public int Count
		{
			get
			{
				return this._xArray.Count;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700058F RID: 1423
		public Point this[int index]
		{
			get
			{
				return new Point(this._xArray[index], this._yArray[index]);
			}
			set
			{
				this._xArray[index] = value.X;
				this._yArray[index] = value.Y;
			}
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000DE3AC File Offset: 0x000DC9AC
		public int IndexOf(Point item)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this._xArray[i] == item.X && this._yArray[i] == item.Y)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x000DE3F7 File Offset: 0x000DC9F7
		public void Clear()
		{
			this._xArray.Clear();
			this._yArray.Clear();
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x000DE40F File Offset: 0x000DCA0F
		public bool Contains(Point item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x000DE420 File Offset: 0x000DCA20
		public void CopyTo(Point[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_ArrayCannotBeMultidimensional"), "array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (arrayIndex >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"arrayIndex",
					"array"
				}), "arrayIndex");
			}
			if (array.Length - this.Count - arrayIndex < 0)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					"arrayIndex",
					"array"
				}));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array[arrayIndex + i] = this[i];
			}
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x000DE4EF File Offset: 0x000DCAEF
		public IEnumerator<Point> GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.Count; i = num + 1)
			{
				yield return this[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x000DE4FE File Offset: 0x000DCAFE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Point>)this).GetEnumerator();
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void Add(Point value)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void Insert(int index, Point item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x0009BC64 File Offset: 0x0009A264
		public bool Remove(Point item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void RemoveAt(int index)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x000DE506 File Offset: 0x000DCB06
		private void InitArrays(double emSize, int capacity)
		{
			this._xArray = new ThousandthOfEmRealDoubles(emSize, capacity);
			this._yArray = new ThousandthOfEmRealDoubles(emSize, capacity);
		}

		// Token: 0x04001317 RID: 4887
		private ThousandthOfEmRealDoubles _xArray;

		// Token: 0x04001318 RID: 4888
		private ThousandthOfEmRealDoubles _yArray;
	}
}
