using System;

namespace System.Xml.Schema
{
	// Token: 0x0200031B RID: 795
	internal class Datatype_fixed : Datatype_decimal
	{
		// Token: 0x06001FE3 RID: 8163 RVA: 0x0010E450 File Offset: 0x0010D050
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			Exception ex;
			try
			{
				Numeric10FacetsChecker numeric10FacetsChecker = this.FacetsChecker as Numeric10FacetsChecker;
				decimal num = XmlConvert.ToDecimal(s);
				ex = numeric10FacetsChecker.CheckTotalAndFractionDigits(num, 18, 4, true, true);
				if (ex == null)
				{
					return num;
				}
			}
			catch (XmlSchemaException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				throw new XmlSchemaException(SR.Format(SR.Sch_InvalidValue, s), innerException);
			}
			throw ex;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x0010E4C4 File Offset: 0x0010D0C4
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			decimal num;
			Exception ex = XmlConvert.TryToDecimal(s, out num);
			if (ex == null)
			{
				Numeric10FacetsChecker numeric10FacetsChecker = this.FacetsChecker as Numeric10FacetsChecker;
				ex = numeric10FacetsChecker.CheckTotalAndFractionDigits(num, 18, 4, true, true);
				if (ex == null)
				{
					typedValue = num;
					return null;
				}
			}
			return ex;
		}
	}
}
