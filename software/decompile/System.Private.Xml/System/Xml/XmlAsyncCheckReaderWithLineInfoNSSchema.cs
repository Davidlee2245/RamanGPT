using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200013D RID: 317
	internal class XmlAsyncCheckReaderWithLineInfoNSSchema : XmlAsyncCheckReaderWithLineInfoNS, IXmlSchemaInfo
	{
		// Token: 0x06000E1D RID: 3613 RVA: 0x000A336D File Offset: 0x000A1F6D
		public XmlAsyncCheckReaderWithLineInfoNSSchema(XmlReader reader) : base(reader)
		{
			this._readerAsIXmlSchemaInfo = (IXmlSchemaInfo)reader;
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x000A3382 File Offset: 0x000A1F82
		XmlSchemaValidity IXmlSchemaInfo.Validity
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.Validity;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x000A338F File Offset: 0x000A1F8F
		bool IXmlSchemaInfo.IsDefault
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.IsDefault;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000A339C File Offset: 0x000A1F9C
		bool IXmlSchemaInfo.IsNil
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.IsNil;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x000A33A9 File Offset: 0x000A1FA9
		XmlSchemaSimpleType IXmlSchemaInfo.MemberType
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.MemberType;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x000A33B6 File Offset: 0x000A1FB6
		XmlSchemaType IXmlSchemaInfo.SchemaType
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.SchemaType;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x000A33C3 File Offset: 0x000A1FC3
		XmlSchemaElement IXmlSchemaInfo.SchemaElement
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.SchemaElement;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x000A33D0 File Offset: 0x000A1FD0
		XmlSchemaAttribute IXmlSchemaInfo.SchemaAttribute
		{
			get
			{
				return this._readerAsIXmlSchemaInfo.SchemaAttribute;
			}
		}

		// Token: 0x040005D0 RID: 1488
		private readonly IXmlSchemaInfo _readerAsIXmlSchemaInfo;
	}
}
