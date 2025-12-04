using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x0200010D RID: 269
	[Serializable]
	public class ResolveException : Exception
	{
		// Token: 0x06000E25 RID: 3621 RVA: 0x00023808 File Offset: 0x00021A08
		public ResolveException()
		{
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x00023810 File Offset: 0x00021A10
		public ResolveException(string message) : base(message)
		{
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00023819 File Offset: 0x00021A19
		public ResolveException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00023823 File Offset: 0x00021A23
		protected ResolveException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
