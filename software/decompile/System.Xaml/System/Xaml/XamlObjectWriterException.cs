using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class XamlObjectWriterException : XamlException
	{
		// Token: 0x0600020A RID: 522 RVA: 0x000208B8 File Offset: 0x0001F6B8
		public XamlObjectWriterException()
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000208C0 File Offset: 0x0001F6C0
		public XamlObjectWriterException(string message) : base(message)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000208C9 File Offset: 0x0001F6C9
		public XamlObjectWriterException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000208D3 File Offset: 0x0001F6D3
		protected XamlObjectWriterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
