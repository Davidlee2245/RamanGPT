using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200060E RID: 1550
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false)]
	public class XmlArrayAttribute : Attribute
	{
		// Token: 0x06003EC7 RID: 16071 RVA: 0x001A5F3E File Offset: 0x001A4B3E
		public XmlArrayAttribute()
		{
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x001A5F4D File Offset: 0x001A4B4D
		public XmlArrayAttribute(string elementName)
		{
			this._elementName = elementName;
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x001A5F63 File Offset: 0x001A4B63
		// (set) Token: 0x06003ECA RID: 16074 RVA: 0x001A5F79 File Offset: 0x001A4B79
		[Nullable(1)]
		public string ElementName
		{
			[NullableContext(1)]
			get
			{
				if (this._elementName != null)
				{
					return this._elementName;
				}
				return string.Empty;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._elementName = value;
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x001A5F82 File Offset: 0x001A4B82
		// (set) Token: 0x06003ECC RID: 16076 RVA: 0x001A5F8A File Offset: 0x001A4B8A
		public string Namespace
		{
			get
			{
				return this._ns;
			}
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06003ECD RID: 16077 RVA: 0x001A5F93 File Offset: 0x001A4B93
		// (set) Token: 0x06003ECE RID: 16078 RVA: 0x001A5F9B File Offset: 0x001A4B9B
		public bool IsNullable
		{
			get
			{
				return this._nullable;
			}
			set
			{
				this._nullable = value;
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06003ECF RID: 16079 RVA: 0x001A5FA4 File Offset: 0x001A4BA4
		// (set) Token: 0x06003ED0 RID: 16080 RVA: 0x001A5FAC File Offset: 0x001A4BAC
		public XmlSchemaForm Form
		{
			get
			{
				return this._form;
			}
			set
			{
				this._form = value;
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06003ED1 RID: 16081 RVA: 0x001A5FB5 File Offset: 0x001A4BB5
		// (set) Token: 0x06003ED2 RID: 16082 RVA: 0x001A5FBD File Offset: 0x001A4BBD
		public int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.XmlDisallowNegativeValues, "Order");
				}
				this._order = value;
			}
		}

		// Token: 0x0400223C RID: 8764
		private string _elementName;

		// Token: 0x0400223D RID: 8765
		private string _ns;

		// Token: 0x0400223E RID: 8766
		private bool _nullable;

		// Token: 0x0400223F RID: 8767
		private XmlSchemaForm _form;

		// Token: 0x04002240 RID: 8768
		private int _order = -1;
	}
}
