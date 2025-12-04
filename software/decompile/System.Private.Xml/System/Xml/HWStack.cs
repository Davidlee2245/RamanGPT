using System;

namespace System.Xml
{
	// Token: 0x020000DF RID: 223
	internal class HWStack : ICloneable
	{
		// Token: 0x06000B19 RID: 2841 RVA: 0x0009A8EE File Offset: 0x000994EE
		internal HWStack(int GrowthRate) : this(GrowthRate, int.MaxValue)
		{
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0009A8FC File Offset: 0x000994FC
		internal HWStack(int GrowthRate, int limit)
		{
			this._growthRate = GrowthRate;
			this._used = 0;
			this._stack = new object[GrowthRate];
			this._size = GrowthRate;
			this._limit = limit;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0009A92C File Offset: 0x0009952C
		internal object Push()
		{
			if (this._used == this._size)
			{
				if (this._limit <= this._used)
				{
					throw new XmlException(SR.Xml_StackOverflow, string.Empty);
				}
				object[] array = new object[this._size + this._growthRate];
				if (this._used > 0)
				{
					Array.Copy(this._stack, array, this._used);
				}
				this._stack = array;
				this._size += this._growthRate;
			}
			object[] stack = this._stack;
			int used = this._used;
			this._used = used + 1;
			return stack[used];
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0009A9C8 File Offset: 0x000995C8
		internal object Pop()
		{
			if (0 < this._used)
			{
				this._used--;
				return this._stack[this._used];
			}
			return null;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0009A9FD File Offset: 0x000995FD
		internal object Peek()
		{
			if (this._used <= 0)
			{
				return null;
			}
			return this._stack[this._used - 1];
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0009AA19 File Offset: 0x00099619
		internal void AddToTop(object o)
		{
			if (this._used > 0)
			{
				this._stack[this._used - 1] = o;
			}
		}

		// Token: 0x17000532 RID: 1330
		internal object this[int index]
		{
			get
			{
				if (index >= 0 && index < this._used)
				{
					return this._stack[index];
				}
				throw new IndexOutOfRangeException();
			}
			set
			{
				if (index >= 0 && index < this._used)
				{
					this._stack[index] = value;
					return;
				}
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0009AA7C File Offset: 0x0009967C
		internal int Length
		{
			get
			{
				return this._used;
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0009AA84 File Offset: 0x00099684
		private HWStack(object[] stack, int growthRate, int used, int size)
		{
			this._stack = stack;
			this._growthRate = growthRate;
			this._used = used;
			this._size = size;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0009AAA9 File Offset: 0x000996A9
		public object Clone()
		{
			return new HWStack((object[])this._stack.Clone(), this._growthRate, this._used, this._size);
		}

		// Token: 0x040004A8 RID: 1192
		private object[] _stack;

		// Token: 0x040004A9 RID: 1193
		private readonly int _growthRate;

		// Token: 0x040004AA RID: 1194
		private int _used;

		// Token: 0x040004AB RID: 1195
		private int _size;

		// Token: 0x040004AC RID: 1196
		private readonly int _limit;
	}
}
