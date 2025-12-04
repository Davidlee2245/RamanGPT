using System;
using System.Runtime.Serialization;
using MS.Internal.Xaml.Parser;

namespace System.Xaml
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class XamlParseException : XamlException
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00020880 File Offset: 0x0001F680
		internal XamlParseException(MeScanner meScanner, string message) : base(message, null, meScanner.LineNumber, meScanner.LinePosition)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00020896 File Offset: 0x0001F696
		internal XamlParseException(XamlScanner xamlScanner, string message) : base(message, null, xamlScanner.LineNumber, xamlScanner.LinePosition)
		{
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000208AC File Offset: 0x0001F6AC
		internal XamlParseException(int lineNumber, int linePosition, string message) : base(message, null, lineNumber, linePosition)
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000208B8 File Offset: 0x0001F6B8
		public XamlParseException()
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000208C0 File Offset: 0x0001F6C0
		public XamlParseException(string message) : base(message)
		{
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000208C9 File Offset: 0x0001F6C9
		public XamlParseException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000208D3 File Offset: 0x0001F6D3
		protected XamlParseException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
