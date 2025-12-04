using System;

namespace MS.Utility
{
	// Token: 0x02000013 RID: 19
	internal abstract class FrugalListBase<T>
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x000254BD File Offset: 0x00023ABD
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000254C5 File Offset: 0x00023AC5
		internal void TrustedSetCount(int newCount)
		{
			this._count = newCount;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060001C7 RID: 455
		public abstract int Capacity { get; }

		// Token: 0x060001C8 RID: 456
		public abstract FrugalListStoreState Add(T value);

		// Token: 0x060001C9 RID: 457
		public abstract void Clear();

		// Token: 0x060001CA RID: 458
		public abstract bool Contains(T value);

		// Token: 0x060001CB RID: 459
		public abstract int IndexOf(T value);

		// Token: 0x060001CC RID: 460
		public abstract void Insert(int index, T value);

		// Token: 0x060001CD RID: 461
		public abstract void SetAt(int index, T value);

		// Token: 0x060001CE RID: 462
		public abstract bool Remove(T value);

		// Token: 0x060001CF RID: 463
		public abstract void RemoveAt(int index);

		// Token: 0x060001D0 RID: 464
		public abstract T EntryAt(int index);

		// Token: 0x060001D1 RID: 465
		public abstract void Promote(FrugalListBase<T> newList);

		// Token: 0x060001D2 RID: 466
		public abstract T[] ToArray();

		// Token: 0x060001D3 RID: 467
		public abstract void CopyTo(T[] array, int index);

		// Token: 0x060001D4 RID: 468
		public abstract object Clone();

		// Token: 0x060001D5 RID: 469 RVA: 0x000254CE File Offset: 0x00023ACE
		public virtual FrugalListBase<T>.Compacter NewCompacter(int newCount)
		{
			return new FrugalListBase<T>.Compacter(this, newCount);
		}

		// Token: 0x040007C4 RID: 1988
		protected int _count;

		// Token: 0x020002BE RID: 702
		internal class Compacter
		{
			// Token: 0x0600150A RID: 5386 RVA: 0x0005F929 File Offset: 0x0005DF29
			public Compacter(FrugalListBase<T> store, int newCount)
			{
				this._store = store;
				this._newCount = newCount;
			}

			// Token: 0x0600150B RID: 5387 RVA: 0x0005F93F File Offset: 0x0005DF3F
			public void Include(int start, int end)
			{
				this.IncludeOverride(start, end);
				this._previousEnd = end;
			}

			// Token: 0x0600150C RID: 5388 RVA: 0x0005F950 File Offset: 0x0005DF50
			protected virtual void IncludeOverride(int start, int end)
			{
				for (int i = start; i < end; i++)
				{
					FrugalListBase<T> store = this._store;
					int validItemCount = this._validItemCount;
					this._validItemCount = validItemCount + 1;
					store.SetAt(validItemCount, this._store.EntryAt(i));
				}
			}

			// Token: 0x0600150D RID: 5389 RVA: 0x0005F994 File Offset: 0x0005DF94
			public virtual FrugalListBase<T> Finish()
			{
				T value = default(T);
				int i = this._validItemCount;
				int count = this._store._count;
				while (i < count)
				{
					this._store.SetAt(i, value);
					i++;
				}
				this._store._count = this._validItemCount;
				return this._store;
			}

			// Token: 0x040017D5 RID: 6101
			protected FrugalListBase<T> _store;

			// Token: 0x040017D6 RID: 6102
			protected int _validItemCount;

			// Token: 0x040017D7 RID: 6103
			protected int _previousEnd;

			// Token: 0x040017D8 RID: 6104
			private int _newCount;
		}
	}
}
