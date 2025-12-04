using System;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005A6 RID: 1446
	[NullableContext(1)]
	public interface IXmlSerializable
	{
		// Token: 0x06003BCC RID: 15308
		[NullableContext(2)]
		XmlSchema GetSchema();

		// Token: 0x06003BCD RID: 15309
		void ReadXml(XmlReader reader);

		// Token: 0x06003BCE RID: 15310
		void WriteXml(XmlWriter writer);
	}
}
