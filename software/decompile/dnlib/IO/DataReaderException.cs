using System;
using System.IO;
using System.Runtime.Serialization;

namespace dnlib.IO
{
	// Token: 0x02000039 RID: 57
	[Serializable]
	public sealed class DataReaderException : IOException
	{
		// Token: 0x06000194 RID: 404 RVA: 0x000051B1 File Offset: 0x000033B1
		internal DataReaderException(string message) : base(message)
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000051BA File Offset: 0x000033BA
		internal DataReaderException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
