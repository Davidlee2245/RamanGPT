using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x0200032C RID: 812
	[NullableContext(2)]
	public interface IXmlSchemaInfo
	{
		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002067 RID: 8295
		XmlSchemaValidity Validity { get; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002068 RID: 8296
		bool IsDefault { get; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002069 RID: 8297
		bool IsNil { get; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600206A RID: 8298
		XmlSchemaSimpleType MemberType { get; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x0600206B RID: 8299
		XmlSchemaType SchemaType { get; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600206C RID: 8300
		XmlSchemaElement SchemaElement { get; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600206D RID: 8301
		XmlSchemaAttribute SchemaAttribute { get; }
	}
}
