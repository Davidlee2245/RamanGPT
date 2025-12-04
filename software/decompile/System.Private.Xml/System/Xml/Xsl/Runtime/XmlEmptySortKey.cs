using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200051F RID: 1311
	internal class XmlEmptySortKey : XmlSortKey
	{
		// Token: 0x060033EB RID: 13291 RVA: 0x001748AB File Offset: 0x001734AB
		public XmlEmptySortKey(XmlCollation collation)
		{
			this._isEmptyGreatest = (collation.EmptyGreatest != collation.DescendingOrder);
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060033EC RID: 13292 RVA: 0x001748CA File Offset: 0x001734CA
		public bool IsEmptyGreatest
		{
			get
			{
				return this._isEmptyGreatest;
			}
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x001748D4 File Offset: 0x001734D4
		public override int CompareTo(object obj)
		{
			XmlEmptySortKey xmlEmptySortKey = obj as XmlEmptySortKey;
			if (xmlEmptySortKey == null)
			{
				return -(obj as XmlSortKey).CompareTo(this);
			}
			return base.BreakSortingTie(xmlEmptySortKey);
		}

		// Token: 0x04001D0D RID: 7437
		private readonly bool _isEmptyGreatest;
	}
}
