using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000617 RID: 1559
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	public class XmlElementAttribute : Attribute
	{
		// Token: 0x06003F44 RID: 16196 RVA: 0x001A6FFC File Offset: 0x001A5BFC
		public XmlElementAttribute()
		{
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x001A700B File Offset: 0x001A5C0B
		public XmlElementAttribute(string elementName)
		{
			this._elementName = elementName;
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x001A7021 File Offset: 0x001A5C21
		public XmlElementAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x001A7037 File Offset: 0x001A5C37
		public XmlElementAttribute(string elementName, Type type)
		{
			this._elementName = elementName;
			this._type = type;
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x001A7054 File Offset: 0x001A5C54
		// (set) Token: 0x06003F49 RID: 16201 RVA: 0x001A705C File Offset: 0x001A5C5C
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

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x001A7065 File Offset: 0x001A5C65
		// (set) Token: 0x06003F4B RID: 16203 RVA: 0x001A707B File Offset: 0x001A5C7B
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

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06003F4C RID: 16204 RVA: 0x001A7084 File Offset: 0x001A5C84
		// (set) Token: 0x06003F4D RID: 16205 RVA: 0x001A708C File Offset: 0x001A5C8C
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

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06003F4E RID: 16206 RVA: 0x001A7095 File Offset: 0x001A5C95
		// (set) Token: 0x06003F4F RID: 16207 RVA: 0x001A70AB File Offset: 0x001A5CAB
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

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x001A70B4 File Offset: 0x001A5CB4
		// (set) Token: 0x06003F51 RID: 16209 RVA: 0x001A70BC File Offset: 0x001A5CBC
		public bool IsNullable
		{
			get
			{
				return this._nullable;
			}
			set
			{
				this._nullable = value;
				this._nullableSpecified = true;
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06003F52 RID: 16210 RVA: 0x001A70CC File Offset: 0x001A5CCC
		internal bool IsNullableSpecified
		{
			get
			{
				return this._nullableSpecified;
			}
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x001A70D4 File Offset: 0x001A5CD4
		internal bool GetIsNullableSpecified()
		{
			return this.IsNullableSpecified;
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06003F54 RID: 16212 RVA: 0x001A70DC File Offset: 0x001A5CDC
		// (set) Token: 0x06003F55 RID: 16213 RVA: 0x001A70E4 File Offset: 0x001A5CE4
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

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06003F56 RID: 16214 RVA: 0x001A70ED File Offset: 0x001A5CED
		// (set) Token: 0x06003F57 RID: 16215 RVA: 0x001A70F5 File Offset: 0x001A5CF5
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

		// Token: 0x04002271 RID: 8817
		private string _elementName;

		// Token: 0x04002272 RID: 8818
		private Type _type;

		// Token: 0x04002273 RID: 8819
		private string _ns;

		// Token: 0x04002274 RID: 8820
		private string _dataType;

		// Token: 0x04002275 RID: 8821
		private bool _nullable;

		// Token: 0x04002276 RID: 8822
		private bool _nullableSpecified;

		// Token: 0x04002277 RID: 8823
		private XmlSchemaForm _form;

		// Token: 0x04002278 RID: 8824
		private int _order = -1;
	}
}
