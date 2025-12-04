using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000347 RID: 839
	[NullableContext(1)]
	[Nullable(0)]
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x060021ED RID: 8685 RVA: 0x0011FF55 File Offset: 0x0011EB55
		internal ValidationEventArgs(XmlSchemaException ex)
		{
			this._ex = ex;
			this._severity = XmlSeverityType.Error;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0011FF6B File Offset: 0x0011EB6B
		internal ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity)
		{
			this._ex = ex;
			this._severity = severity;
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x0011FF81 File Offset: 0x0011EB81
		public XmlSeverityType Severity
		{
			get
			{
				return this._severity;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x0011FF89 File Offset: 0x0011EB89
		public XmlSchemaException Exception
		{
			get
			{
				return this._ex;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x0011FF91 File Offset: 0x0011EB91
		public string Message
		{
			get
			{
				return this._ex.Message;
			}
		}

		// Token: 0x040012B8 RID: 4792
		private readonly XmlSchemaException _ex;

		// Token: 0x040012B9 RID: 4793
		private readonly XmlSeverityType _severity;
	}
}
