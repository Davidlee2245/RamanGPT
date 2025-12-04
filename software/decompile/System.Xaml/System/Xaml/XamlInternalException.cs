using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class XamlInternalException : XamlException
	{
		// Token: 0x06000218 RID: 536 RVA: 0x000209F9 File Offset: 0x0001F7F9
		public XamlInternalException() : base("Internal XAML system error: ")
		{
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00020A06 File Offset: 0x0001F806
		public XamlInternalException(string message) : base("Internal XAML system error: " + message, null)
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00020A1A File Offset: 0x0001F81A
		public XamlInternalException(string message, Exception innerException) : base("Internal XAML system error: " + message, innerException)
		{
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000208D3 File Offset: 0x0001F6D3
		protected XamlInternalException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x04000206 RID: 518
		private const string MessagePrefix = "Internal XAML system error: ";
	}
}
