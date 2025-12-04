using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000292 RID: 658
	internal sealed class ThousandthOfEmRealDoubles : IList<double>, ICollection<double>, IEnumerable<double>, IEnumerable
	{
		// Token: 0x06001CC6 RID: 7366 RVA: 0x000DDFC5 File Offset: 0x000DC5C5
		internal ThousandthOfEmRealDoubles(double emSize, int capacity)
		{
			this._emSize = emSize;
			this.InitArrays(capacity);
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000DDFDC File Offset: 0x000DC5DC
		internal ThousandthOfEmRealDoubles(double emSize, IList<double> realValues)
		{
			this._emSize = emSize;
			this.InitArrays(realValues.Count);
			for (int i = 0; i < this.Count; i++)
			{
				this[i] = realValues[i];
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x000DE021 File Offset: 0x000DC621
		public int Count
		{
			get
			{
				if (this._shortList != null)
				{
					return this._shortList.Length;
				}
				return this._doubleList.Length;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700058C RID: 1420
		public double this[int index]
		{
			get
			{
				if (this._shortList != null)
				{
					return this.ThousandthOfEmToReal(this._shortList[index]);
				}
				return this._doubleList[index];
			}
			set
			{
				if (this._shortList == null)
				{
					this._doubleList[index] = value;
					return;
				}
				short num;
				if (this.RealToThousandthOfEm(value, out num))
				{
					this._shortList[index] = num;
					return;
				}
				this._doubleList = new double[this._shortList.Length];
				for (int i = 0; i < this._shortList.Length; i++)
				{
					this._doubleList[i] = this.ThousandthOfEmToReal(this._shortList[i]);
				}
				this._doubleList[index] = value;
				this._shortList = null;
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000DE0E0 File Offset: 0x000DC6E0
		public int IndexOf(double item)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i] == item)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000DE10C File Offset: 0x000DC70C
		public void Clear()
		{
			if (this._shortList != null)
			{
				for (int i = 0; i < this._shortList.Length; i++)
				{
					this._shortList[i] = 0;
				}
				return;
			}
			for (int j = 0; j < this._doubleList.Length; j++)
			{
				this._doubleList[j] = 0.0;
			}
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000DE162 File Offset: 0x000DC762
		public bool Contains(double item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x000DE174 File Offset: 0x000DC774
		public void CopyTo(double[] array, int arrayIndex)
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

		// Token: 0x06001CD0 RID: 7376 RVA: 0x000DE23F File Offset: 0x000DC83F
		public IEnumerator<double> GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.Count; i = num + 1)
			{
				yield return this[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x000DE24E File Offset: 0x000DC84E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<double>)this).GetEnumerator();
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void Add(double value)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void Insert(int index, double item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x0009BC64 File Offset: 0x0009A264
		public bool Remove(double item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void RemoveAt(int index)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000DE256 File Offset: 0x000DC856
		private void InitArrays(int capacity)
		{
			if (this._emSize > 48.0)
			{
				this._doubleList = new double[capacity];
				return;
			}
			this._shortList = new short[capacity];
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000DE284 File Offset: 0x000DC884
		private bool RealToThousandthOfEm(double value, out short thousandthOfEm)
		{
			double num = value / this._emSize * 1000.0;
			if (num > 32767.0 || num < -32768.0)
			{
				thousandthOfEm = 0;
				return false;
			}
			thousandthOfEm = (short)Math.Round(num);
			return true;
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x000DE2CB File Offset: 0x000DC8CB
		private double ThousandthOfEmToReal(short thousandthOfEm)
		{
			return (double)thousandthOfEm * 0.001 * this._emSize;
		}

		// Token: 0x04001311 RID: 4881
		private short[] _shortList;

		// Token: 0x04001312 RID: 4882
		private double[] _doubleList;

		// Token: 0x04001313 RID: 4883
		private double _emSize;

		// Token: 0x04001314 RID: 4884
		private const double ToThousandthOfEm = 1000.0;

		// Token: 0x04001315 RID: 4885
		private const double ToReal = 0.001;

		// Token: 0x04001316 RID: 4886
		private const double CutOffEmSize = 48.0;
	}
}
