using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B7 RID: 695
	[Serializable]
	public class InvalidMethodException : Exception
	{
		// Token: 0x06002062 RID: 8290 RVA: 0x0006409E File Offset: 0x0006229E
		public InvalidMethodException()
		{
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000640A6 File Offset: 0x000622A6
		public InvalidMethodException(string msg) : base(msg)
		{
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000640AF File Offset: 0x000622AF
		public InvalidMethodException(string msg, Exception innerException) : base(msg, innerException)
		{
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000640B9 File Offset: 0x000622B9
		protected InvalidMethodException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
