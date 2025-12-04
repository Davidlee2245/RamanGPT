using System;
using System.Runtime.InteropServices;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200024D RID: 589
	internal sealed class ReaderMetaDataImport : MetaDataImport, IDisposable
	{
		// Token: 0x06001CD0 RID: 7376 RVA: 0x000577D4 File Offset: 0x000559D4
		public unsafe ReaderMetaDataImport(Metadata metadata)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			this.metadata = metadata;
			DataReader dataReader = metadata.BlobStream.CreateReader();
			this.addrToFree = Marshal.AllocHGlobal((int)dataReader.BytesLeft);
			this.blobPtr = (byte*)((void*)this.addrToFree);
			if (this.blobPtr == null)
			{
				throw new OutOfMemoryException();
			}
			dataReader.ReadBytes((void*)this.blobPtr, (int)dataReader.BytesLeft);
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00057850 File Offset: 0x00055A50
		~ReaderMetaDataImport()
		{
			this.Dispose(false);
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x00057880 File Offset: 0x00055A80
		public unsafe override void GetTypeRefProps(uint tr, uint* ptkResolutionScope, ushort* szName, uint cchName, uint* pchName)
		{
			MDToken mdtoken = new MDToken(tr);
			if (mdtoken.Table != Table.TypeRef)
			{
				throw new ArgumentException();
			}
			RawTypeRefRow rawTypeRefRow;
			if (!this.metadata.TablesStream.TryReadTypeRefRow(mdtoken.Rid, out rawTypeRefRow))
			{
				throw new ArgumentException();
			}
			if (ptkResolutionScope != null)
			{
				*ptkResolutionScope = rawTypeRefRow.ResolutionScope;
			}
			if (szName != null || pchName != null)
			{
				UTF8String s = this.metadata.StringsStream.ReadNoNull(rawTypeRefRow.Namespace);
				UTF8String s2 = this.metadata.StringsStream.ReadNoNull(rawTypeRefRow.Name);
				base.CopyTypeName(s, s2, szName, cchName, pchName);
			}
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00057920 File Offset: 0x00055B20
		public unsafe override void GetTypeDefProps(uint td, ushort* szTypeDef, uint cchTypeDef, uint* pchTypeDef, uint* pdwTypeDefFlags, uint* ptkExtends)
		{
			MDToken mdtoken = new MDToken(td);
			if (mdtoken.Table != Table.TypeDef)
			{
				throw new ArgumentException();
			}
			RawTypeDefRow rawTypeDefRow;
			if (!this.metadata.TablesStream.TryReadTypeDefRow(mdtoken.Rid, out rawTypeDefRow))
			{
				throw new ArgumentException();
			}
			if (pdwTypeDefFlags != null)
			{
				*pdwTypeDefFlags = rawTypeDefRow.Flags;
			}
			if (ptkExtends != null)
			{
				*ptkExtends = rawTypeDefRow.Extends;
			}
			if (szTypeDef != null || pchTypeDef != null)
			{
				UTF8String s = this.metadata.StringsStream.ReadNoNull(rawTypeDefRow.Namespace);
				UTF8String s2 = this.metadata.StringsStream.ReadNoNull(rawTypeDefRow.Name);
				base.CopyTypeName(s, s2, szTypeDef, cchTypeDef, pchTypeDef);
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000579CC File Offset: 0x00055BCC
		public unsafe override void GetSigFromToken(uint mdSig, byte** ppvSig, uint* pcbSig)
		{
			MDToken mdtoken = new MDToken(mdSig);
			if (mdtoken.Table != Table.StandAloneSig)
			{
				throw new ArgumentException();
			}
			RawStandAloneSigRow rawStandAloneSigRow;
			if (!this.metadata.TablesStream.TryReadStandAloneSigRow(mdtoken.Rid, out rawStandAloneSigRow))
			{
				throw new ArgumentException();
			}
			DataReader dataReader;
			if (!this.metadata.BlobStream.TryCreateReader(rawStandAloneSigRow.Signature, out dataReader))
			{
				throw new ArgumentException();
			}
			if (ppvSig != null)
			{
				*(IntPtr*)ppvSig = this.blobPtr + (dataReader.StartOffset - (uint)this.metadata.BlobStream.StartOffset);
			}
			if (pcbSig != null)
			{
				*pcbSig = dataReader.Length;
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x00057A64 File Offset: 0x00055C64
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x00057A74 File Offset: 0x00055C74
		private void Dispose(bool disposing)
		{
			this.metadata = null;
			IntPtr intPtr = Interlocked.Exchange(ref this.addrToFree, IntPtr.Zero);
			this.blobPtr = null;
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x04000AED RID: 2797
		private Metadata metadata;

		// Token: 0x04000AEE RID: 2798
		private unsafe byte* blobPtr;

		// Token: 0x04000AEF RID: 2799
		private IntPtr addrToFree;
	}
}
