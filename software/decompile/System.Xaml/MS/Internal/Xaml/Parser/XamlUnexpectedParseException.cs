using System;
using System.Runtime.Serialization;
using System.Xaml;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D0 RID: 208
	[Serializable]
	internal class XamlUnexpectedParseException : XamlParseException
	{
		// Token: 0x0600091A RID: 2330 RVA: 0x00039074 File Offset: 0x00037E74
		public XamlUnexpectedParseException()
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0003907C File Offset: 0x00037E7C
		public XamlUnexpectedParseException(string message) : base(message)
		{
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00039085 File Offset: 0x00037E85
		public XamlUnexpectedParseException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0003908F File Offset: 0x00037E8F
		public XamlUnexpectedParseException(XamlScanner xamlScanner, ScannerNodeType nodetype, string parseRule) : base(xamlScanner, SR.Get("UnexpectedNodeType", new object[]
		{
			nodetype.ToString(),
			parseRule
		}))
		{
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x000390BC File Offset: 0x00037EBC
		protected XamlUnexpectedParseException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
