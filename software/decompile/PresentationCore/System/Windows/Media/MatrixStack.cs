using System;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000650 RID: 1616
	internal class MatrixStack
	{
		// Token: 0x0600402D RID: 16429 RVA: 0x00161752 File Offset: 0x0015FD52
		public MatrixStack()
		{
			this._items = new Matrix[MatrixStack.s_initialSize];
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x0016176C File Offset: 0x0015FD6C
		private void EnsureCapacity()
		{
			if (this._size == this._items.Length)
			{
				Matrix[] array = new Matrix[MatrixStack.s_growFactor * this._size];
				Array.Copy(this._items, array, this._size);
				this._items = array;
			}
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x001617B4 File Offset: 0x0015FDB4
		public void Push(ref Matrix matrix, bool combine)
		{
			this.EnsureCapacity();
			if (combine && this._size > 0)
			{
				this._items[this._size] = matrix;
				MatrixUtil.MultiplyMatrix(ref this._items[this._size], ref this._items[this._size - 1]);
			}
			else
			{
				this._items[this._size] = matrix;
			}
			this._size++;
			this._highWaterMark = Math.Max(this._highWaterMark, this._size);
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x00161854 File Offset: 0x0015FE54
		public void Push(Transform transform, bool combine)
		{
			this.EnsureCapacity();
			if (combine && this._size > 0)
			{
				transform.MultiplyValueByMatrix(ref this._items[this._size], ref this._items[this._size - 1]);
			}
			else
			{
				this._items[this._size] = transform.Value;
			}
			this._size++;
			this._highWaterMark = Math.Max(this._highWaterMark, this._size);
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x001618DC File Offset: 0x0015FEDC
		public void Push(Vector offset, bool combine)
		{
			this.EnsureCapacity();
			if (combine && this._size > 0)
			{
				this._items[this._size] = this._items[this._size - 1];
			}
			else
			{
				this._items[this._size] = Matrix.Identity;
			}
			MatrixUtil.PrependOffset(ref this._items[this._size], offset.X, offset.Y);
			this._size++;
			this._highWaterMark = Math.Max(this._highWaterMark, this._size);
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x00161980 File Offset: 0x0015FF80
		public void Pop()
		{
			this._size--;
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x00161990 File Offset: 0x0015FF90
		public Matrix Peek()
		{
			return this._items[this._size - 1];
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06004034 RID: 16436 RVA: 0x001619A5 File Offset: 0x0015FFA5
		public bool IsEmpty
		{
			get
			{
				return this._size == 0;
			}
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x001619B0 File Offset: 0x0015FFB0
		public void Optimize()
		{
			if (this._observeCount == MatrixStack.s_trimCount)
			{
				int num = Math.Max(this._highWaterMark, MatrixStack.s_initialSize);
				if (num * MatrixStack.s_shrinkFactor <= this._items.Length)
				{
					this._items = new Matrix[num];
				}
				this._highWaterMark = 0;
				this._observeCount = 0;
				return;
			}
			this._observeCount++;
		}

		// Token: 0x040028E9 RID: 10473
		private Matrix[] _items;

		// Token: 0x040028EA RID: 10474
		private int _size;

		// Token: 0x040028EB RID: 10475
		private static readonly int s_initialSize = 40;

		// Token: 0x040028EC RID: 10476
		private static readonly int s_growFactor = 2;

		// Token: 0x040028ED RID: 10477
		private static readonly int s_shrinkFactor = MatrixStack.s_growFactor + 1;

		// Token: 0x040028EE RID: 10478
		private int _highWaterMark;

		// Token: 0x040028EF RID: 10479
		private int _observeCount;

		// Token: 0x040028F0 RID: 10480
		private static readonly int s_trimCount = 10;
	}
}
