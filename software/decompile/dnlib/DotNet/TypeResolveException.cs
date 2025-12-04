using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class TypeResolveException : ResolveException
	{
		// Token: 0x06000E2D RID: 3629 RVA: 0x00023852 File Offset: 0x00021A52
		public TypeResolveException()
		{
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0002385A File Offset: 0x00021A5A
		public TypeResolveException(string message) : base(message)
		{
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00023863 File Offset: 0x00021A63
		public TypeResolveException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0002386D File Offset: 0x00021A6D
		protected TypeResolveException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
