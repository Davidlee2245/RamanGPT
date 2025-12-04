using System;

namespace System.Xml.Schema
{
	// Token: 0x02000316 RID: 790
	internal class Datatype_doubleXdr : Datatype_double
	{
		// Token: 0x06001FCF RID: 8143 RVA: 0x0010E218 File Offset: 0x0010CE18
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			double num;
			try
			{
				num = XmlConvert.ToDouble(s);
			}
			catch (Exception innerException)
			{
				throw new XmlSchemaException(SR.Format(SR.Sch_InvalidValue, s), innerException);
			}
			if (!double.IsFinite(num))
			{
				throw new XmlSchemaException(SR.Sch_InvalidValue, s);
			}
			return num;
		}
	}
}
