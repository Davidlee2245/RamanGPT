using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000510 RID: 1296
	internal class XmlILQueryEventArgs : XsltMessageEncounteredEventArgs
	{
		// Token: 0x060032C6 RID: 12998 RVA: 0x00171630 File Offset: 0x00170230
		public XmlILQueryEventArgs(string message)
		{
			this._message = message;
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x060032C7 RID: 12999 RVA: 0x0017163F File Offset: 0x0017023F
		public override string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x04001CCE RID: 7374
		private readonly string _message;
	}
}
