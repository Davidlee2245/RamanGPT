using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000611 RID: 1553
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class XmlAttributeAttribute : Attribute
	{
		// Token: 0x06003EF0 RID: 16112 RVA: 0x0007002C File Offset: 0x0006EC2C
		public XmlAttributeAttribute()
		{
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x001A60CB File Offset: 0x001A4CCB
		public XmlAttributeAttribute(string attributeName)
		{
			this._attributeName = attributeName;
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x001A60DA File Offset: 0x001A4CDA
		public XmlAttributeAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x001A60E9 File Offset: 0x001A4CE9
		public XmlAttributeAttribute(string attributeName, Type type)
		{
			this._attributeName = attributeName;
			this._type = type;
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x001A60FF File Offset: 0x001A4CFF
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x001A6107 File Offset: 0x001A4D07
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x001A6110 File Offset: 0x001A4D10
		// (set) Token: 0x06003EF7 RID: 16119 RVA: 0x001A6126 File Offset: 0x001A4D26
		[Nullable(1)]
		public string AttributeName
		{
			[NullableContext(1)]
			get
			{
				if (this._attributeName != null)
				{
					return this._attributeName;
				}
				return string.Empty;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._attributeName = value;
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x001A612F File Offset: 0x001A4D2F
		// (set) Token: 0x06003EF9 RID: 16121 RVA: 0x001A6137 File Offset: 0x001A4D37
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

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x001A6140 File Offset: 0x001A4D40
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x001A6156 File Offset: 0x001A4D56
		[Nullable(1)]
		public string DataType
		{
			[NullableContext(1)]
			get
			{
				if (this._dataType != null)
				{
					return this._dataType;
				}
				return string.Empty;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._dataType = value;
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x001A615F File Offset: 0x001A4D5F
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x001A6167 File Offset: 0x001A4D67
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

		// Token: 0x04002249 RID: 8777
		private string _attributeName;

		// Token: 0x0400224A RID: 8778
		private Type _type;

		// Token: 0x0400224B RID: 8779
		private string _ns;

		// Token: 0x0400224C RID: 8780
		private string _dataType;

		// Token: 0x0400224D RID: 8781
		private XmlSchemaForm _form;
	}
}
