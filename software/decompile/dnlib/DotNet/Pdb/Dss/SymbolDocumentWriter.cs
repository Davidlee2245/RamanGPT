using System;
using System.Diagnostics.SymbolStore;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000250 RID: 592
	internal sealed class SymbolDocumentWriter : ISymbolDocumentWriter
	{
		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x00057F07 File Offset: 0x00056107
		public ISymUnmanagedDocumentWriter SymUnmanagedDocumentWriter
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x00057F0F File Offset: 0x0005610F
		public SymbolDocumentWriter(ISymUnmanagedDocumentWriter writer)
		{
			this.writer = writer;
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x00057F1E File Offset: 0x0005611E
		public void SetCheckSum(Guid algorithmId, byte[] checkSum)
		{
			if (checkSum != null && checkSum.Length != 0 && algorithmId != Guid.Empty)
			{
				this.writer.SetCheckSum(algorithmId, (uint)checkSum.Length, checkSum);
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00057F44 File Offset: 0x00056144
		public void SetSource(byte[] source)
		{
			this.writer.SetSource((uint)source.Length, source);
		}

		// Token: 0x04000AF5 RID: 2805
		private readonly ISymUnmanagedDocumentWriter writer;
	}
}
