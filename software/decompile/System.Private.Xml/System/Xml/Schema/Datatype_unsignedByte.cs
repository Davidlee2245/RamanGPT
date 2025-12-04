using System;

namespace System.Xml.Schema
{
	// Token: 0x02000314 RID: 788
	internal class Datatype_unsignedByte : Datatype_unsignedShort
	{
		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x0010E127 File Offset: 0x0010CD27
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedByte.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x0010E12E File Offset: 0x0010CD2E
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedByte;
			}
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x0010E134 File Offset: 0x0010CD34
		internal override int Compare(object value1, object value2)
		{
			return ((byte)value1).CompareTo((byte)value2);
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x0010E155 File Offset: 0x0010CD55
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedByte.s_atomicValueType;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x0010E15C File Offset: 0x0010CD5C
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedByte.s_listValueType;
			}
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x0010E164 File Offset: 0x0010CD64
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedByte.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				byte b;
				ex = XmlConvert.TryToByte(s, out b);
				if (ex == null)
				{
					ex = Datatype_unsignedByte.s_numeric10FacetsChecker.CheckValueFacets((short)b, this);
					if (ex == null)
					{
						typedValue = b;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010DF RID: 4319
		private static readonly Type s_atomicValueType = typeof(byte);

		// Token: 0x040010E0 RID: 4320
		private static readonly Type s_listValueType = typeof(byte[]);

		// Token: 0x040010E1 RID: 4321
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 255m);
	}
}
