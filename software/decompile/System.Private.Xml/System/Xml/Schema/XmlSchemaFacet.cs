using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000377 RID: 887
	[Nullable(0)]
	[NullableContext(2)]
	public abstract class XmlSchemaFacet : XmlSchemaAnnotated
	{
		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06002440 RID: 9280 RVA: 0x00126CE3 File Offset: 0x001258E3
		// (set) Token: 0x06002441 RID: 9281 RVA: 0x00126CEB File Offset: 0x001258EB
		[XmlAttribute("value")]
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06002442 RID: 9282 RVA: 0x00126CF4 File Offset: 0x001258F4
		// (set) Token: 0x06002443 RID: 9283 RVA: 0x00126CFC File Offset: 0x001258FC
		[DefaultValue(false)]
		[XmlAttribute("fixed")]
		public virtual bool IsFixed
		{
			get
			{
				return this._isFixed;
			}
			set
			{
				if (!(this is XmlSchemaEnumerationFacet) && !(this is XmlSchemaPatternFacet))
				{
					this._isFixed = value;
				}
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06002444 RID: 9284 RVA: 0x00126D15 File Offset: 0x00125915
		// (set) Token: 0x06002445 RID: 9285 RVA: 0x00126D1D File Offset: 0x0012591D
		internal FacetType FacetType
		{
			get
			{
				return this._facetType;
			}
			set
			{
				this._facetType = value;
			}
		}

		// Token: 0x040013EF RID: 5103
		private string _value;

		// Token: 0x040013F0 RID: 5104
		private bool _isFixed;

		// Token: 0x040013F1 RID: 5105
		private FacetType _facetType;
	}
}
