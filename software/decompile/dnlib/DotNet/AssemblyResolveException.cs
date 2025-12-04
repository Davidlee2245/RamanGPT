using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet
{
	// Token: 0x0200010E RID: 270
	[Serializable]
	public class AssemblyResolveException : ResolveException
	{
		// Token: 0x06000E29 RID: 3625 RVA: 0x0002382D File Offset: 0x00021A2D
		public AssemblyResolveException()
		{
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00023835 File Offset: 0x00021A35
		public AssemblyResolveException(string message) : base(message)
		{
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0002383E File Offset: 0x00021A3E
		public AssemblyResolveException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00023848 File Offset: 0x00021A48
		protected AssemblyResolveException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
