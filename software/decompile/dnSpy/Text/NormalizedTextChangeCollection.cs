using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000039 RID: 57
	internal sealed class NormalizedTextChangeCollection : INormalizedTextChangeCollection, IList<ITextChange>, ICollection<ITextChange>, IEnumerable<ITextChange>, IEnumerable
	{
		// Token: 0x17000088 RID: 136
		public ITextChange this[int index]
		{
			get
			{
				return this.changes[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000D92B File Offset: 0x0000BB2B
		public int Count
		{
			get
			{
				return this.changes.Length;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000D935 File Offset: 0x0000BB35
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000D938 File Offset: 0x0000BB38
		public bool IncludesLineChanges
		{
			get
			{
				ITextChange[] array = this.changes;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].LineCountDelta != 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000D967 File Offset: 0x0000BB67
		private NormalizedTextChangeCollection(ITextChange[] changes)
		{
			this.changes = changes;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000D976 File Offset: 0x0000BB76
		public static INormalizedTextChangeCollection Create(IList<ITextChange> changes)
		{
			if (changes.Count == 0)
			{
				return new NormalizedTextChangeCollection(Array.Empty<ITextChange>());
			}
			return new NormalizedTextChangeCollection(NormalizedTextChangeCollection.CreateNormalizedList(changes).ToArray<ITextChange>());
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000D99C File Offset: 0x0000BB9C
		public static IList<ITextChange> CreateNormalizedList(IList<ITextChange> changes)
		{
			if (changes.Count == 0)
			{
				return Array.Empty<ITextChange>();
			}
			List<ITextChange> list = new List<ITextChange>(changes.Count);
			list.AddRange(changes);
			list.Sort(NormalizedTextChangeCollection.Comparer.Instance);
			for (int i = list.Count - 2; i >= 0; i--)
			{
				ITextChange a = list[i];
				ITextChange b = list[i + 1];
				if (a.OldSpan.OverlapsWith(b.OldSpan))
				{
					throw new NotSupportedException("Overlapping ITextChanges is not supported");
				}
				if (a.OldSpan.IntersectsWith(b.OldSpan))
				{
					list[i] = new TextChange(a.OldPosition, a.OldText + b.OldText, a.NewText + b.NewText);
					list.RemoveAt(i + 1);
				}
			}
			int deletedChars = 0;
			for (int j = 0; j < list.Count; j++)
			{
				ITextChange change = list[j];
				if (deletedChars != 0)
				{
					TextChange newChange = new TextChange(change.OldPosition, change.OldText, change.NewPosition - deletedChars, change.NewText);
					list[j] = newChange;
				}
				deletedChars += -change.Delta;
			}
			return new NormalizedTextChangeCollection(list.ToArray());
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000DAE4 File Offset: 0x0000BCE4
		public bool Contains(ITextChange item)
		{
			return Array.IndexOf<ITextChange>(this.changes, item) >= 0;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		public int IndexOf(ITextChange item)
		{
			return Array.IndexOf<ITextChange>(this.changes, item);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000DB06 File Offset: 0x0000BD06
		public void CopyTo(ITextChange[] array, int arrayIndex)
		{
			Array.Copy(this.changes, 0, array, arrayIndex, this.changes.Length);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000DB1E File Offset: 0x0000BD1E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000DB26 File Offset: 0x0000BD26
		public IEnumerator<ITextChange> GetEnumerator()
		{
			foreach (ITextChange c in this.changes)
			{
				yield return c;
			}
			ITextChange[] array = null;
			yield break;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000DB35 File Offset: 0x0000BD35
		public void Add(ITextChange item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000DB3C File Offset: 0x0000BD3C
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000DB43 File Offset: 0x0000BD43
		public void Insert(int index, ITextChange item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000DB4A File Offset: 0x0000BD4A
		public bool Remove(ITextChange item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000DB51 File Offset: 0x0000BD51
		public void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040000A5 RID: 165
		private readonly ITextChange[] changes;

		// Token: 0x02000780 RID: 1920
		private sealed class Comparer : IComparer<ITextChange>
		{
			// Token: 0x060039D0 RID: 14800 RVA: 0x000DF613 File Offset: 0x000DD813
			public int Compare([AllowNull] ITextChange x, [AllowNull] ITextChange y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				return x.OldPosition - y.OldPosition;
			}

			// Token: 0x0400164C RID: 5708
			public static readonly NormalizedTextChangeCollection.Comparer Instance = new NormalizedTextChangeCollection.Comparer();
		}
	}
}
