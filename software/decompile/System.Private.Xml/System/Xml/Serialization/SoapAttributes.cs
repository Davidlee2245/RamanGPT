using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005FD RID: 1533
	[NullableContext(2)]
	[Nullable(0)]
	public class SoapAttributes
	{
		// Token: 0x06003DEB RID: 15851 RVA: 0x000700C8 File Offset: 0x0006ECC8
		public SoapAttributes()
		{
		}

		// Token: 0x06003DEC RID: 15852 RVA: 0x001A1A84 File Offset: 0x001A0684
		[NullableContext(1)]
		public SoapAttributes(ICustomAttributeProvider provider)
		{
			object[] customAttributes = provider.GetCustomAttributes(false);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				if (customAttributes[i] is SoapIgnoreAttribute || customAttributes[i] is ObsoleteAttribute)
				{
					this._soapIgnore = true;
					break;
				}
				if (customAttributes[i] is SoapElementAttribute)
				{
					this._soapElement = (SoapElementAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is SoapAttributeAttribute)
				{
					this._soapAttribute = (SoapAttributeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is SoapTypeAttribute)
				{
					this._soapType = (SoapTypeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is SoapEnumAttribute)
				{
					this._soapEnum = (SoapEnumAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is DefaultValueAttribute)
				{
					this._soapDefaultValue = ((DefaultValueAttribute)customAttributes[i]).Value;
				}
			}
			if (this._soapIgnore)
			{
				this._soapElement = null;
				this._soapAttribute = null;
				this._soapType = null;
				this._soapEnum = null;
				this._soapDefaultValue = null;
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06003DED RID: 15853 RVA: 0x001A1B84 File Offset: 0x001A0784
		internal SoapAttributeFlags SoapFlags
		{
			get
			{
				SoapAttributeFlags soapAttributeFlags = (SoapAttributeFlags)0;
				if (this._soapElement != null)
				{
					soapAttributeFlags |= SoapAttributeFlags.Element;
				}
				if (this._soapAttribute != null)
				{
					soapAttributeFlags |= SoapAttributeFlags.Attribute;
				}
				if (this._soapEnum != null)
				{
					soapAttributeFlags |= SoapAttributeFlags.Enum;
				}
				if (this._soapType != null)
				{
					soapAttributeFlags |= SoapAttributeFlags.Type;
				}
				return soapAttributeFlags;
			}
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x001A1BC4 File Offset: 0x001A07C4
		internal SoapAttributeFlags GetSoapFlags()
		{
			return this.SoapFlags;
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06003DEF RID: 15855 RVA: 0x001A1BCC File Offset: 0x001A07CC
		// (set) Token: 0x06003DF0 RID: 15856 RVA: 0x001A1BD4 File Offset: 0x001A07D4
		public SoapTypeAttribute SoapType
		{
			get
			{
				return this._soapType;
			}
			set
			{
				this._soapType = value;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06003DF1 RID: 15857 RVA: 0x001A1BDD File Offset: 0x001A07DD
		// (set) Token: 0x06003DF2 RID: 15858 RVA: 0x001A1BE5 File Offset: 0x001A07E5
		public SoapEnumAttribute SoapEnum
		{
			get
			{
				return this._soapEnum;
			}
			set
			{
				this._soapEnum = value;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x001A1BEE File Offset: 0x001A07EE
		// (set) Token: 0x06003DF4 RID: 15860 RVA: 0x001A1BF6 File Offset: 0x001A07F6
		public bool SoapIgnore
		{
			get
			{
				return this._soapIgnore;
			}
			set
			{
				this._soapIgnore = value;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06003DF5 RID: 15861 RVA: 0x001A1BFF File Offset: 0x001A07FF
		// (set) Token: 0x06003DF6 RID: 15862 RVA: 0x001A1C07 File Offset: 0x001A0807
		public SoapElementAttribute SoapElement
		{
			get
			{
				return this._soapElement;
			}
			set
			{
				this._soapElement = value;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06003DF7 RID: 15863 RVA: 0x001A1C10 File Offset: 0x001A0810
		// (set) Token: 0x06003DF8 RID: 15864 RVA: 0x001A1C18 File Offset: 0x001A0818
		public SoapAttributeAttribute SoapAttribute
		{
			get
			{
				return this._soapAttribute;
			}
			set
			{
				this._soapAttribute = value;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06003DF9 RID: 15865 RVA: 0x001A1C21 File Offset: 0x001A0821
		// (set) Token: 0x06003DFA RID: 15866 RVA: 0x001A1C29 File Offset: 0x001A0829
		public object SoapDefaultValue
		{
			get
			{
				return this._soapDefaultValue;
			}
			set
			{
				this._soapDefaultValue = value;
			}
		}

		// Token: 0x040021DF RID: 8671
		private bool _soapIgnore;

		// Token: 0x040021E0 RID: 8672
		private SoapTypeAttribute _soapType;

		// Token: 0x040021E1 RID: 8673
		private SoapElementAttribute _soapElement;

		// Token: 0x040021E2 RID: 8674
		private SoapAttributeAttribute _soapAttribute;

		// Token: 0x040021E3 RID: 8675
		private SoapEnumAttribute _soapEnum;

		// Token: 0x040021E4 RID: 8676
		private object _soapDefaultValue;
	}
}
