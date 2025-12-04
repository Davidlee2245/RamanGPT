using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class XamlXmlWriterException : XamlException
	{
		// Token: 0x06000224 RID: 548 RVA: 0x000208B8 File Offset: 0x0001F6B8
		public XamlXmlWriterException()
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000208C0 File Offset: 0x0001F6C0
		public XamlXmlWriterException(string message) : base(message)
		{
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000208C9 File Offset: 0x0001F6C9
		public XamlXmlWriterException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000208D3 File Offset: 0x0001F6D3
		protected XamlXmlWriterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
