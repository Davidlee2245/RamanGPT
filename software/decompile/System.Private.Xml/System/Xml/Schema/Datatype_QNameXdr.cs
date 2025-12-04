using System;

namespace System.Xml.Schema
{
	// Token: 0x02000318 RID: 792
	internal class Datatype_QNameXdr : Datatype_anySimpleType
	{
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x000EAEFF File Offset: 0x000E9AFF
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.QName;
			}
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x0010E2D0 File Offset: 0x0010CED0
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			if (s == null || s.Length == 0)
			{
				throw new XmlSchemaException(SR.Sch_EmptyAttributeValue, string.Empty);
			}
			if (nsmgr == null)
			{
				throw new ArgumentNullException("nsmgr");
			}
			object result;
			try
			{
				string text;
				result = XmlQualifiedName.Parse(s.Trim(), nsmgr, out text);
			}
			catch (XmlSchemaException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				throw new XmlSchemaException(SR.Format(SR.Sch_InvalidValue, s), innerException);
			}
			return result;
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0010E34C File Offset: 0x0010CF4C
		public override Type ValueType
		{
			get
			{
				return Datatype_QNameXdr.s_atomicValueType;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0010E353 File Offset: 0x0010CF53
		internal override Type ListValueType
		{
			get
			{
				return Datatype_QNameXdr.s_listValueType;
			}
		}

		// Token: 0x040010E3 RID: 4323
		private static readonly Type s_atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x040010E4 RID: 4324
		private static readonly Type s_listValueType = typeof(XmlQualifiedName[]);
	}
}
