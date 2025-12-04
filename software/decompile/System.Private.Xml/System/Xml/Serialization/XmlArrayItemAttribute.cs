using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200060F RID: 1551
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	public class XmlArrayItemAttribute : Attribute
	{
		// Token: 0x06003ED3 RID: 16083 RVA: 0x0007002C File Offset: 0x0006EC2C
		public XmlArrayItemAttribute()
		{
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x001A5FDA File Offset: 0x001A4BDA
		public XmlArrayItemAttribute(string elementName)
		{
			this._elementName = elementName;
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x001A5FE9 File Offset: 0x001A4BE9
		public XmlArrayItemAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x001A5FF8 File Offset: 0x001A4BF8
		public XmlArrayItemAttribute(string elementName, Type type)
		{
			this._elementName = elementName;
			this._type = type;
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06003ED7 RID: 16087 RVA: 0x001A600E File Offset: 0x001A4C0E
		// (set) Token: 0x06003ED8 RID: 16088 RVA: 0x001A6016 File Offset: 0x001A4C16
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

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06003ED9 RID: 16089 RVA: 0x001A601F File Offset: 0x001A4C1F
		// (set) Token: 0x06003EDA RID: 16090 RVA: 0x001A6035 File Offset: 0x001A4C35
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

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06003EDB RID: 16091 RVA: 0x001A603E File Offset: 0x001A4C3E
		// (set) Token: 0x06003EDC RID: 16092 RVA: 0x001A6046 File Offset: 0x001A4C46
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

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06003EDD RID: 16093 RVA: 0x001A604F File Offset: 0x001A4C4F
		// (set) Token: 0x06003EDE RID: 16094 RVA: 0x001A6057 File Offset: 0x001A4C57
		public int NestingLevel
		{
			get
			{
				return this._nestingLevel;
			}
			set
			{
				this._nestingLevel = value;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06003EDF RID: 16095 RVA: 0x001A6060 File Offset: 0x001A4C60
		// (set) Token: 0x06003EE0 RID: 16096 RVA: 0x001A6076 File Offset: 0x001A4C76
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

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06003EE1 RID: 16097 RVA: 0x001A607F File Offset: 0x001A4C7F
		// (set) Token: 0x06003EE2 RID: 16098 RVA: 0x001A6087 File Offset: 0x001A4C87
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

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06003EE3 RID: 16099 RVA: 0x001A6097 File Offset: 0x001A4C97
		internal bool IsNullableSpecified
		{
			get
			{
				return this._nullableSpecified;
			}
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x001A609F File Offset: 0x001A4C9F
		internal bool GetIsNullableSpecified()
		{
			return this.IsNullableSpecified;
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06003EE5 RID: 16101 RVA: 0x001A60A7 File Offset: 0x001A4CA7
		// (set) Token: 0x06003EE6 RID: 16102 RVA: 0x001A60AF File Offset: 0x001A4CAF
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

		// Token: 0x04002241 RID: 8769
		private string _elementName;

		// Token: 0x04002242 RID: 8770
		private Type _type;

		// Token: 0x04002243 RID: 8771
		private string _ns;

		// Token: 0x04002244 RID: 8772
		private string _dataType;

		// Token: 0x04002245 RID: 8773
		private bool _nullable;

		// Token: 0x04002246 RID: 8774
		private bool _nullableSpecified;

		// Token: 0x04002247 RID: 8775
		private XmlSchemaForm _form;

		// Token: 0x04002248 RID: 8776
		private int _nestingLevel;
	}
}
