using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001BE RID: 446
	[Serializable]
	public sealed class ResourceReaderException : Exception
	{
		// Token: 0x06001848 RID: 6216 RVA: 0x0004C968 File Offset: 0x0004AB68
		public ResourceReaderException()
		{
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x0004C970 File Offset: 0x0004AB70
		public ResourceReaderException(string msg) : base(msg)
		{
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x0004C979 File Offset: 0x0004AB79
		public ResourceReaderException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
