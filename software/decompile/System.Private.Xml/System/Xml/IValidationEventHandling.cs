using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200011F RID: 287
	internal interface IValidationEventHandling
	{
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000D0D RID: 3341
		object EventHandler { get; }

		// Token: 0x06000D0E RID: 3342
		void SendEvent(Exception exception, XmlSeverityType severity);
	}
}
