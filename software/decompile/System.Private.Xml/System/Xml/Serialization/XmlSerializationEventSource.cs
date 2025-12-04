using System;
using System.Diagnostics.Tracing;

namespace System.Xml.Serialization
{
	// Token: 0x0200058E RID: 1422
	[EventSource(Name = "System.Xml.Serialzation.XmlSerialization", LocalizationResources = "FxResources.System.Private.Xml.SR")]
	internal class XmlSerializationEventSource : EventSource
	{
		// Token: 0x06003ADE RID: 15070 RVA: 0x00192C18 File Offset: 0x00191818
		[Event(1, Level = EventLevel.Informational)]
		internal void XmlSerializerExpired(string serializerName, string type)
		{
			base.WriteEvent(1, serializerName, type);
		}

		// Token: 0x04002099 RID: 8345
		internal static XmlSerializationEventSource Log = new XmlSerializationEventSource();
	}
}
