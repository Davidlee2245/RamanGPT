using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000522 RID: 1314
	internal class XmlIntSortKey : XmlSortKey
	{
		// Token: 0x060033F2 RID: 13298 RVA: 0x001749BE File Offset: 0x001735BE
		public XmlIntSortKey(int value, XmlCollation collation)
		{
			this._intVal = (collation.DescendingOrder ? (~value) : value);
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x001749DC File Offset: 0x001735DC
		public override int CompareTo(object obj)
		{
			XmlIntSortKey xmlIntSortKey = obj as XmlIntSortKey;
			if (xmlIntSortKey == null)
			{
				return base.CompareToEmpty(obj);
			}
			if (this._intVal == xmlIntSortKey._intVal)
			{
				return base.BreakSortingTie(xmlIntSortKey);
			}
			if (this._intVal >= xmlIntSortKey._intVal)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x04001D10 RID: 7440
		private readonly int _intVal;
	}
}
