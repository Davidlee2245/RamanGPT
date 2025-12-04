using System;
using System.Xml.Schema;

namespace System.Xml.XPath
{
	// Token: 0x02000583 RID: 1411
	internal class XPathNavigatorReaderWithSI : XPathNavigatorReader, IXmlSchemaInfo
	{
		// Token: 0x06003A88 RID: 14984 RVA: 0x00192305 File Offset: 0x00190F05
		internal XPathNavigatorReaderWithSI(XPathNavigator navToRead, IXmlLineInfo xli, IXmlSchemaInfo xsi) : base(navToRead, xli, xsi)
		{
			this.schemaInfo = xsi;
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06003A89 RID: 14985 RVA: 0x00192317 File Offset: 0x00190F17
		public virtual XmlSchemaValidity Validity
		{
			get
			{
				if (!base.IsReading)
				{
					return XmlSchemaValidity.NotKnown;
				}
				return this.schemaInfo.Validity;
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003A8A RID: 14986 RVA: 0x0019232E File Offset: 0x00190F2E
		public override bool IsDefault
		{
			get
			{
				return base.IsReading && this.schemaInfo.IsDefault;
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003A8B RID: 14987 RVA: 0x00192345 File Offset: 0x00190F45
		public virtual bool IsNil
		{
			get
			{
				return base.IsReading && this.schemaInfo.IsNil;
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003A8C RID: 14988 RVA: 0x0019235C File Offset: 0x00190F5C
		public virtual XmlSchemaSimpleType MemberType
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.MemberType;
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003A8D RID: 14989 RVA: 0x00192373 File Offset: 0x00190F73
		public virtual XmlSchemaType SchemaType
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.SchemaType;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003A8E RID: 14990 RVA: 0x0019238A File Offset: 0x00190F8A
		public virtual XmlSchemaElement SchemaElement
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.SchemaElement;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06003A8F RID: 14991 RVA: 0x001923A1 File Offset: 0x00190FA1
		public virtual XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.SchemaAttribute;
			}
		}
	}
}
