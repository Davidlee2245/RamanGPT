using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class XamlObjectReaderException : XamlException
	{
		// Token: 0x06000220 RID: 544 RVA: 0x000208B8 File Offset: 0x0001F6B8
		public XamlObjectReaderException()
		{
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000208C0 File Offset: 0x0001F6C0
		public XamlObjectReaderException(string message) : base(message)
		{
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000208C9 File Offset: 0x0001F6C9
		public XamlObjectReaderException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000223 RID: 547 RVA: 0x000208D3 File Offset: 0x0001F6D3
		protected XamlObjectReaderException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
