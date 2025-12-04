using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x020005B7 RID: 1463
	public class StrokeCollectionChangedEventArgs : EventArgs
	{
		// Token: 0x06003A84 RID: 14980 RVA: 0x00151975 File Offset: 0x0014FF75
		internal StrokeCollectionChangedEventArgs(StrokeCollection added, StrokeCollection removed, int index) : this(added, removed)
		{
			this._index = index;
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x00151988 File Offset: 0x0014FF88
		public StrokeCollectionChangedEventArgs(StrokeCollection added, StrokeCollection removed)
		{
			if (added == null && removed == null)
			{
				throw new ArgumentException(SR.Get("CannotBothBeNull", new object[]
				{
					"added",
					"removed"
				}));
			}
			this._added = ((added == null) ? null : new StrokeCollection.ReadOnlyStrokeCollection(added));
			this._removed = ((removed == null) ? null : new StrokeCollection.ReadOnlyStrokeCollection(removed));
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06003A86 RID: 14982 RVA: 0x001519F2 File Offset: 0x0014FFF2
		public StrokeCollection Added
		{
			get
			{
				if (this._added == null)
				{
					this._added = new StrokeCollection.ReadOnlyStrokeCollection(new StrokeCollection());
				}
				return this._added;
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06003A87 RID: 14983 RVA: 0x00151A12 File Offset: 0x00150012
		public StrokeCollection Removed
		{
			get
			{
				if (this._removed == null)
				{
					this._removed = new StrokeCollection.ReadOnlyStrokeCollection(new StrokeCollection());
				}
				return this._removed;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06003A88 RID: 14984 RVA: 0x00151A32 File Offset: 0x00150032
		internal int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x04002671 RID: 9841
		private StrokeCollection.ReadOnlyStrokeCollection _added;

		// Token: 0x04002672 RID: 9842
		private StrokeCollection.ReadOnlyStrokeCollection _removed;

		// Token: 0x04002673 RID: 9843
		private int _index = -1;
	}
}
