using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000372 RID: 882
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaDocumentation : XmlSchemaObject
	{
		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x0012653C File Offset: 0x0012513C
		// (set) Token: 0x060023DE RID: 9182 RVA: 0x00126544 File Offset: 0x00125144
		[XmlAttribute("source", DataType = "anyURI")]
		public string Source
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x0012654D File Offset: 0x0012514D
		// (set) Token: 0x060023E0 RID: 9184 RVA: 0x00126555 File Offset: 0x00125155
		[XmlAttribute("xml:lang")]
		public string Language
		{
			get
			{
				return this._language;
			}
			[param: DisallowNull]
			set
			{
				this._language = (string)XmlSchemaDocumentation.s_languageType.Datatype.ParseValue(value, null, null);
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x00126574 File Offset: 0x00125174
		// (set) Token: 0x060023E2 RID: 9186 RVA: 0x0012657C File Offset: 0x0012517C
		[XmlText]
		[XmlAnyElement]
		public XmlNode[] Markup
		{
			get
			{
				return this._markup;
			}
			set
			{
				this._markup = value;
			}
		}

		// Token: 0x040013BB RID: 5051
		private string _source;

		// Token: 0x040013BC RID: 5052
		private string _language;

		// Token: 0x040013BD RID: 5053
		private XmlNode[] _markup;

		// Token: 0x040013BE RID: 5054
		private static readonly XmlSchemaSimpleType s_languageType = DatatypeImplementation.GetSimpleTypeFromXsdType(new XmlQualifiedName("language", "http://www.w3.org/2001/XMLSchema"));
	}
}
