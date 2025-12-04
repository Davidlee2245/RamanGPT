using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200038D RID: 909
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaKeyref : XmlSchemaIdentityConstraint
	{
		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002480 RID: 9344 RVA: 0x00126FAF File Offset: 0x00125BAF
		// (set) Token: 0x06002481 RID: 9345 RVA: 0x00126FB7 File Offset: 0x00125BB7
		[XmlAttribute("refer")]
		public XmlQualifiedName Refer
		{
			get
			{
				return this._refer;
			}
			set
			{
				this._refer = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x04001405 RID: 5125
		private XmlQualifiedName _refer = XmlQualifiedName.Empty;
	}
}
