using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x02000128 RID: 296
	[Serializable]
	public class InvalidKeyException : Exception
	{
		// Token: 0x06000FDB RID: 4059 RVA: 0x0002B112 File Offset: 0x00029312
		public InvalidKeyException()
		{
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0002B11A File Offset: 0x0002931A
		public InvalidKeyException(string message) : base(message)
		{
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0002B123 File Offset: 0x00029323
		public InvalidKeyException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0002B12D File Offset: 0x0002932D
		protected InvalidKeyException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
