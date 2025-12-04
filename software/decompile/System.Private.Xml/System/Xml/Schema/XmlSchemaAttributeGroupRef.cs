using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000363 RID: 867
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaAttributeGroupRef : XmlSchemaAnnotated
	{
		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x00124E55 File Offset: 0x00123A55
		// (set) Token: 0x06002341 RID: 9025 RVA: 0x00124E5D File Offset: 0x00123A5D
		[XmlAttribute("ref")]
		public XmlQualifiedName RefName
		{
			get
			{
				return this._refName;
			}
			[param: AllowNull]
			set
			{
				this._refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x04001382 RID: 4994
		private XmlQualifiedName _refName = XmlQualifiedName.Empty;
	}
}
