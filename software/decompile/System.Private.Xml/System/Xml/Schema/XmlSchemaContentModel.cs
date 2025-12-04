using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200036D RID: 877
	[NullableContext(2)]
	[Nullable(0)]
	public abstract class XmlSchemaContentModel : XmlSchemaAnnotated
	{
		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060023BA RID: 9146
		// (set) Token: 0x060023BB RID: 9147
		[XmlIgnore]
		public abstract XmlSchemaContent Content { get; set; }
	}
}
