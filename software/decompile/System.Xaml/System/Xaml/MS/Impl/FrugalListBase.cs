using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x0200006A RID: 106
	internal abstract class FrugalListBase<T>
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0002B5D1 File Offset: 0x0002A3D1
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0002B5D9 File Offset: 0x0002A3D9
		internal void TrustedSetCount(int newCount)
		{
			this._count = newCount;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060004F0 RID: 1264
		public abstract int Capacity { get; }

		// Token: 0x060004F1 RID: 1265
		public abstract FrugalListStoreState Add(T value);

		// Token: 0x060004F2 RID: 1266
		public abstract void Clear();

		// Token: 0x060004F3 RID: 1267
		public abstract bool Contains(T value);

		// Token: 0x060004F4 RID: 1268
		public abstract int IndexOf(T value);

		// Token: 0x060004F5 RID: 1269
		public abstract void Insert(int index, T value);

		// Token: 0x060004F6 RID: 1270
		public abstract void SetAt(int index, T value);

		// Token: 0x060004F7 RID: 1271
		public abstract bool Remove(T value);

		// Token: 0x060004F8 RID: 1272
		public abstract void RemoveAt(int index);

		// Token: 0x060004F9 RID: 1273
		public abstract T EntryAt(int index);

		// Token: 0x060004FA RID: 1274
		public abstract void Promote(FrugalListBase<T> newList);

		// Token: 0x060004FB RID: 1275
		public abstract T[] ToArray();

		// Token: 0x060004FC RID: 1276
		public abstract void CopyTo(T[] array, int index);

		// Token: 0x060004FD RID: 1277
		public abstract object Clone();

		// Token: 0x060004FE RID: 1278 RVA: 0x0002B5E2 File Offset: 0x0002A3E2
		public virtual FrugalListBase<T>.Compacter NewCompacter(int newCount)
		{
			return new FrugalListBase<T>.Compacter(this, newCount);
		}

		// Token: 0x040002FE RID: 766
		protected int _count;

		// Token: 0x0200012E RID: 302
		internal class Compacter
		{
			// Token: 0x06000D19 RID: 3353 RVA: 0x00044A57 File Offset: 0x00043857
			public Compacter(FrugalListBase<T> store, int newCount)
			{
				this._store = store;
				this._newCount = newCount;
			}

			// Token: 0x06000D1A RID: 3354 RVA: 0x00044A6D File Offset: 0x0004386D
			public void Include(int start, int end)
			{
				this.IncludeOverride(start, end);
				this._previousEnd = end;
			}

			// Token: 0x06000D1B RID: 3355 RVA: 0x00044A80 File Offset: 0x00043880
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

			// Token: 0x06000D1C RID: 3356 RVA: 0x00044AC4 File Offset: 0x000438C4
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

			// Token: 0x04000597 RID: 1431
			protected FrugalListBase<T> _store;

			// Token: 0x04000598 RID: 1432
			protected int _validItemCount;

			// Token: 0x04000599 RID: 1433
			protected int _previousEnd;

			// Token: 0x0400059A RID: 1434
			private int _newCount;
		}
	}
}
