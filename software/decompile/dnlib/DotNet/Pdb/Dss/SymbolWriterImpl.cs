using System;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Runtime.InteropServices;
using dnlib.DotNet.Pdb.WindowsPdb;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000257 RID: 599
	internal sealed class SymbolWriterImpl : SymbolWriter
	{
		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x00058D3D File Offset: 0x00056F3D
		public override bool IsDeterministic
		{
			get
			{
				return this.isDeterministic;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x00058D45 File Offset: 0x00056F45
		public override bool SupportsAsyncMethods
		{
			get
			{
				return this.asyncMethodWriter != null;
			}
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x00058D54 File Offset: 0x00056F54
		public SymbolWriterImpl(ISymUnmanagedWriter2 writer, string pdbFileName, Stream pdbStream, PdbWriterOptions options, bool ownsStream)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.writer = writer;
			this.asyncMethodWriter = (writer as ISymUnmanagedAsyncMethodPropertiesWriter);
			if (pdbStream == null)
			{
				throw new ArgumentNullException("pdbStream");
			}
			this.pdbStream = pdbStream;
			this.pdbFileName = pdbFileName;
			this.ownsStream = ownsStream;
			this.isDeterministic = ((options & PdbWriterOptions.Deterministic) != PdbWriterOptions.None && writer is ISymUnmanagedWriter6);
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x00058DC6 File Offset: 0x00056FC6
		public override void Close()
		{
			if (this.closeCalled)
			{
				return;
			}
			this.closeCalled = true;
			this.writer.Close();
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00058DE3 File Offset: 0x00056FE3
		public override void CloseMethod()
		{
			this.writer.CloseMethod();
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x00058DF0 File Offset: 0x00056FF0
		public override void CloseScope(int endOffset)
		{
			this.writer.CloseScope((uint)endOffset);
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x00058DFE File Offset: 0x00056FFE
		public override void DefineAsyncStepInfo(uint[] yieldOffsets, uint[] breakpointOffset, uint[] breakpointMethod)
		{
			if (this.asyncMethodWriter == null)
			{
				throw new InvalidOperationException();
			}
			if (yieldOffsets.Length != breakpointOffset.Length || yieldOffsets.Length != breakpointMethod.Length)
			{
				throw new ArgumentException();
			}
			this.asyncMethodWriter.DefineAsyncStepInfo((uint)yieldOffsets.Length, yieldOffsets, breakpointOffset, breakpointMethod);
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x00058E35 File Offset: 0x00057035
		public override void DefineCatchHandlerILOffset(uint catchHandlerOffset)
		{
			if (this.asyncMethodWriter == null)
			{
				throw new InvalidOperationException();
			}
			this.asyncMethodWriter.DefineCatchHandlerILOffset(catchHandlerOffset);
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x00058E51 File Offset: 0x00057051
		public override void DefineConstant(string name, object value, uint sigToken)
		{
			this.writer.DefineConstant2(name, value, sigToken);
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00058E64 File Offset: 0x00057064
		public override ISymbolDocumentWriter DefineDocument(string url, Guid language, Guid languageVendor, Guid documentType)
		{
			ISymUnmanagedDocumentWriter symUnmanagedDocumentWriter;
			this.writer.DefineDocument(url, ref language, ref languageVendor, ref documentType, out symUnmanagedDocumentWriter);
			if (symUnmanagedDocumentWriter != null)
			{
				return new SymbolDocumentWriter(symUnmanagedDocumentWriter);
			}
			return null;
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x00058E90 File Offset: 0x00057090
		public override void DefineKickoffMethod(uint kickoffMethod)
		{
			if (this.asyncMethodWriter == null)
			{
				throw new InvalidOperationException();
			}
			this.asyncMethodWriter.DefineKickoffMethod(kickoffMethod);
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x00058EAC File Offset: 0x000570AC
		public override void DefineSequencePoints(ISymbolDocumentWriter document, uint arraySize, int[] offsets, int[] lines, int[] columns, int[] endLines, int[] endColumns)
		{
			SymbolDocumentWriter symbolDocumentWriter = document as SymbolDocumentWriter;
			if (symbolDocumentWriter == null)
			{
				throw new ArgumentException("document isn't a non-null SymbolDocumentWriter instance");
			}
			this.writer.DefineSequencePoints(symbolDocumentWriter.SymUnmanagedDocumentWriter, arraySize, offsets, lines, columns, endLines, endColumns);
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x00058EE9 File Offset: 0x000570E9
		public override void OpenMethod(MDToken method)
		{
			this.writer.OpenMethod(method.Raw);
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x00058F00 File Offset: 0x00057100
		public override int OpenScope(int startOffset)
		{
			uint result;
			this.writer.OpenScope((uint)startOffset, out result);
			return (int)result;
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x00058F1C File Offset: 0x0005711C
		public override void SetSymAttribute(MDToken parent, string name, byte[] data)
		{
			this.writer.SetSymAttribute(parent.Raw, name, (uint)data.Length, data);
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00058F35 File Offset: 0x00057135
		public override void SetUserEntryPoint(MDToken entryMethod)
		{
			this.writer.SetUserEntryPoint(entryMethod.Raw);
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00058F49 File Offset: 0x00057149
		public override void UsingNamespace(string fullName)
		{
			this.writer.UsingNamespace(fullName);
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00058F58 File Offset: 0x00057158
		public unsafe override bool GetDebugInfo(ChecksumAlgorithm pdbChecksumAlgorithm, ref uint pdbAge, out Guid guid, out uint stamp, out IMAGE_DEBUG_DIRECTORY pIDD, out byte[] codeViewData)
		{
			pIDD = default(IMAGE_DEBUG_DIRECTORY);
			codeViewData = null;
			if (this.isDeterministic)
			{
				((ISymUnmanagedWriter3)this.writer).Commit();
				long position = this.pdbStream.Position;
				this.pdbStream.Position = 0L;
				byte[] array = Hasher.Hash(pdbChecksumAlgorithm, this.pdbStream, this.pdbStream.Length);
				this.pdbStream.Position = position;
				ISymUnmanagedWriter8 symUnmanagedWriter = this.writer as ISymUnmanagedWriter8;
				if (symUnmanagedWriter != null)
				{
					RoslynContentIdProvider.GetContentId(array, out guid, out stamp);
					symUnmanagedWriter.UpdateSignature(guid, stamp, pdbAge);
					return true;
				}
				ISymUnmanagedWriter7 symUnmanagedWriter2 = this.writer as ISymUnmanagedWriter7;
				if (symUnmanagedWriter2 != null)
				{
					byte[] array2;
					byte* value;
					if ((array2 = array) == null || array2.Length == 0)
					{
						value = null;
					}
					else
					{
						value = &array2[0];
					}
					symUnmanagedWriter2.UpdateSignatureByHashingContent(new IntPtr((void*)value), (uint)array.Length);
					array2 = null;
				}
			}
			uint num;
			this.writer.GetDebugInfo(out pIDD, 0U, out num, null);
			codeViewData = new byte[num];
			this.writer.GetDebugInfo(out pIDD, num, out num, codeViewData);
			IPdbWriter pdbWriter = this.writer as IPdbWriter;
			if (pdbWriter != null)
			{
				byte[] array3 = new byte[16];
				Array.Copy(codeViewData, 4, array3, 0, 16);
				guid = new Guid(array3);
				uint num2;
				pdbWriter.GetSignatureAge(out stamp, out num2);
				pdbAge = num2;
				return true;
			}
			guid = default(Guid);
			stamp = 0U;
			return false;
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000590B8 File Offset: 0x000572B8
		public override void DefineLocalVariable(string name, uint attributes, uint sigToken, uint addrKind, uint addr1, uint addr2, uint addr3, uint startOffset, uint endOffset)
		{
			this.writer.DefineLocalVariable2(name, attributes, sigToken, addrKind, addr1, addr2, addr3, startOffset, endOffset);
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000590E0 File Offset: 0x000572E0
		public override void Initialize(Metadata metadata)
		{
			if (this.isDeterministic)
			{
				((ISymUnmanagedWriter6)this.writer).InitializeDeterministic(new MDEmitter(metadata), new StreamIStream(this.pdbStream));
				return;
			}
			this.writer.Initialize(new MDEmitter(metadata), this.pdbFileName, new StreamIStream(this.pdbStream), true);
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x0005913C File Offset: 0x0005733C
		public unsafe override void SetSourceServerData(byte[] data)
		{
			if (data == null)
			{
				return;
			}
			ISymUnmanagedWriter8 symUnmanagedWriter = this.writer as ISymUnmanagedWriter8;
			if (symUnmanagedWriter != null)
			{
				fixed (byte[] array = data)
				{
					void* value;
					if (data == null || array.Length == 0)
					{
						value = null;
					}
					else
					{
						value = (void*)(&array[0]);
					}
					symUnmanagedWriter.SetSourceServerData(new IntPtr(value), (uint)data.Length);
				}
			}
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00059188 File Offset: 0x00057388
		public unsafe override void SetSourceLinkData(byte[] data)
		{
			if (data == null)
			{
				return;
			}
			ISymUnmanagedWriter8 symUnmanagedWriter = this.writer as ISymUnmanagedWriter8;
			if (symUnmanagedWriter != null)
			{
				fixed (byte[] array = data)
				{
					void* value;
					if (data == null || array.Length == 0)
					{
						value = null;
					}
					else
					{
						value = (void*)(&array[0]);
					}
					symUnmanagedWriter.SetSourceLinkData(new IntPtr(value), (uint)data.Length);
				}
			}
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000591D1 File Offset: 0x000573D1
		public override void Dispose()
		{
			Marshal.FinalReleaseComObject(this.writer);
			if (this.ownsStream)
			{
				this.pdbStream.Dispose();
			}
		}

		// Token: 0x04000B0E RID: 2830
		private readonly ISymUnmanagedWriter2 writer;

		// Token: 0x04000B0F RID: 2831
		private readonly ISymUnmanagedAsyncMethodPropertiesWriter asyncMethodWriter;

		// Token: 0x04000B10 RID: 2832
		private readonly string pdbFileName;

		// Token: 0x04000B11 RID: 2833
		private readonly Stream pdbStream;

		// Token: 0x04000B12 RID: 2834
		private readonly bool ownsStream;

		// Token: 0x04000B13 RID: 2835
		private readonly bool isDeterministic;

		// Token: 0x04000B14 RID: 2836
		private bool closeCalled;
	}
}
