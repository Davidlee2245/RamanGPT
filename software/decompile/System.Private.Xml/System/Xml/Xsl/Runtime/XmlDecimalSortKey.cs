using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000520 RID: 1312
	internal class XmlDecimalSortKey : XmlSortKey
	{
		// Token: 0x060033EE RID: 13294 RVA: 0x00174900 File Offset: 0x00173500
		public XmlDecimalSortKey(decimal value, XmlCollation collation)
		{
			this._decVal = (collation.DescendingOrder ? (-value) : value);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x00174920 File Offset: 0x00173520
		public override int CompareTo(object obj)
		{
			XmlDecimalSortKey xmlDecimalSortKey = obj as XmlDecimalSortKey;
			if (xmlDecimalSortKey == null)
			{
				return base.CompareToEmpty(obj);
			}
			int num = decimal.Compare(this._decVal, xmlDecimalSortKey._decVal);
			if (num == 0)
			{
				return base.BreakSortingTie(xmlDecimalSortKey);
			}
			return num;
		}

		// Token: 0x04001D0E RID: 7438
		private readonly decimal _decVal;
	}
}
