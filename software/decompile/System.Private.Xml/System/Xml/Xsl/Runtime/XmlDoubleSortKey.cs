using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000524 RID: 1316
	internal class XmlDoubleSortKey : XmlSortKey
	{
		// Token: 0x060033F7 RID: 13303 RVA: 0x00174B30 File Offset: 0x00173730
		public XmlDoubleSortKey(double value, XmlCollation collation)
		{
			if (double.IsNaN(value))
			{
				this._isNaN = true;
				this._dblVal = ((collation.EmptyGreatest != collation.DescendingOrder) ? double.PositiveInfinity : double.NegativeInfinity);
				return;
			}
			this._dblVal = (collation.DescendingOrder ? (-value) : value);
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x00174B90 File Offset: 0x00173790
		public override int CompareTo(object obj)
		{
			XmlDoubleSortKey xmlDoubleSortKey = obj as XmlDoubleSortKey;
			if (xmlDoubleSortKey == null)
			{
				if (this._isNaN)
				{
					return base.BreakSortingTie(obj as XmlSortKey);
				}
				return base.CompareToEmpty(obj);
			}
			else if (this._dblVal == xmlDoubleSortKey._dblVal)
			{
				if (this._isNaN)
				{
					if (xmlDoubleSortKey._isNaN)
					{
						return base.BreakSortingTie(xmlDoubleSortKey);
					}
					if (this._dblVal != double.NegativeInfinity)
					{
						return 1;
					}
					return -1;
				}
				else
				{
					if (!xmlDoubleSortKey._isNaN)
					{
						return base.BreakSortingTie(xmlDoubleSortKey);
					}
					if (xmlDoubleSortKey._dblVal != double.NegativeInfinity)
					{
						return -1;
					}
					return 1;
				}
			}
			else
			{
				if (this._dblVal >= xmlDoubleSortKey._dblVal)
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x04001D14 RID: 7444
		private readonly double _dblVal;

		// Token: 0x04001D15 RID: 7445
		private readonly bool _isNaN;
	}
}
