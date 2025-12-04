using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A3 RID: 931
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaSimpleContent : XmlSchemaContentModel
	{
		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002555 RID: 9557 RVA: 0x00129C69 File Offset: 0x00128869
		// (set) Token: 0x06002556 RID: 9558 RVA: 0x00129C71 File Offset: 0x00128871
		[XmlElement("extension", typeof(XmlSchemaSimpleContentExtension))]
		[XmlElement("restriction", typeof(XmlSchemaSimpleContentRestriction))]
		public override XmlSchemaContent Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x04001451 RID: 5201
		private XmlSchemaContent _content;
	}
}
