using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000521 RID: 1313
	internal class XmlIntegerSortKey : XmlSortKey
	{
		// Token: 0x060033F0 RID: 13296 RVA: 0x0017495D File Offset: 0x0017355D
		public XmlIntegerSortKey(long value, XmlCollation collation)
		{
			this._longVal = (collation.DescendingOrder ? (~value) : value);
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x00174978 File Offset: 0x00173578
		public override int CompareTo(object obj)
		{
			XmlIntegerSortKey xmlIntegerSortKey = obj as XmlIntegerSortKey;
			if (xmlIntegerSortKey == null)
			{
				return base.CompareToEmpty(obj);
			}
			if (this._longVal == xmlIntegerSortKey._longVal)
			{
				return base.BreakSortingTie(xmlIntegerSortKey);
			}
			if (this._longVal >= xmlIntegerSortKey._longVal)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x04001D0F RID: 7439
		private readonly long _longVal;
	}
}
