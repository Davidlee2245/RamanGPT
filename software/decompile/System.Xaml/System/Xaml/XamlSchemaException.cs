using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class XamlSchemaException : XamlException
	{
		// Token: 0x0600021C RID: 540 RVA: 0x000208B8 File Offset: 0x0001F6B8
		public XamlSchemaException()
		{
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00020A2E File Offset: 0x0001F82E
		public XamlSchemaException(string message) : base(message, null)
		{
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000208C9 File Offset: 0x0001F6C9
		public XamlSchemaException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000208D3 File Offset: 0x0001F6D3
		protected XamlSchemaException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
