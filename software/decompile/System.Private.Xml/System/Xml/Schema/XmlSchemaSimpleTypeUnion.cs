using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003AA RID: 938
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaSimpleTypeUnion : XmlSchemaSimpleTypeContent
	{
		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x0600257E RID: 9598 RVA: 0x00129EE9 File Offset: 0x00128AE9
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaObjectCollection BaseTypes
		{
			get
			{
				return this._baseTypes;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x00129EF1 File Offset: 0x00128AF1
		// (set) Token: 0x06002580 RID: 9600 RVA: 0x00129EF9 File Offset: 0x00128AF9
		[Nullable(new byte[]
		{
			2,
			1
		})]
		[XmlAttribute("memberTypes")]
		public XmlQualifiedName[] MemberTypes
		{
			[return: Nullable(new byte[]
			{
				2,
				1
			})]
			get
			{
				return this._memberTypes;
			}
			[param: Nullable(new byte[]
			{
				2,
				1
			})]
			set
			{
				this._memberTypes = value;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x00129F02 File Offset: 0x00128B02
		[XmlIgnore]
		[Nullable(new byte[]
		{
			2,
			1
		})]
		public XmlSchemaSimpleType[] BaseMemberTypes
		{
			[return: Nullable(new byte[]
			{
				2,
				1
			})]
			get
			{
				return this._baseMemberTypes;
			}
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x00129F0A File Offset: 0x00128B0A
		internal void SetBaseMemberTypes(XmlSchemaSimpleType[] baseMemberTypes)
		{
			this._baseMemberTypes = baseMemberTypes;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x00129F14 File Offset: 0x00128B14
		internal override XmlSchemaObject Clone()
		{
			if (this._memberTypes != null && this._memberTypes.Length != 0)
			{
				XmlSchemaSimpleTypeUnion xmlSchemaSimpleTypeUnion = (XmlSchemaSimpleTypeUnion)base.MemberwiseClone();
				XmlQualifiedName[] array = new XmlQualifiedName[this._memberTypes.Length];
				for (int i = 0; i < this._memberTypes.Length; i++)
				{
					array[i] = this._memberTypes[i].Clone();
				}
				xmlSchemaSimpleTypeUnion.MemberTypes = array;
				return xmlSchemaSimpleTypeUnion;
			}
			return this;
		}

		// Token: 0x04001461 RID: 5217
		private readonly XmlSchemaObjectCollection _baseTypes = new XmlSchemaObjectCollection();

		// Token: 0x04001462 RID: 5218
		private XmlQualifiedName[] _memberTypes;

		// Token: 0x04001463 RID: 5219
		private XmlSchemaSimpleType[] _baseMemberTypes;
	}
}
