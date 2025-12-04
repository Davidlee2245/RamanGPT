using System;
using System.Globalization;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000523 RID: 1315
	internal class XmlStringSortKey : XmlSortKey
	{
		// Token: 0x060033F4 RID: 13300 RVA: 0x00174A22 File Offset: 0x00173622
		public XmlStringSortKey(SortKey sortKey, bool descendingOrder)
		{
			this._sortKey = sortKey;
			this._descendingOrder = descendingOrder;
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x00174A38 File Offset: 0x00173638
		public XmlStringSortKey(byte[] sortKey, bool descendingOrder)
		{
			this._sortKeyBytes = sortKey;
			this._descendingOrder = descendingOrder;
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x00174A50 File Offset: 0x00173650
		public override int CompareTo(object obj)
		{
			XmlStringSortKey xmlStringSortKey = obj as XmlStringSortKey;
			if (xmlStringSortKey == null)
			{
				return base.CompareToEmpty(obj);
			}
			int num;
			if (this._sortKey != null)
			{
				num = SortKey.Compare(this._sortKey, xmlStringSortKey._sortKey);
			}
			else
			{
				int num2 = (this._sortKeyBytes.Length < xmlStringSortKey._sortKeyBytes.Length) ? this._sortKeyBytes.Length : xmlStringSortKey._sortKeyBytes.Length;
				for (int i = 0; i < num2; i++)
				{
					if (this._sortKeyBytes[i] < xmlStringSortKey._sortKeyBytes[i])
					{
						num = -1;
						goto IL_BC;
					}
					if (this._sortKeyBytes[i] > xmlStringSortKey._sortKeyBytes[i])
					{
						num = 1;
						goto IL_BC;
					}
				}
				if (this._sortKeyBytes.Length < xmlStringSortKey._sortKeyBytes.Length)
				{
					num = -1;
				}
				else if (this._sortKeyBytes.Length > xmlStringSortKey._sortKeyBytes.Length)
				{
					num = 1;
				}
				else
				{
					num = 0;
				}
			}
			IL_BC:
			if (num == 0)
			{
				return base.BreakSortingTie(xmlStringSortKey);
			}
			if (!this._descendingOrder)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x04001D11 RID: 7441
		private readonly SortKey _sortKey;

		// Token: 0x04001D12 RID: 7442
		private readonly byte[] _sortKeyBytes;

		// Token: 0x04001D13 RID: 7443
		private readonly bool _descendingOrder;
	}
}
