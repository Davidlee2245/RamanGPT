using System;
using System.Collections;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000017 RID: 23
	internal sealed class XPathComparerHelper : IComparer
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00070EF0 File Offset: 0x0006FAF0
		public XPathComparerHelper(XmlSortOrder order, XmlCaseOrder caseOrder, string lang, XmlDataType dataType)
		{
			if (lang == null)
			{
				this._cinfo = CultureInfo.CurrentCulture;
			}
			else
			{
				try
				{
					this._cinfo = new CultureInfo(lang);
				}
				catch (ArgumentException)
				{
					throw;
				}
			}
			if (order == XmlSortOrder.Descending)
			{
				if (caseOrder == XmlCaseOrder.LowerFirst)
				{
					caseOrder = XmlCaseOrder.UpperFirst;
				}
				else if (caseOrder == XmlCaseOrder.UpperFirst)
				{
					caseOrder = XmlCaseOrder.LowerFirst;
				}
			}
			this._order = order;
			this._caseOrder = caseOrder;
			this._dataType = dataType;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00070F60 File Offset: 0x0006FB60
		public int Compare(object x, object y)
		{
			XmlDataType dataType = this._dataType;
			if (dataType != XmlDataType.Text)
			{
				if (dataType != XmlDataType.Number)
				{
					throw new InvalidOperationException(SR.Xml_InvalidOperation);
				}
				double num = XmlConvert.ToXPathDouble(x);
				double value = XmlConvert.ToXPathDouble(y);
				int num2 = num.CompareTo(value);
				if (this._order != XmlSortOrder.Ascending)
				{
					return -num2;
				}
				return num2;
			}
			else
			{
				string @string = Convert.ToString(x, this._cinfo);
				string string2 = Convert.ToString(y, this._cinfo);
				int num2 = this._cinfo.CompareInfo.Compare(@string, string2, (this._caseOrder != XmlCaseOrder.None) ? CompareOptions.IgnoreCase : CompareOptions.None);
				if (num2 != 0 || this._caseOrder == XmlCaseOrder.None)
				{
					if (this._order != XmlSortOrder.Ascending)
					{
						return -num2;
					}
					return num2;
				}
				else
				{
					num2 = this._cinfo.CompareInfo.Compare(@string, string2);
					if (this._caseOrder != XmlCaseOrder.LowerFirst)
					{
						return -num2;
					}
					return num2;
				}
			}
		}

		// Token: 0x0400003E RID: 62
		private readonly XmlSortOrder _order;

		// Token: 0x0400003F RID: 63
		private readonly XmlCaseOrder _caseOrder;

		// Token: 0x04000040 RID: 64
		private readonly CultureInfo _cinfo;

		// Token: 0x04000041 RID: 65
		private readonly XmlDataType _dataType;
	}
}
