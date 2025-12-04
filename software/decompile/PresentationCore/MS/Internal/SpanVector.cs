using System;
using System.Collections;
using MS.Utility;

namespace MS.Internal
{
	// Token: 0x020000ED RID: 237
	internal class SpanVector : IEnumerable
	{
		// Token: 0x0600099C RID: 2460 RVA: 0x0009BE70 File Offset: 0x0009A470
		public SpanVector(object defaultObject) : this(defaultObject, default(FrugalStructList<Span>))
		{
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0009BE8D File Offset: 0x0009A48D
		internal SpanVector(object defaultObject, FrugalStructList<Span> spans)
		{
			this._defaultObject = defaultObject;
			this._spans = spans;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0009BEA3 File Offset: 0x0009A4A3
		public IEnumerator GetEnumerator()
		{
			return new SpanEnumerator(this);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0009BEAB File Offset: 0x0009A4AB
		private void Add(Span span)
		{
			this._spans.Add(span);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0009BEBA File Offset: 0x0009A4BA
		internal virtual void Delete(int index, int count, ref SpanPosition latestPosition)
		{
			this.DeleteInternal(index, count);
			if (index <= latestPosition.Index)
			{
				latestPosition = default(SpanPosition);
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0009BED4 File Offset: 0x0009A4D4
		private void DeleteInternal(int index, int count)
		{
			for (int i = index + count - 1; i >= index; i--)
			{
				this._spans.RemoveAt(i);
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0009BF00 File Offset: 0x0009A500
		private void Insert(int index, int count)
		{
			for (int i = 0; i < count; i++)
			{
				this._spans.Insert(index, new Span(null, 0));
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0009BF2C File Offset: 0x0009A52C
		internal bool FindSpan(int cp, SpanPosition latestPosition, out SpanPosition spanPosition)
		{
			int count = this._spans.Count;
			int i;
			int j;
			if (cp == 0)
			{
				i = 0;
				j = 0;
			}
			else if (cp >= latestPosition.CP || cp * 2 < latestPosition.CP)
			{
				if (cp >= latestPosition.CP)
				{
					i = latestPosition.Index;
					j = latestPosition.CP;
				}
				else
				{
					i = 0;
					j = 0;
				}
				while (i < count)
				{
					int length = this._spans[i].length;
					if (cp < j + length)
					{
						break;
					}
					j += length;
					i++;
				}
			}
			else
			{
				i = latestPosition.Index;
				for (j = latestPosition.CP; j > cp; j -= this._spans[--i].length)
				{
				}
			}
			spanPosition = new SpanPosition(i, j);
			return i != count;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0009BFF4 File Offset: 0x0009A5F4
		public void SetValue(int first, int length, object element)
		{
			this.Set(first, length, element, SpanVector._equals, default(SpanPosition));
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0009C019 File Offset: 0x0009A619
		public SpanPosition SetValue(int first, int length, object element, SpanPosition spanPosition)
		{
			return this.Set(first, length, element, SpanVector._equals, spanPosition);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0009C02C File Offset: 0x0009A62C
		public void SetReference(int first, int length, object element)
		{
			this.Set(first, length, element, SpanVector._referenceEquals, default(SpanPosition));
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0009C051 File Offset: 0x0009A651
		public SpanPosition SetReference(int first, int length, object element, SpanPosition spanPosition)
		{
			return this.Set(first, length, element, SpanVector._referenceEquals, spanPosition);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0009C064 File Offset: 0x0009A664
		private SpanPosition Set(int first, int length, object element, Equals equals, SpanPosition spanPosition)
		{
			bool flag = this.FindSpan(first, spanPosition, out spanPosition);
			int num = spanPosition.Index;
			int num2 = spanPosition.CP;
			if (!flag)
			{
				if (num2 < first)
				{
					this.Add(new Span(this._defaultObject, first - num2));
				}
				if (this.Count > 0 && equals(this._spans[this.Count - 1].element, element))
				{
					this._spans[this.Count - 1].length += length;
					if (num == this.Count)
					{
						num2 += length;
					}
				}
				else
				{
					this.Add(new Span(element, length));
				}
			}
			else
			{
				int num3 = num;
				int num4 = num2;
				while (num3 < this.Count && num4 + this._spans[num3].length <= first + length)
				{
					num4 += this._spans[num3].length;
					num3++;
				}
				if (first == num2)
				{
					if (num > 0 && equals(this._spans[num - 1].element, element))
					{
						num--;
						num2 -= this._spans[num].length;
						first = num2;
						length += this._spans[num].length;
					}
				}
				else if (equals(this._spans[num].element, element))
				{
					length = first + length - num2;
					first = num2;
				}
				if (num3 < this.Count && equals(this._spans[num3].element, element))
				{
					length = num4 + this._spans[num3].length - first;
					num4 += this._spans[num3].length;
					num3++;
				}
				if (num3 >= this.Count)
				{
					if (num2 < first)
					{
						if (this.Count != num + 2 && !this.Resize(num + 2))
						{
							throw new OutOfMemoryException();
						}
						this._spans[num].length = first - num2;
						this._spans[num + 1] = new Span(element, length);
					}
					else
					{
						if (this.Count != num + 1 && !this.Resize(num + 1))
						{
							throw new OutOfMemoryException();
						}
						this._spans[num] = new Span(element, length);
					}
				}
				else
				{
					object element2 = null;
					int length2 = 0;
					if (first + length > num4)
					{
						element2 = this._spans[num3].element;
						length2 = num4 + this._spans[num3].length - (first + length);
					}
					int num5 = 1 + ((first > num2) ? 1 : 0) - (num3 - num);
					if (num5 < 0)
					{
						this.DeleteInternal(num + 1, -num5);
					}
					else if (num5 > 0)
					{
						this.Insert(num + 1, num5);
						for (int i = 0; i < num5; i++)
						{
							this._spans[num + 1 + i] = new Span(null, 0);
						}
					}
					if (num2 < first)
					{
						this._spans[num].length = first - num2;
						num++;
						num2 = first;
					}
					this._spans[num] = new Span(element, length);
					num++;
					num2 += length;
					if (num4 < first + length)
					{
						this._spans[num] = new Span(element2, length2);
					}
				}
			}
			return new SpanPosition(num, num2);
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0009C3A6 File Offset: 0x0009A9A6
		public int Count
		{
			get
			{
				return this._spans.Count;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0009C3B3 File Offset: 0x0009A9B3
		public object Default
		{
			get
			{
				return this._defaultObject;
			}
		}

		// Token: 0x17000151 RID: 337
		public Span this[int index]
		{
			get
			{
				return this._spans[index];
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0009C3CC File Offset: 0x0009A9CC
		private bool Resize(int targetCount)
		{
			if (targetCount > this.Count)
			{
				for (int i = 0; i < targetCount - this.Count; i++)
				{
					this._spans.Add(new Span(null, 0));
				}
			}
			else if (targetCount < this.Count)
			{
				this.DeleteInternal(targetCount, this.Count - targetCount);
			}
			return true;
		}

		// Token: 0x0400069C RID: 1692
		private static Equals _referenceEquals = new Equals(object.ReferenceEquals);

		// Token: 0x0400069D RID: 1693
		private static Equals _equals = new Equals(object.Equals);

		// Token: 0x0400069E RID: 1694
		private FrugalStructList<Span> _spans;

		// Token: 0x0400069F RID: 1695
		private object _defaultObject;
	}
}
