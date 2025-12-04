using System;
using System.Collections;
using System.Collections.Generic;
using MS.Utility;

namespace MS.Internal.Generic
{
	// Token: 0x020001A8 RID: 424
	internal struct SpanVector<T> : IEnumerable<Span<T>>, IEnumerable
	{
		// Token: 0x060013F1 RID: 5105 RVA: 0x000BBF08 File Offset: 0x000BA508
		internal SpanVector(T defaultValue)
		{
			this = new SpanVector<T>(defaultValue, default(FrugalStructList<Span<T>>));
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x000BBF25 File Offset: 0x000BA525
		private SpanVector(T defaultValue, FrugalStructList<Span<T>> spanList)
		{
			this._defaultValue = defaultValue;
			this._spanList = spanList;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x000BBF35 File Offset: 0x000BA535
		public IEnumerator<Span<T>> GetEnumerator()
		{
			return new SpanVector<T>.SpanEnumerator<T>(this);
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x000BBF47 File Offset: 0x000BA547
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x000BBF4F File Offset: 0x000BA54F
		private void Add(Span<T> span)
		{
			this._spanList.Add(span);
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x000BBF60 File Offset: 0x000BA560
		internal void Delete(int index, int count)
		{
			for (int i = index + count - 1; i >= index; i--)
			{
				this._spanList.RemoveAt(i);
			}
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x000BBF8C File Offset: 0x000BA58C
		private void Insert(int index, int count)
		{
			for (int i = 0; i < count; i++)
			{
				this._spanList.Insert(index, default(Span<T>));
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x000BBFBC File Offset: 0x000BA5BC
		internal void Set(int first, int length, T value)
		{
			int num = 0;
			int num2 = 0;
			while (num < this.Count && num2 + this._spanList[num].Length <= first)
			{
				num2 += this._spanList[num].Length;
				num++;
			}
			if (num >= this.Count)
			{
				if (num2 < first)
				{
					this.Add(new Span<T>(this._defaultValue, first - num2));
				}
				if (this.Count > 0)
				{
					Span<T> span = this._spanList[this.Count - 1];
					if (span.Value.Equals(value))
					{
						Span<T> span2 = this._spanList[this.Count - 1];
						this._spanList[this.Count - 1] = new Span<T>(span2.Value, span2.Length + length);
						return;
					}
				}
				this.Add(new Span<T>(value, length));
				return;
			}
			int num3 = num;
			int num4 = num2;
			while (num3 < this.Count && num4 + this._spanList[num3].Length <= first + length)
			{
				num4 += this._spanList[num3].Length;
				num3++;
			}
			if (first == num2)
			{
				if (num > 0)
				{
					Span<T> span = this._spanList[num - 1];
					if (span.Value.Equals(value))
					{
						num--;
						num2 -= this._spanList[num].Length;
						first = num2;
						length += this._spanList[num].Length;
					}
				}
			}
			else
			{
				Span<T> span = this._spanList[num];
				if (span.Value.Equals(value))
				{
					length = first + length - num2;
					first = num2;
				}
			}
			if (num3 < this.Count)
			{
				Span<T> span = this._spanList[num3];
				if (span.Value.Equals(value))
				{
					length = num4 + this._spanList[num3].Length - first;
					num4 += this._spanList[num3].Length;
					num3++;
				}
			}
			if (num3 < this.Count)
			{
				Span<T> span = default(Span<T>);
				T value2 = span.Value;
				int length2 = 0;
				if (first + length > num4)
				{
					value2 = this._spanList[num3].Value;
					length2 = num4 + this._spanList[num3].Length - (first + length);
				}
				int num5 = 1 + ((first > num2) ? 1 : 0) - (num3 - num);
				if (num5 < 0)
				{
					this.Delete(num + 1, -num5);
				}
				else if (num5 > 0)
				{
					this.Insert(num + 1, num5);
					for (int i = 0; i < num5; i++)
					{
						int index = num + 1 + i;
						span = default(Span<T>);
						this._spanList[index] = span;
					}
				}
				if (num2 < first)
				{
					Span<T> span3 = this._spanList[num];
					this._spanList[num] = new Span<T>(span3.Value, first - num2);
					num++;
				}
				this._spanList[num] = new Span<T>(value, length);
				num++;
				if (num4 < first + length)
				{
					this._spanList[num] = new Span<T>(value2, length2);
				}
				return;
			}
			if (num2 < first)
			{
				if (this.Count != num + 2 && !this.Resize(num + 2))
				{
					throw new OutOfMemoryException();
				}
				Span<T> span4 = this._spanList[num];
				this._spanList[num] = new Span<T>(span4.Value, first - num2);
				this._spanList[num + 1] = new Span<T>(value, length);
				return;
			}
			else
			{
				if (this.Count != num + 1 && !this.Resize(num + 1))
				{
					throw new OutOfMemoryException();
				}
				this._spanList[num] = new Span<T>(value, length);
				return;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x000BC389 File Offset: 0x000BA989
		internal int Count
		{
			get
			{
				return this._spanList.Count;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x000BC396 File Offset: 0x000BA996
		internal T DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
		}

		// Token: 0x17000327 RID: 807
		internal Span<T> this[int index]
		{
			get
			{
				return this._spanList[index];
			}
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x000BC3AC File Offset: 0x000BA9AC
		private bool Resize(int targetCount)
		{
			if (targetCount > this.Count)
			{
				for (int i = 0; i < targetCount - this.Count; i++)
				{
					this._spanList.Add(default(Span<T>));
				}
			}
			else if (targetCount < this.Count)
			{
				this.Delete(targetCount, this.Count - targetCount);
			}
			return true;
		}

		// Token: 0x04000DA6 RID: 3494
		private FrugalStructList<Span<T>> _spanList;

		// Token: 0x04000DA7 RID: 3495
		private T _defaultValue;

		// Token: 0x020001EF RID: 495
		private struct SpanEnumerator<U> : IEnumerator<Span<U>>, IEnumerator, IDisposable
		{
			// Token: 0x0600182B RID: 6187 RVA: 0x000CB5E4 File Offset: 0x000C9BE4
			internal SpanEnumerator(SpanVector<U> vector)
			{
				this._vector = vector;
				this._current = -1;
			}

			// Token: 0x0600182C RID: 6188 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x0600182D RID: 6189 RVA: 0x000CB5F4 File Offset: 0x000C9BF4
			public Span<U> Current
			{
				get
				{
					return this._vector[this._current];
				}
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x0600182E RID: 6190 RVA: 0x000CB607 File Offset: 0x000C9C07
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600182F RID: 6191 RVA: 0x000CB614 File Offset: 0x000C9C14
			public bool MoveNext()
			{
				this._current++;
				return this._current < this._vector.Count;
			}

			// Token: 0x06001830 RID: 6192 RVA: 0x000CB637 File Offset: 0x000C9C37
			public void Reset()
			{
				this._current = -1;
			}

			// Token: 0x04000EF9 RID: 3833
			private SpanVector<U> _vector;

			// Token: 0x04000EFA RID: 3834
			private int _current;
		}
	}
}
