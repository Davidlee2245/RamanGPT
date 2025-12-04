using System;

namespace System.Xml.Schema
{
	// Token: 0x02000313 RID: 787
	internal class Datatype_unsignedShort : Datatype_unsignedInt
	{
		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x0010E060 File Offset: 0x0010CC60
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedShort.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x0010E067 File Offset: 0x0010CC67
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedShort;
			}
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x0010E06C File Offset: 0x0010CC6C
		internal override int Compare(object value1, object value2)
		{
			return ((ushort)value1).CompareTo((ushort)value2);
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x0010E08D File Offset: 0x0010CC8D
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedShort.s_atomicValueType;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x0010E094 File Offset: 0x0010CC94
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedShort.s_listValueType;
			}
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x0010E09C File Offset: 0x0010CC9C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedShort.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ushort num;
				ex = XmlConvert.TryToUInt16(s, out num);
				if (ex == null)
				{
					ex = Datatype_unsignedShort.s_numeric10FacetsChecker.CheckValueFacets((int)num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010DC RID: 4316
		private static readonly Type s_atomicValueType = typeof(ushort);

		// Token: 0x040010DD RID: 4317
		private static readonly Type s_listValueType = typeof(ushort[]);

		// Token: 0x040010DE RID: 4318
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 65535m);
	}
}
