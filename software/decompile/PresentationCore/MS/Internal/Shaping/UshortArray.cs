using System;

namespace MS.Internal.Shaping
{
	// Token: 0x020001B0 RID: 432
	internal class UshortArray : UshortBuffer
	{
		// Token: 0x06001448 RID: 5192 RVA: 0x000BD204 File Offset: 0x000BB804
		internal UshortArray(ushort[] array)
		{
			this._array = array;
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x000BD213 File Offset: 0x000BB813
		internal UshortArray(int capacity, int leap)
		{
			this._array = new ushort[capacity];
			this._leap = leap;
		}

		// Token: 0x17000336 RID: 822
		public override ushort this[int index]
		{
			get
			{
				return this._array[index];
			}
			set
			{
				this._array[index] = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x000BD243 File Offset: 0x000BB843
		public override int Length
		{
			get
			{
				return this._array.Length;
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x000BD24D File Offset: 0x000BB84D
		public override ushort[] ToArray()
		{
			return this._array;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x000BD258 File Offset: 0x000BB858
		public override ushort[] GetSubsetCopy(int index, int count)
		{
			ushort[] array = new ushort[count];
			Buffer.BlockCopy(this._array, index * 2, array, 0, ((index + count <= this._array.Length) ? count : this._array.Length) * 2);
			return array;
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x000BD298 File Offset: 0x000BB898
		public override void Insert(int index, int count, int length)
		{
			int num = length + count;
			if (num > this._array.Length)
			{
				Invariant.Assert(this._leap > 0, "Growing an ungrowable list!");
				int num2 = num - this._array.Length;
				ushort[] array = new ushort[this._array.Length + ((num2 - 1) / this._leap + 1) * this._leap];
				Buffer.BlockCopy(this._array, 0, array, 0, index * 2);
				if (index < length)
				{
					Buffer.BlockCopy(this._array, index * 2, array, (index + count) * 2, (length - index) * 2);
				}
				this._array = array;
				return;
			}
			if (index < length)
			{
				Buffer.BlockCopy(this._array, index * 2, this._array, (index + count) * 2, (length - index) * 2);
			}
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x000BD34C File Offset: 0x000BB94C
		public override void Remove(int index, int count, int length)
		{
			Buffer.BlockCopy(this._array, (index + count) * 2, this._array, index * 2, (length - index - count) * 2);
		}

		// Token: 0x04000DC0 RID: 3520
		private ushort[] _array;
	}
}
