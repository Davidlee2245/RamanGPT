using System;
using System.Diagnostics.SymbolStore;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.WindowsPdb
{
	// Token: 0x02000203 RID: 515
	internal abstract class SymbolWriter : IDisposable
	{
		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060019E9 RID: 6633
		public abstract bool IsDeterministic { get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060019EA RID: 6634
		public abstract bool SupportsAsyncMethods { get; }

		// Token: 0x060019EB RID: 6635
		public abstract void Initialize(Metadata metadata);

		// Token: 0x060019EC RID: 6636
		public abstract void Close();

		// Token: 0x060019ED RID: 6637
		public abstract bool GetDebugInfo(ChecksumAlgorithm pdbChecksumAlgorithm, ref uint pdbAge, out Guid guid, out uint stamp, out IMAGE_DEBUG_DIRECTORY pIDD, out byte[] codeViewData);

		// Token: 0x060019EE RID: 6638
		public abstract void SetUserEntryPoint(MDToken entryMethod);

		// Token: 0x060019EF RID: 6639
		public abstract ISymbolDocumentWriter DefineDocument(string url, Guid language, Guid languageVendor, Guid documentType);

		// Token: 0x060019F0 RID: 6640
		public abstract void SetSourceServerData(byte[] data);

		// Token: 0x060019F1 RID: 6641
		public abstract void SetSourceLinkData(byte[] data);

		// Token: 0x060019F2 RID: 6642
		public abstract void OpenMethod(MDToken method);

		// Token: 0x060019F3 RID: 6643
		public abstract void CloseMethod();

		// Token: 0x060019F4 RID: 6644
		public abstract int OpenScope(int startOffset);

		// Token: 0x060019F5 RID: 6645
		public abstract void CloseScope(int endOffset);

		// Token: 0x060019F6 RID: 6646
		public abstract void SetSymAttribute(MDToken parent, string name, byte[] data);

		// Token: 0x060019F7 RID: 6647
		public abstract void UsingNamespace(string fullName);

		// Token: 0x060019F8 RID: 6648
		public abstract void DefineSequencePoints(ISymbolDocumentWriter document, uint arraySize, int[] offsets, int[] lines, int[] columns, int[] endLines, int[] endColumns);

		// Token: 0x060019F9 RID: 6649
		public abstract void DefineLocalVariable(string name, uint attributes, uint sigToken, uint addrKind, uint addr1, uint addr2, uint addr3, uint startOffset, uint endOffset);

		// Token: 0x060019FA RID: 6650
		public abstract void DefineConstant(string name, object value, uint sigToken);

		// Token: 0x060019FB RID: 6651
		public abstract void DefineKickoffMethod(uint kickoffMethod);

		// Token: 0x060019FC RID: 6652
		public abstract void DefineCatchHandlerILOffset(uint catchHandlerOffset);

		// Token: 0x060019FD RID: 6653
		public abstract void DefineAsyncStepInfo(uint[] yieldOffsets, uint[] breakpointOffset, uint[] breakpointMethod);

		// Token: 0x060019FE RID: 6654
		public abstract void Dispose();
	}
}
