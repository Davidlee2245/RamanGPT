using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000360 RID: 864
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaAppInfo : XmlSchemaObject
	{
		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x0600230A RID: 8970 RVA: 0x00124B43 File Offset: 0x00123743
		// (set) Token: 0x0600230B RID: 8971 RVA: 0x00124B4B File Offset: 0x0012374B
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

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x0600230C RID: 8972 RVA: 0x00124B54 File Offset: 0x00123754
		// (set) Token: 0x0600230D RID: 8973 RVA: 0x00124B5C File Offset: 0x0012375C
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

		// Token: 0x0400136D RID: 4973
		private string _source;

		// Token: 0x0400136E RID: 4974
		private XmlNode[] _markup;
	}
}
