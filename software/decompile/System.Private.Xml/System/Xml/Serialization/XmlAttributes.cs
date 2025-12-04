using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000614 RID: 1556
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlAttributes
	{
		// Token: 0x06003F03 RID: 16131 RVA: 0x001A6226 File Offset: 0x001A4E26
		public XmlAttributes()
		{
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06003F04 RID: 16132 RVA: 0x001A6250 File Offset: 0x001A4E50
		internal XmlAttributeFlags XmlFlags
		{
			get
			{
				XmlAttributeFlags xmlAttributeFlags = (XmlAttributeFlags)0;
				if (this._xmlElements.Count > 0)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Elements;
				}
				if (this._xmlArrayItems.Count > 0)
				{
					xmlAttributeFlags |= XmlAttributeFlags.ArrayItems;
				}
				if (this._xmlAnyElements.Count > 0)
				{
					xmlAttributeFlags |= XmlAttributeFlags.AnyElements;
				}
				if (this._xmlArray != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Array;
				}
				if (this._xmlAttribute != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Attribute;
				}
				if (this._xmlText != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Text;
				}
				if (this._xmlEnum != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Enum;
				}
				if (this._xmlRoot != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Root;
				}
				if (this._xmlType != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.Type;
				}
				if (this._xmlAnyAttribute != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.AnyAttribute;
				}
				if (this._xmlChoiceIdentifier != null)
				{
					xmlAttributeFlags |= XmlAttributeFlags.ChoiceIdentifier;
				}
				if (this._xmlns)
				{
					xmlAttributeFlags |= XmlAttributeFlags.XmlnsDeclarations;
				}
				return xmlAttributeFlags;
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06003F05 RID: 16133 RVA: 0x001A631C File Offset: 0x001A4F1C
		[Nullable(1)]
		private static Type IgnoreAttribute
		{
			get
			{
				if (XmlAttributes.s_ignoreAttributeType == null)
				{
					XmlAttributes.s_ignoreAttributeType = typeof(object).Assembly.GetType("System.XmlIgnoreMemberAttribute");
					if (XmlAttributes.s_ignoreAttributeType == null)
					{
						XmlAttributes.s_ignoreAttributeType = typeof(XmlIgnoreAttribute);
					}
				}
				return XmlAttributes.s_ignoreAttributeType;
			}
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x001A6380 File Offset: 0x001A4F80
		[NullableContext(1)]
		public XmlAttributes(ICustomAttributeProvider provider)
		{
			object[] customAttributes = provider.GetCustomAttributes(false);
			XmlAnyElementAttribute xmlAnyElementAttribute = null;
			for (int i = 0; i < customAttributes.Length; i++)
			{
				if (customAttributes[i] is XmlIgnoreAttribute || customAttributes[i] is ObsoleteAttribute || customAttributes[i].GetType() == XmlAttributes.IgnoreAttribute)
				{
					this._xmlIgnore = true;
					break;
				}
				if (customAttributes[i] is XmlElementAttribute)
				{
					this._xmlElements.Add((XmlElementAttribute)customAttributes[i]);
				}
				else if (customAttributes[i] is XmlArrayItemAttribute)
				{
					this._xmlArrayItems.Add((XmlArrayItemAttribute)customAttributes[i]);
				}
				else if (customAttributes[i] is XmlAnyElementAttribute)
				{
					XmlAnyElementAttribute xmlAnyElementAttribute2 = (XmlAnyElementAttribute)customAttributes[i];
					if ((xmlAnyElementAttribute2.Name == null || xmlAnyElementAttribute2.Name.Length == 0) && xmlAnyElementAttribute2.GetNamespaceSpecified() && xmlAnyElementAttribute2.Namespace == null)
					{
						xmlAnyElementAttribute = xmlAnyElementAttribute2;
					}
					else
					{
						this._xmlAnyElements.Add((XmlAnyElementAttribute)customAttributes[i]);
					}
				}
				else if (customAttributes[i] is DefaultValueAttribute)
				{
					this._xmlDefaultValue = ((DefaultValueAttribute)customAttributes[i]).Value;
				}
				else if (customAttributes[i] is XmlAttributeAttribute)
				{
					this._xmlAttribute = (XmlAttributeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlArrayAttribute)
				{
					this._xmlArray = (XmlArrayAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlTextAttribute)
				{
					this._xmlText = (XmlTextAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlEnumAttribute)
				{
					this._xmlEnum = (XmlEnumAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlRootAttribute)
				{
					this._xmlRoot = (XmlRootAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlTypeAttribute)
				{
					this._xmlType = (XmlTypeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlAnyAttributeAttribute)
				{
					this._xmlAnyAttribute = (XmlAnyAttributeAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlChoiceIdentifierAttribute)
				{
					this._xmlChoiceIdentifier = (XmlChoiceIdentifierAttribute)customAttributes[i];
				}
				else if (customAttributes[i] is XmlNamespaceDeclarationsAttribute)
				{
					this._xmlns = true;
				}
			}
			if (this._xmlIgnore)
			{
				this._xmlElements.Clear();
				this._xmlArrayItems.Clear();
				this._xmlAnyElements.Clear();
				this._xmlDefaultValue = null;
				this._xmlAttribute = null;
				this._xmlArray = null;
				this._xmlText = null;
				this._xmlEnum = null;
				this._xmlType = null;
				this._xmlAnyAttribute = null;
				this._xmlChoiceIdentifier = null;
				this._xmlns = false;
				return;
			}
			if (xmlAnyElementAttribute != null)
			{
				this._xmlAnyElements.Add(xmlAnyElementAttribute);
			}
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x001A662C File Offset: 0x001A522C
		internal static object GetAttr(MemberInfo memberInfo, Type attrType)
		{
			object[] customAttributes = memberInfo.GetCustomAttributes(attrType, false);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			return customAttributes[0];
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06003F08 RID: 16136 RVA: 0x001A664B File Offset: 0x001A524B
		[Nullable(1)]
		public XmlElementAttributes XmlElements
		{
			[NullableContext(1)]
			get
			{
				return this._xmlElements;
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x001A6653 File Offset: 0x001A5253
		// (set) Token: 0x06003F0A RID: 16138 RVA: 0x001A665B File Offset: 0x001A525B
		public XmlAttributeAttribute XmlAttribute
		{
			get
			{
				return this._xmlAttribute;
			}
			set
			{
				this._xmlAttribute = value;
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x001A6664 File Offset: 0x001A5264
		// (set) Token: 0x06003F0C RID: 16140 RVA: 0x001A666C File Offset: 0x001A526C
		public XmlEnumAttribute XmlEnum
		{
			get
			{
				return this._xmlEnum;
			}
			set
			{
				this._xmlEnum = value;
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x001A6675 File Offset: 0x001A5275
		// (set) Token: 0x06003F0E RID: 16142 RVA: 0x001A667D File Offset: 0x001A527D
		public XmlTextAttribute XmlText
		{
			get
			{
				return this._xmlText;
			}
			set
			{
				this._xmlText = value;
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x001A6686 File Offset: 0x001A5286
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x001A668E File Offset: 0x001A528E
		public XmlArrayAttribute XmlArray
		{
			get
			{
				return this._xmlArray;
			}
			set
			{
				this._xmlArray = value;
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x001A6697 File Offset: 0x001A5297
		[Nullable(1)]
		public XmlArrayItemAttributes XmlArrayItems
		{
			[NullableContext(1)]
			get
			{
				return this._xmlArrayItems;
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06003F12 RID: 16146 RVA: 0x001A669F File Offset: 0x001A529F
		// (set) Token: 0x06003F13 RID: 16147 RVA: 0x001A66A7 File Offset: 0x001A52A7
		public object XmlDefaultValue
		{
			get
			{
				return this._xmlDefaultValue;
			}
			set
			{
				this._xmlDefaultValue = value;
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06003F14 RID: 16148 RVA: 0x001A66B0 File Offset: 0x001A52B0
		// (set) Token: 0x06003F15 RID: 16149 RVA: 0x001A66B8 File Offset: 0x001A52B8
		public bool XmlIgnore
		{
			get
			{
				return this._xmlIgnore;
			}
			set
			{
				this._xmlIgnore = value;
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x001A66C1 File Offset: 0x001A52C1
		// (set) Token: 0x06003F17 RID: 16151 RVA: 0x001A66C9 File Offset: 0x001A52C9
		public XmlTypeAttribute XmlType
		{
			get
			{
				return this._xmlType;
			}
			set
			{
				this._xmlType = value;
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x001A66D2 File Offset: 0x001A52D2
		// (set) Token: 0x06003F19 RID: 16153 RVA: 0x001A66DA File Offset: 0x001A52DA
		public XmlRootAttribute XmlRoot
		{
			get
			{
				return this._xmlRoot;
			}
			set
			{
				this._xmlRoot = value;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06003F1A RID: 16154 RVA: 0x001A66E3 File Offset: 0x001A52E3
		[Nullable(1)]
		public XmlAnyElementAttributes XmlAnyElements
		{
			[NullableContext(1)]
			get
			{
				return this._xmlAnyElements;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x001A66EB File Offset: 0x001A52EB
		// (set) Token: 0x06003F1C RID: 16156 RVA: 0x001A66F3 File Offset: 0x001A52F3
		public XmlAnyAttributeAttribute XmlAnyAttribute
		{
			get
			{
				return this._xmlAnyAttribute;
			}
			set
			{
				this._xmlAnyAttribute = value;
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06003F1D RID: 16157 RVA: 0x001A66FC File Offset: 0x001A52FC
		public XmlChoiceIdentifierAttribute XmlChoiceIdentifier
		{
			get
			{
				return this._xmlChoiceIdentifier;
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06003F1E RID: 16158 RVA: 0x001A6704 File Offset: 0x001A5304
		// (set) Token: 0x06003F1F RID: 16159 RVA: 0x001A670C File Offset: 0x001A530C
		public bool Xmlns
		{
			get
			{
				return this._xmlns;
			}
			set
			{
				this._xmlns = value;
			}
		}

		// Token: 0x0400225C RID: 8796
		private readonly XmlElementAttributes _xmlElements = new XmlElementAttributes();

		// Token: 0x0400225D RID: 8797
		private readonly XmlArrayItemAttributes _xmlArrayItems = new XmlArrayItemAttributes();

		// Token: 0x0400225E RID: 8798
		private readonly XmlAnyElementAttributes _xmlAnyElements = new XmlAnyElementAttributes();

		// Token: 0x0400225F RID: 8799
		private XmlArrayAttribute _xmlArray;

		// Token: 0x04002260 RID: 8800
		private XmlAttributeAttribute _xmlAttribute;

		// Token: 0x04002261 RID: 8801
		private XmlTextAttribute _xmlText;

		// Token: 0x04002262 RID: 8802
		private XmlEnumAttribute _xmlEnum;

		// Token: 0x04002263 RID: 8803
		private bool _xmlIgnore;

		// Token: 0x04002264 RID: 8804
		private bool _xmlns;

		// Token: 0x04002265 RID: 8805
		private object _xmlDefaultValue;

		// Token: 0x04002266 RID: 8806
		private XmlRootAttribute _xmlRoot;

		// Token: 0x04002267 RID: 8807
		private XmlTypeAttribute _xmlType;

		// Token: 0x04002268 RID: 8808
		private XmlAnyAttributeAttribute _xmlAnyAttribute;

		// Token: 0x04002269 RID: 8809
		private readonly XmlChoiceIdentifierAttribute _xmlChoiceIdentifier;

		// Token: 0x0400226A RID: 8810
		private static volatile Type s_ignoreAttributeType;
	}
}
