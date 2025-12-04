using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000627 RID: 1575
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.ReturnValue)]
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlRootAttribute : Attribute
	{
		// Token: 0x06003FF2 RID: 16370 RVA: 0x001AC1EC File Offset: 0x001AADEC
		public XmlRootAttribute()
		{
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x001AC1FB File Offset: 0x001AADFB
		public XmlRootAttribute(string elementName)
		{
			this._elementName = elementName;
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06003FF4 RID: 16372 RVA: 0x001AC211 File Offset: 0x001AAE11
		// (set) Token: 0x06003FF5 RID: 16373 RVA: 0x001AC227 File Offset: 0x001AAE27
		public string ElementName
		{
			get
			{
				if (this._elementName != null)
				{
					return this._elementName;
				}
				return string.Empty;
			}
			set
			{
				this._elementName = value;
			}
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06003FF6 RID: 16374 RVA: 0x001AC230 File Offset: 0x001AAE30
		// (set) Token: 0x06003FF7 RID: 16375 RVA: 0x001AC238 File Offset: 0x001AAE38
		[Nullable(2)]
		public string Namespace
		{
			[NullableContext(2)]
			get
			{
				return this._ns;
			}
			[NullableContext(2)]
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06003FF8 RID: 16376 RVA: 0x001AC241 File Offset: 0x001AAE41
		// (set) Token: 0x06003FF9 RID: 16377 RVA: 0x001AC257 File Offset: 0x001AAE57
		public string DataType
		{
			get
			{
				if (this._dataType != null)
				{
					return this._dataType;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._dataType = value;
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06003FFA RID: 16378 RVA: 0x001AC260 File Offset: 0x001AAE60
		// (set) Token: 0x06003FFB RID: 16379 RVA: 0x001AC268 File Offset: 0x001AAE68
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

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06003FFC RID: 16380 RVA: 0x001AC278 File Offset: 0x001AAE78
		internal bool IsNullableSpecified
		{
			get
			{
				return this._nullableSpecified;
			}
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x001AC280 File Offset: 0x001AAE80
		internal bool GetIsNullableSpecified()
		{
			return this.IsNullableSpecified;
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06003FFE RID: 16382 RVA: 0x001AC288 File Offset: 0x001AAE88
		internal string Key
		{
			get
			{
				return string.Concat(new string[]
				{
					(this._ns == null) ? string.Empty : this._ns,
					":",
					this.ElementName,
					":",
					this._nullable.ToString()
				});
			}
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x001AC2DF File Offset: 0x001AAEDF
		internal string GetKey()
		{
			return this.Key;
		}

		// Token: 0x040022A9 RID: 8873
		private string _elementName;

		// Token: 0x040022AA RID: 8874
		private string _ns;

		// Token: 0x040022AB RID: 8875
		private string _dataType;

		// Token: 0x040022AC RID: 8876
		private bool _nullable = true;

		// Token: 0x040022AD RID: 8877
		private bool _nullableSpecified;
	}
}
