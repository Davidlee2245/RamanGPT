using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200051E RID: 1310
	internal abstract class XmlSortKey : IComparable
	{
		// Token: 0x17000DCA RID: 3530
		// (set) Token: 0x060033E5 RID: 13285 RVA: 0x0017481C File Offset: 0x0017341C
		public int Priority
		{
			set
			{
				for (XmlSortKey xmlSortKey = this; xmlSortKey != null; xmlSortKey = xmlSortKey._nextKey)
				{
					xmlSortKey._priority = value;
				}
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x0017483E File Offset: 0x0017343E
		public XmlSortKey AddSortKey(XmlSortKey sortKey)
		{
			if (this._nextKey != null)
			{
				this._nextKey.AddSortKey(sortKey);
			}
			else
			{
				this._nextKey = sortKey;
			}
			return this;
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x0017485F File Offset: 0x0017345F
		protected int BreakSortingTie(XmlSortKey that)
		{
			if (this._nextKey != null)
			{
				return this._nextKey.CompareTo(that._nextKey);
			}
			if (this._priority >= that._priority)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x0017488C File Offset: 0x0017348C
		protected int CompareToEmpty(object obj)
		{
			XmlEmptySortKey xmlEmptySortKey = obj as XmlEmptySortKey;
			if (!xmlEmptySortKey.IsEmptyGreatest)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060033E9 RID: 13289
		public abstract int CompareTo(object that);

		// Token: 0x04001D0B RID: 7435
		private int _priority;

		// Token: 0x04001D0C RID: 7436
		private XmlSortKey _nextKey;
	}
}
