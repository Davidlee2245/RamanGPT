using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000368 RID: 872
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaComplexContent : XmlSchemaContentModel
	{
		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x001254E7 File Offset: 0x001240E7
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x001254EF File Offset: 0x001240EF
		[XmlAttribute("mixed")]
		public bool IsMixed
		{
			get
			{
				return this._isMixed;
			}
			set
			{
				this._isMixed = value;
				this._hasMixedAttribute = true;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x001254FF File Offset: 0x001240FF
		// (set) Token: 0x06002378 RID: 9080 RVA: 0x00125507 File Offset: 0x00124107
		[XmlElement("restriction", typeof(XmlSchemaComplexContentRestriction))]
		[XmlElement("extension", typeof(XmlSchemaComplexContentExtension))]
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

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x00125510 File Offset: 0x00124110
		[XmlIgnore]
		internal bool HasMixedAttribute
		{
			get
			{
				return this._hasMixedAttribute;
			}
		}

		// Token: 0x0400138F RID: 5007
		private XmlSchemaContent _content;

		// Token: 0x04001390 RID: 5008
		private bool _isMixed;

		// Token: 0x04001391 RID: 5009
		private bool _hasMixedAttribute;
	}
}
