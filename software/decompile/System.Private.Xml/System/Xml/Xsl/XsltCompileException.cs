using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml.Xsl
{
	// Token: 0x020003E2 RID: 994
	[NullableContext(1)]
	[Nullable(0)]
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class XsltCompileException : XsltException
	{
		// Token: 0x060028FB RID: 10491 RVA: 0x001402A5 File Offset: 0x0013EEA5
		protected XsltCompileException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x001402AF File Offset: 0x0013EEAF
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x001402B9 File Offset: 0x0013EEB9
		public XsltCompileException()
		{
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x001402C1 File Offset: 0x0013EEC1
		public XsltCompileException(string message) : base(message)
		{
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x001402CA File Offset: 0x0013EECA
		public XsltCompileException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x001402D4 File Offset: 0x0013EED4
		public XsltCompileException(Exception inner, string sourceUri, int lineNumber, int linePosition) : base((lineNumber != 0) ? SR.Xslt_CompileError : SR.Xslt_CompileError2, new string[]
		{
			sourceUri,
			lineNumber.ToString(CultureInfo.InvariantCulture),
			linePosition.ToString(CultureInfo.InvariantCulture)
		}, sourceUri, lineNumber, linePosition, inner)
		{
		}
	}
}
