using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200038A RID: 906
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaXPath : XmlSchemaAnnotated
	{
		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x00126F96 File Offset: 0x00125B96
		// (set) Token: 0x0600247C RID: 9340 RVA: 0x00126F9E File Offset: 0x00125B9E
		[XmlAttribute("xpath")]
		[DefaultValue("")]
		public string XPath
		{
			get
			{
				return this._xpath;
			}
			set
			{
				this._xpath = value;
			}
		}

		// Token: 0x04001404 RID: 5124
		private string _xpath;
	}
}
