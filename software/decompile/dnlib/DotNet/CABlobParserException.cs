using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class CABlobParserException : Exception
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x0000D2AF File Offset: 0x0000B4AF
		public CABlobParserException()
		{
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0000D2B7 File Offset: 0x0000B4B7
		public CABlobParserException(string message) : base(message)
		{
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
		public CABlobParserException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0000D2CA File Offset: 0x0000B4CA
		protected CABlobParserException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
