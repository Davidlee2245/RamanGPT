using System;
using System.Runtime.Serialization;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000229 RID: 553
	[Serializable]
	internal sealed class PdbException : Exception
	{
		// Token: 0x06001B15 RID: 6933 RVA: 0x0005623C File Offset: 0x0005443C
		public PdbException()
		{
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x00056244 File Offset: 0x00054444
		public PdbException(string message) : base("Failed to read PDB: " + message)
		{
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x00056257 File Offset: 0x00054457
		public PdbException(Exception innerException) : base("Failed to read PDB: " + innerException.Message, innerException)
		{
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x00056270 File Offset: 0x00054470
		public PdbException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
