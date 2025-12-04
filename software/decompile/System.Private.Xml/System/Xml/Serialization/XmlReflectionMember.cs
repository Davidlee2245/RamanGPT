using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000626 RID: 1574
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlReflectionMember
	{
		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06003FE5 RID: 16357 RVA: 0x001AC15A File Offset: 0x001AAD5A
		// (set) Token: 0x06003FE6 RID: 16358 RVA: 0x001AC162 File Offset: 0x001AAD62
		[Nullable(2)]
		public Type MemberType
		{
			[NullableContext(2)]
			get
			{
				return this._type;
			}
			[NullableContext(2)]
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06003FE7 RID: 16359 RVA: 0x001AC16B File Offset: 0x001AAD6B
		// (set) Token: 0x06003FE8 RID: 16360 RVA: 0x001AC173 File Offset: 0x001AAD73
		public XmlAttributes XmlAttributes
		{
			get
			{
				return this._xmlAttributes;
			}
			set
			{
				this._xmlAttributes = value;
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06003FE9 RID: 16361 RVA: 0x001AC17C File Offset: 0x001AAD7C
		// (set) Token: 0x06003FEA RID: 16362 RVA: 0x001AC184 File Offset: 0x001AAD84
		public SoapAttributes SoapAttributes
		{
			get
			{
				return this._soapAttributes;
			}
			set
			{
				this._soapAttributes = value;
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06003FEB RID: 16363 RVA: 0x001AC18D File Offset: 0x001AAD8D
		// (set) Token: 0x06003FEC RID: 16364 RVA: 0x001AC1A3 File Offset: 0x001AADA3
		public string MemberName
		{
			get
			{
				if (this._memberName != null)
				{
					return this._memberName;
				}
				return string.Empty;
			}
			set
			{
				this._memberName = value;
			}
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06003FED RID: 16365 RVA: 0x001AC1AC File Offset: 0x001AADAC
		// (set) Token: 0x06003FEE RID: 16366 RVA: 0x001AC1B4 File Offset: 0x001AADB4
		public bool IsReturnValue
		{
			get
			{
				return this._isReturnValue;
			}
			set
			{
				this._isReturnValue = value;
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06003FEF RID: 16367 RVA: 0x001AC1BD File Offset: 0x001AADBD
		// (set) Token: 0x06003FF0 RID: 16368 RVA: 0x001AC1C5 File Offset: 0x001AADC5
		public bool OverrideIsNullable
		{
			get
			{
				return this._overrideIsNullable;
			}
			set
			{
				this._overrideIsNullable = value;
			}
		}

		// Token: 0x040022A3 RID: 8867
		private string _memberName;

		// Token: 0x040022A4 RID: 8868
		private Type _type;

		// Token: 0x040022A5 RID: 8869
		private XmlAttributes _xmlAttributes = new XmlAttributes();

		// Token: 0x040022A6 RID: 8870
		private SoapAttributes _soapAttributes = new SoapAttributes();

		// Token: 0x040022A7 RID: 8871
		private bool _isReturnValue;

		// Token: 0x040022A8 RID: 8872
		private bool _overrideIsNullable;
	}
}
