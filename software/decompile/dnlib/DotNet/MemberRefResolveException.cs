using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x02000110 RID: 272
	[Serializable]
	public class MemberRefResolveException : ResolveException
	{
		// Token: 0x06000E31 RID: 3633 RVA: 0x00023877 File Offset: 0x00021A77
		public MemberRefResolveException()
		{
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0002387F File Offset: 0x00021A7F
		public MemberRefResolveException(string message) : base(message)
		{
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00023888 File Offset: 0x00021A88
		public MemberRefResolveException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00023892 File Offset: 0x00021A92
		protected MemberRefResolveException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
