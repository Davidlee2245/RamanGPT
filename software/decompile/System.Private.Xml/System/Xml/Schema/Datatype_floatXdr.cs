using System;

namespace System.Xml.Schema
{
	// Token: 0x02000317 RID: 791
	internal class Datatype_floatXdr : Datatype_float
	{
		// Token: 0x06001FD1 RID: 8145 RVA: 0x0010E274 File Offset: 0x0010CE74
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			float num;
			try
			{
				num = XmlConvert.ToSingle(s);
			}
			catch (Exception innerException)
			{
				throw new XmlSchemaException(SR.Format(SR.Sch_InvalidValue, s), innerException);
			}
			if (!float.IsFinite(num))
			{
				throw new XmlSchemaException(SR.Sch_InvalidValue, s);
			}
			return num;
		}
	}
}
