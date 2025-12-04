using System;
using System.Runtime.Serialization;

namespace dnlib.Threading
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	internal class LockException : Exception
	{
		// Token: 0x0600008C RID: 140 RVA: 0x000034EC File Offset: 0x000016EC
		public LockException()
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000034F4 File Offset: 0x000016F4
		public LockException(string msg) : base(msg)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000034FD File Offset: 0x000016FD
		protected LockException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
