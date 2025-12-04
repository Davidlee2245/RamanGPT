using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000263 RID: 611
	internal sealed class XmlNameEx : XmlName
	{
		// Token: 0x06001AA7 RID: 6823 RVA: 0x000EEBC8 File Offset: 0x000ED7C8
		internal XmlNameEx(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo) : base(prefix, localName, ns, hashCode, ownerDoc, next)
		{
			this.SetValidity(schemaInfo.Validity);
			this.SetIsDefault(schemaInfo.IsDefault);
			this.SetIsNil(schemaInfo.IsNil);
			this._memberType = schemaInfo.MemberType;
			this._schemaType = schemaInfo.SchemaType;
			this._decl = ((schemaInfo.SchemaElement != null) ? schemaInfo.SchemaElement : schemaInfo.SchemaAttribute);
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x000EEC44 File Offset: 0x000ED844
		public override XmlSchemaValidity Validity
		{
			get
			{
				if (!this.ownerDoc.CanReportValidity)
				{
					return XmlSchemaValidity.NotKnown;
				}
				return (XmlSchemaValidity)(this._flags & 3);
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x000EEC5D File Offset: 0x000ED85D
		public override bool IsDefault
		{
			get
			{
				return (this._flags & 4) > 0;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x000EEC6A File Offset: 0x000ED86A
		public override bool IsNil
		{
			get
			{
				return (this._flags & 8) > 0;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x000EEC77 File Offset: 0x000ED877
		public override XmlSchemaSimpleType MemberType
		{
			get
			{
				return this._memberType;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x000EEC7F File Offset: 0x000ED87F
		public override XmlSchemaType SchemaType
		{
			get
			{
				return this._schemaType;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x000EEC87 File Offset: 0x000ED887
		public override XmlSchemaElement SchemaElement
		{
			get
			{
				return this._decl as XmlSchemaElement;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x000EEC94 File Offset: 0x000ED894
		public override XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this._decl as XmlSchemaAttribute;
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000EECA1 File Offset: 0x000ED8A1
		public void SetValidity(XmlSchemaValidity value)
		{
			this._flags = (byte)(((int)this._flags & -4) | (int)((byte)value));
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000EECB6 File Offset: 0x000ED8B6
		public void SetIsDefault(bool value)
		{
			if (value)
			{
				this._flags |= 4;
				return;
			}
			this._flags = (byte)((int)this._flags & -5);
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000EECDB File Offset: 0x000ED8DB
		public void SetIsNil(bool value)
		{
			if (value)
			{
				this._flags |= 8;
				return;
			}
			this._flags = (byte)((int)this._flags & -9);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000EED00 File Offset: 0x000ED900
		public override bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return schemaInfo != null && schemaInfo.Validity == (XmlSchemaValidity)(this._flags & 3) && schemaInfo.IsDefault == (this._flags & 4) > 0 && schemaInfo.IsNil == (this._flags & 8) > 0 && schemaInfo.MemberType == this._memberType && schemaInfo.SchemaType == this._schemaType && schemaInfo.SchemaElement == this._decl as XmlSchemaElement && schemaInfo.SchemaAttribute == this._decl as XmlSchemaAttribute;
		}

		// Token: 0x04000DBF RID: 3519
		private byte _flags;

		// Token: 0x04000DC0 RID: 3520
		private readonly XmlSchemaSimpleType _memberType;

		// Token: 0x04000DC1 RID: 3521
		private readonly XmlSchemaType _schemaType;

		// Token: 0x04000DC2 RID: 3522
		private readonly object _decl;
	}
}
