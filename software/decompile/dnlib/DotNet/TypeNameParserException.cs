using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x02000135 RID: 309
	[Serializable]
	public class TypeNameParserException : Exception
	{
		// Token: 0x0600115C RID: 4444 RVA: 0x0002F3EC File Offset: 0x0002D5EC
		public TypeNameParserException()
		{
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0002F3F4 File Offset: 0x0002D5F4
		public TypeNameParserException(string message) : base(message)
		{
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0002F3FD File Offset: 0x0002D5FD
		public TypeNameParserException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0002F407 File Offset: 0x0002D607
		protected TypeNameParserException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
