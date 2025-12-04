using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200019E RID: 414
	[Serializable]
	public class ModuleWriterException : Exception
	{
		// Token: 0x0600169D RID: 5789 RVA: 0x00042A06 File Offset: 0x00040C06
		public ModuleWriterException()
		{
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00042A0E File Offset: 0x00040C0E
		public ModuleWriterException(string message) : base(message)
		{
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x00042A17 File Offset: 0x00040C17
		public ModuleWriterException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x00042A21 File Offset: 0x00040C21
		protected ModuleWriterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
