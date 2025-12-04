using System;
using System.Runtime.Serialization;

namespace System.Windows.Media
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public class InvalidWmpVersionException : SystemException
	{
		// Token: 0x0600019D RID: 413 RVA: 0x0008695C File Offset: 0x00084F5C
		public InvalidWmpVersionException()
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00086964 File Offset: 0x00084F64
		public InvalidWmpVersionException(string message) : base(message)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0008696D File Offset: 0x00084F6D
		protected InvalidWmpVersionException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00086977 File Offset: 0x00084F77
		public InvalidWmpVersionException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
