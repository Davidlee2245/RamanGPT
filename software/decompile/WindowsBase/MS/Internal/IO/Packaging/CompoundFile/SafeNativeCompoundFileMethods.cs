using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal.WindowsBase;
using MS.Win32;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000DF RID: 223
	internal static class SafeNativeCompoundFileMethods
	{
		// Token: 0x0600070B RID: 1803 RVA: 0x0003ECB8 File Offset: 0x0003D2B8
		internal static void UpdateModeFlagFromFileAccess(FileAccess access, ref int grfMode)
		{
			if (FileAccess.Write == access)
			{
				throw new NotSupportedException(SR.Get("WriteOnlyUnsupported"));
			}
			if (FileAccess.ReadWrite == (access & FileAccess.ReadWrite) || FileAccess.ReadWrite == (access & FileAccess.ReadWrite))
			{
				grfMode |= 2;
				return;
			}
			if (FileAccess.Write == (access & FileAccess.Write))
			{
				grfMode |= 1;
				return;
			}
			if (FileAccess.Read != (access & FileAccess.Read))
			{
				throw new ArgumentException(SR.Get("FileAccessInvalid"));
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0003ED10 File Offset: 0x0003D310
		internal static int SafeStgCreateDocfileOnStream(Stream s, int grfMode, out IStorage ppstgOpen)
		{
			Invariant.Assert(s != null, "s cannot be null");
			UnsafeNativeCompoundFileMethods.UnsafeLockBytesOnStream unsafeLockBytesOnStream = new UnsafeNativeCompoundFileMethods.UnsafeLockBytesOnStream(s);
			UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage;
			int num = UnsafeNativeCompoundFileMethods.StgCreateDocfileOnILockBytes(unsafeLockBytesOnStream, grfMode, 0, out storage);
			if (num == 0)
			{
				ppstgOpen = new SafeNativeCompoundFileMethods.SafeIStorageImplementation(storage, unsafeLockBytesOnStream);
				return num;
			}
			ppstgOpen = null;
			unsafeLockBytesOnStream.Dispose();
			return num;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0003ED54 File Offset: 0x0003D354
		internal static int SafeStgOpenStorageOnStream(Stream s, int grfMode, out IStorage ppstgOpen)
		{
			Invariant.Assert(s != null, "s cannot be null");
			UnsafeNativeCompoundFileMethods.UnsafeLockBytesOnStream unsafeLockBytesOnStream = new UnsafeNativeCompoundFileMethods.UnsafeLockBytesOnStream(s);
			UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage;
			int num = UnsafeNativeCompoundFileMethods.StgOpenStorageOnILockBytes(unsafeLockBytesOnStream, null, grfMode, new IntPtr(0), 0, out storage);
			if (num == 0)
			{
				ppstgOpen = new SafeNativeCompoundFileMethods.SafeIStorageImplementation(storage);
				return num;
			}
			ppstgOpen = null;
			unsafeLockBytesOnStream.Dispose();
			return num;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0003ED9C File Offset: 0x0003D39C
		internal static int SafeStgCreateStorageEx(string pwcsName, int grfMode, int stgfmt, int grfAttrs, IntPtr pStgOptions, IntPtr reserved2, ref Guid riid, out IStorage ppObjectOpen)
		{
			UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage;
			int num = UnsafeNativeCompoundFileMethods.StgCreateStorageEx(pwcsName, grfMode, stgfmt, grfAttrs, pStgOptions, reserved2, ref riid, out storage);
			if (num == 0)
			{
				ppObjectOpen = new SafeNativeCompoundFileMethods.SafeIStorageImplementation(storage);
				return num;
			}
			ppObjectOpen = null;
			return num;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0003EDCC File Offset: 0x0003D3CC
		internal static int SafeStgOpenStorageEx(string pwcsName, int grfMode, int stgfmt, int grfAttrs, IntPtr pStgOptions, IntPtr reserved2, ref Guid riid, out IStorage ppObjectOpen)
		{
			UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage;
			int num = UnsafeNativeCompoundFileMethods.StgOpenStorageEx(pwcsName, grfMode, stgfmt, grfAttrs, pStgOptions, reserved2, ref riid, out storage);
			if (num == 0)
			{
				ppObjectOpen = new SafeNativeCompoundFileMethods.SafeIStorageImplementation(storage);
				return num;
			}
			ppObjectOpen = null;
			return num;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0003EDFB File Offset: 0x0003D3FB
		internal static int SafePropVariantClear(ref PROPVARIANT pvar)
		{
			return UnsafeNativeCompoundFileMethods.PropVariantClear(ref pvar);
		}

		// Token: 0x020002ED RID: 749
		private class SafeIStorageImplementation : IStorage, IPropertySetStorage, IDisposable
		{
			// Token: 0x060015C7 RID: 5575 RVA: 0x0006077B File Offset: 0x0005ED7B
			internal SafeIStorageImplementation(UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage) : this(storage, null)
			{
			}

			// Token: 0x060015C8 RID: 5576 RVA: 0x00060785 File Offset: 0x0005ED85
			internal SafeIStorageImplementation(UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage, UnsafeNativeCompoundFileMethods.UnsafeLockBytesOnStream lockBytesStream)
			{
				if (storage == null)
				{
					throw new ArgumentNullException("storage");
				}
				this._unsafeStorage = storage;
				this._unsafePropertySetStorage = (UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertySetStorage)this._unsafeStorage;
				this._unsafeLockByteStream = lockBytesStream;
			}

			// Token: 0x060015C9 RID: 5577 RVA: 0x000607BA File Offset: 0x0005EDBA
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x060015CA RID: 5578 RVA: 0x000607CC File Offset: 0x0005EDCC
			protected virtual void Dispose(bool disposing)
			{
				try
				{
					if (disposing && this._unsafeStorage != null)
					{
						UnsafeNativeMethods.SafeReleaseComObject(this._unsafeStorage);
						if (this._unsafeLockByteStream != null)
						{
							this._unsafeLockByteStream.Dispose();
						}
					}
				}
				finally
				{
					this._unsafeStorage = null;
					this._unsafePropertySetStorage = null;
					this._unsafeLockByteStream = null;
				}
			}

			// Token: 0x060015CB RID: 5579 RVA: 0x0006082C File Offset: 0x0005EE2C
			int IStorage.CreateStream(string pwcsName, int grfMode, int reserved1, int reserved2, out IStream ppstm)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIStream stream;
				int num = this._unsafeStorage.CreateStream(pwcsName, grfMode, reserved1, reserved2, out stream);
				if (num == 0)
				{
					ppstm = new SafeNativeCompoundFileMethods.SafeIStreamImplementation(stream);
					return num;
				}
				ppstm = null;
				return num;
			}

			// Token: 0x060015CC RID: 5580 RVA: 0x0006085C File Offset: 0x0005EE5C
			int IStorage.OpenStream(string pwcsName, int reserved1, int grfMode, int reserved2, out IStream ppstm)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIStream stream;
				int num = this._unsafeStorage.OpenStream(pwcsName, reserved1, grfMode, reserved2, out stream);
				if (num == 0)
				{
					ppstm = new SafeNativeCompoundFileMethods.SafeIStreamImplementation(stream);
					return num;
				}
				ppstm = null;
				return num;
			}

			// Token: 0x060015CD RID: 5581 RVA: 0x0006088C File Offset: 0x0005EE8C
			int IStorage.CreateStorage(string pwcsName, int grfMode, int reserved1, int reserved2, out IStorage ppstg)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage;
				int num = this._unsafeStorage.CreateStorage(pwcsName, grfMode, reserved1, reserved2, out storage);
				if (num == 0)
				{
					ppstg = new SafeNativeCompoundFileMethods.SafeIStorageImplementation(storage);
					return num;
				}
				ppstg = null;
				return num;
			}

			// Token: 0x060015CE RID: 5582 RVA: 0x000608BC File Offset: 0x0005EEBC
			int IStorage.OpenStorage(string pwcsName, IStorage pstgPriority, int grfMode, IntPtr snbExclude, int reserved, out IStorage ppstg)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage storage;
				int num = this._unsafeStorage.OpenStorage(pwcsName, (pstgPriority == null) ? null : ((SafeNativeCompoundFileMethods.SafeIStorageImplementation)pstgPriority)._unsafeStorage, grfMode, snbExclude, reserved, out storage);
				if (num == 0)
				{
					ppstg = new SafeNativeCompoundFileMethods.SafeIStorageImplementation(storage);
					return num;
				}
				ppstg = null;
				return num;
			}

			// Token: 0x060015CF RID: 5583 RVA: 0x000608FE File Offset: 0x0005EEFE
			void IStorage.CopyTo(int ciidExclude, Guid[] rgiidExclude, IntPtr snbExclude, IStorage ppstg)
			{
				Invariant.Assert(ppstg != null, "ppstg cannot be null");
				this._unsafeStorage.CopyTo(ciidExclude, rgiidExclude, snbExclude, ((SafeNativeCompoundFileMethods.SafeIStorageImplementation)ppstg)._unsafeStorage);
			}

			// Token: 0x060015D0 RID: 5584 RVA: 0x00060929 File Offset: 0x0005EF29
			void IStorage.MoveElementTo(string pwcsName, IStorage pstgDest, string pwcsNewName, int grfFlags)
			{
				Invariant.Assert(pstgDest != null, "pstgDest cannot be null");
				this._unsafeStorage.MoveElementTo(pwcsName, ((SafeNativeCompoundFileMethods.SafeIStorageImplementation)pstgDest)._unsafeStorage, pwcsNewName, grfFlags);
			}

			// Token: 0x060015D1 RID: 5585 RVA: 0x00060953 File Offset: 0x0005EF53
			void IStorage.Commit(int grfCommitFlags)
			{
				this._unsafeStorage.Commit(grfCommitFlags);
			}

			// Token: 0x060015D2 RID: 5586 RVA: 0x00060961 File Offset: 0x0005EF61
			void IStorage.Revert()
			{
				this._unsafeStorage.Revert();
			}

			// Token: 0x060015D3 RID: 5587 RVA: 0x00060970 File Offset: 0x0005EF70
			void IStorage.EnumElements(int reserved1, IntPtr reserved2, int reserved3, out IEnumSTATSTG ppEnum)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATSTG unsafeNativeIEnumSTATSTG;
				this._unsafeStorage.EnumElements(reserved1, reserved2, reserved3, out unsafeNativeIEnumSTATSTG);
				if (unsafeNativeIEnumSTATSTG != null)
				{
					ppEnum = new SafeNativeCompoundFileMethods.SafeIEnumSTATSTGImplementation(unsafeNativeIEnumSTATSTG);
					return;
				}
				ppEnum = null;
			}

			// Token: 0x060015D4 RID: 5588 RVA: 0x0006099E File Offset: 0x0005EF9E
			void IStorage.DestroyElement(string pwcsName)
			{
				this._unsafeStorage.DestroyElement(pwcsName);
			}

			// Token: 0x060015D5 RID: 5589 RVA: 0x000609AC File Offset: 0x0005EFAC
			void IStorage.RenameElement(string pwcsOldName, string pwcsNewName)
			{
				this._unsafeStorage.RenameElement(pwcsOldName, pwcsNewName);
			}

			// Token: 0x060015D6 RID: 5590 RVA: 0x000609BB File Offset: 0x0005EFBB
			void IStorage.SetElementTimes(string pwcsName, FILETIME pctime, FILETIME patime, FILETIME pmtime)
			{
				this._unsafeStorage.SetElementTimes(pwcsName, pctime, patime, pmtime);
			}

			// Token: 0x060015D7 RID: 5591 RVA: 0x000609CD File Offset: 0x0005EFCD
			void IStorage.SetClass(ref Guid clsid)
			{
				this._unsafeStorage.SetClass(ref clsid);
			}

			// Token: 0x060015D8 RID: 5592 RVA: 0x000609DB File Offset: 0x0005EFDB
			void IStorage.SetStateBits(int grfStateBits, int grfMask)
			{
				this._unsafeStorage.SetStateBits(grfStateBits, grfMask);
			}

			// Token: 0x060015D9 RID: 5593 RVA: 0x000609EA File Offset: 0x0005EFEA
			void IStorage.Stat(out STATSTG pstatstg, int grfStatFlag)
			{
				this._unsafeStorage.Stat(out pstatstg, grfStatFlag);
			}

			// Token: 0x060015DA RID: 5594 RVA: 0x000609FC File Offset: 0x0005EFFC
			void IPropertySetStorage.Create(ref Guid rfmtid, ref Guid pclsid, uint grfFlags, uint grfMode, out IPropertyStorage ppprstg)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertyStorage unsafeNativeIPropertyStorage;
				this._unsafePropertySetStorage.Create(ref rfmtid, ref pclsid, grfFlags, grfMode, out unsafeNativeIPropertyStorage);
				if (unsafeNativeIPropertyStorage != null)
				{
					ppprstg = new SafeNativeCompoundFileMethods.SafeIPropertyStorageImplementation(unsafeNativeIPropertyStorage);
					return;
				}
				ppprstg = null;
			}

			// Token: 0x060015DB RID: 5595 RVA: 0x00060A2C File Offset: 0x0005F02C
			int IPropertySetStorage.Open(ref Guid rfmtid, uint grfMode, out IPropertyStorage ppprstg)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertyStorage unsafeNativeIPropertyStorage;
				int result = this._unsafePropertySetStorage.Open(ref rfmtid, grfMode, out unsafeNativeIPropertyStorage);
				if (unsafeNativeIPropertyStorage != null)
				{
					ppprstg = new SafeNativeCompoundFileMethods.SafeIPropertyStorageImplementation(unsafeNativeIPropertyStorage);
					return result;
				}
				ppprstg = null;
				return result;
			}

			// Token: 0x060015DC RID: 5596 RVA: 0x00060A57 File Offset: 0x0005F057
			void IPropertySetStorage.Delete(ref Guid rfmtid)
			{
				this._unsafePropertySetStorage.Delete(ref rfmtid);
			}

			// Token: 0x060015DD RID: 5597 RVA: 0x00060A68 File Offset: 0x0005F068
			void IPropertySetStorage.Enum(out IEnumSTATPROPSETSTG ppenum)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSETSTG unsafeNativeIEnumSTATPROPSETSTG;
				this._unsafePropertySetStorage.Enum(out unsafeNativeIEnumSTATPROPSETSTG);
				if (unsafeNativeIEnumSTATPROPSETSTG != null)
				{
					ppenum = new SafeNativeCompoundFileMethods.SafeIEnumSTATPROPSETSTGImplementation(unsafeNativeIEnumSTATPROPSETSTG);
					return;
				}
				ppenum = null;
			}

			// Token: 0x040019C3 RID: 6595
			private UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertySetStorage _unsafePropertySetStorage;

			// Token: 0x040019C4 RID: 6596
			private UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage _unsafeStorage;

			// Token: 0x040019C5 RID: 6597
			private UnsafeNativeCompoundFileMethods.UnsafeLockBytesOnStream _unsafeLockByteStream;
		}

		// Token: 0x020002EE RID: 750
		private class SafeIStreamImplementation : IStream, IDisposable
		{
			// Token: 0x060015DE RID: 5598 RVA: 0x00060A91 File Offset: 0x0005F091
			internal SafeIStreamImplementation(UnsafeNativeCompoundFileMethods.UnsafeNativeIStream stream)
			{
				this._unsafeStream = stream;
			}

			// Token: 0x060015DF RID: 5599 RVA: 0x00060AA0 File Offset: 0x0005F0A0
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x060015E0 RID: 5600 RVA: 0x00060AB0 File Offset: 0x0005F0B0
			protected virtual void Dispose(bool disposing)
			{
				try
				{
					if (disposing && this._unsafeStream != null)
					{
						UnsafeNativeMethods.SafeReleaseComObject(this._unsafeStream);
					}
				}
				finally
				{
					this._unsafeStream = null;
				}
			}

			// Token: 0x060015E1 RID: 5601 RVA: 0x00060AF0 File Offset: 0x0005F0F0
			void IStream.Read(byte[] pv, int cb, out int pcbRead)
			{
				if (cb < 0)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"cb",
						cb.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.Read(pv, cb, out pcbRead);
			}

			// Token: 0x060015E2 RID: 5602 RVA: 0x00060B3C File Offset: 0x0005F13C
			void IStream.Write(byte[] pv, int cb, out int pcbWritten)
			{
				if (cb < 0)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"cb",
						cb.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.Write(pv, cb, out pcbWritten);
			}

			// Token: 0x060015E3 RID: 5603 RVA: 0x00060B88 File Offset: 0x0005F188
			void IStream.Seek(long dlibMove, int dwOrigin, out long plibNewPosition)
			{
				if (dwOrigin < 0)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"dwOrigin",
						dwOrigin.ToString(CultureInfo.InvariantCulture)
					}));
				}
				if (dlibMove < 0L && dwOrigin == 0)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"dlibMove",
						dlibMove.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.Seek(dlibMove, dwOrigin, out plibNewPosition);
			}

			// Token: 0x060015E4 RID: 5604 RVA: 0x00060C09 File Offset: 0x0005F209
			void IStream.SetSize(long libNewSize)
			{
				if (libNewSize < 0L)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"libNewSize",
						libNewSize.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.SetSize(libNewSize);
			}

			// Token: 0x060015E5 RID: 5605 RVA: 0x00060C4C File Offset: 0x0005F24C
			void IStream.CopyTo(IStream pstm, long cb, out long pcbRead, out long pcbWritten)
			{
				Invariant.Assert(pstm != null, "pstm cannot be null");
				if (cb < 0L)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"cb",
						cb.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.CopyTo(((SafeNativeCompoundFileMethods.SafeIStreamImplementation)pstm)._unsafeStream, cb, out pcbRead, out pcbWritten);
			}

			// Token: 0x060015E6 RID: 5606 RVA: 0x00060CB3 File Offset: 0x0005F2B3
			void IStream.Commit(int grfCommitFlags)
			{
				this._unsafeStream.Commit(grfCommitFlags);
			}

			// Token: 0x060015E7 RID: 5607 RVA: 0x00060CC1 File Offset: 0x0005F2C1
			void IStream.Revert()
			{
				this._unsafeStream.Revert();
			}

			// Token: 0x060015E8 RID: 5608 RVA: 0x00060CD0 File Offset: 0x0005F2D0
			void IStream.LockRegion(long libOffset, long cb, int dwLockType)
			{
				if (libOffset < 0L)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"libOffset",
						libOffset.ToString(CultureInfo.InvariantCulture)
					}));
				}
				if (cb < 0L)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"cb",
						cb.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.LockRegion(libOffset, cb, dwLockType);
			}

			// Token: 0x060015E9 RID: 5609 RVA: 0x00060D50 File Offset: 0x0005F350
			void IStream.UnlockRegion(long libOffset, long cb, int dwLockType)
			{
				if (libOffset < 0L)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"libOffset",
						libOffset.ToString(CultureInfo.InvariantCulture)
					}));
				}
				if (cb < 0L)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"cb",
						cb.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeStream.UnlockRegion(libOffset, cb, dwLockType);
			}

			// Token: 0x060015EA RID: 5610 RVA: 0x00060DCF File Offset: 0x0005F3CF
			void IStream.Stat(out STATSTG pstatstg, int grfStatFlag)
			{
				this._unsafeStream.Stat(out pstatstg, grfStatFlag);
			}

			// Token: 0x060015EB RID: 5611 RVA: 0x00060DE0 File Offset: 0x0005F3E0
			void IStream.Clone(out IStream ppstm)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIStream unsafeNativeIStream;
				this._unsafeStream.Clone(out unsafeNativeIStream);
				if (unsafeNativeIStream != null)
				{
					ppstm = new SafeNativeCompoundFileMethods.SafeIStreamImplementation(unsafeNativeIStream);
					return;
				}
				ppstm = null;
			}

			// Token: 0x040019C6 RID: 6598
			private UnsafeNativeCompoundFileMethods.UnsafeNativeIStream _unsafeStream;
		}

		// Token: 0x020002EF RID: 751
		private class SafeIEnumSTATPROPSETSTGImplementation : IEnumSTATPROPSETSTG, IDisposable
		{
			// Token: 0x060015EC RID: 5612 RVA: 0x00060E09 File Offset: 0x0005F409
			internal SafeIEnumSTATPROPSETSTGImplementation(UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSETSTG enumSTATPROPSETSTG)
			{
				this._unsafeEnumSTATPROPSETSTG = enumSTATPROPSETSTG;
			}

			// Token: 0x060015ED RID: 5613 RVA: 0x00060E18 File Offset: 0x0005F418
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x060015EE RID: 5614 RVA: 0x00060E28 File Offset: 0x0005F428
			protected virtual void Dispose(bool disposing)
			{
				try
				{
					if (disposing && this._unsafeEnumSTATPROPSETSTG != null)
					{
						UnsafeNativeMethods.SafeReleaseComObject(this._unsafeEnumSTATPROPSETSTG);
					}
				}
				finally
				{
					this._unsafeEnumSTATPROPSETSTG = null;
				}
			}

			// Token: 0x060015EF RID: 5615 RVA: 0x00060E68 File Offset: 0x0005F468
			int IEnumSTATPROPSETSTG.Next(uint celt, STATPROPSETSTG rgelt, out uint pceltFetched)
			{
				return this._unsafeEnumSTATPROPSETSTG.Next(celt, rgelt, out pceltFetched);
			}

			// Token: 0x060015F0 RID: 5616 RVA: 0x00060E78 File Offset: 0x0005F478
			void IEnumSTATPROPSETSTG.Skip(uint celt)
			{
				this._unsafeEnumSTATPROPSETSTG.Skip(celt);
			}

			// Token: 0x060015F1 RID: 5617 RVA: 0x00060E86 File Offset: 0x0005F486
			void IEnumSTATPROPSETSTG.Reset()
			{
				this._unsafeEnumSTATPROPSETSTG.Reset();
			}

			// Token: 0x060015F2 RID: 5618 RVA: 0x00060E94 File Offset: 0x0005F494
			void IEnumSTATPROPSETSTG.Clone(out IEnumSTATPROPSETSTG ppenum)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSETSTG unsafeNativeIEnumSTATPROPSETSTG;
				this._unsafeEnumSTATPROPSETSTG.Clone(out unsafeNativeIEnumSTATPROPSETSTG);
				if (unsafeNativeIEnumSTATPROPSETSTG != null)
				{
					ppenum = new SafeNativeCompoundFileMethods.SafeIEnumSTATPROPSETSTGImplementation(unsafeNativeIEnumSTATPROPSETSTG);
					return;
				}
				ppenum = null;
			}

			// Token: 0x040019C7 RID: 6599
			private UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSETSTG _unsafeEnumSTATPROPSETSTG;
		}

		// Token: 0x020002F0 RID: 752
		private class SafeIPropertyStorageImplementation : IPropertyStorage, IDisposable
		{
			// Token: 0x060015F3 RID: 5619 RVA: 0x00060EBD File Offset: 0x0005F4BD
			internal SafeIPropertyStorageImplementation(UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertyStorage propertyStorage)
			{
				this._unsafePropertyStorage = propertyStorage;
			}

			// Token: 0x060015F4 RID: 5620 RVA: 0x00060ECC File Offset: 0x0005F4CC
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x060015F5 RID: 5621 RVA: 0x00060EDC File Offset: 0x0005F4DC
			protected virtual void Dispose(bool disposing)
			{
				try
				{
					if (disposing && this._unsafePropertyStorage != null)
					{
						UnsafeNativeMethods.SafeReleaseComObject(this._unsafePropertyStorage);
					}
				}
				finally
				{
					this._unsafePropertyStorage = null;
				}
			}

			// Token: 0x060015F6 RID: 5622 RVA: 0x00060F1C File Offset: 0x0005F51C
			int IPropertyStorage.ReadMultiple(uint cpspec, PROPSPEC[] rgpspec, PROPVARIANT[] rgpropvar)
			{
				return this._unsafePropertyStorage.ReadMultiple(cpspec, rgpspec, rgpropvar);
			}

			// Token: 0x060015F7 RID: 5623 RVA: 0x00060F2C File Offset: 0x0005F52C
			void IPropertyStorage.WriteMultiple(uint cpspec, PROPSPEC[] rgpspec, PROPVARIANT[] rgpropvar, uint propidNameFirst)
			{
				this._unsafePropertyStorage.WriteMultiple(cpspec, rgpspec, rgpropvar, propidNameFirst);
			}

			// Token: 0x060015F8 RID: 5624 RVA: 0x00060F3E File Offset: 0x0005F53E
			void IPropertyStorage.DeleteMultiple(uint cpspec, PROPSPEC[] rgpspec)
			{
				this._unsafePropertyStorage.DeleteMultiple(cpspec, rgpspec);
			}

			// Token: 0x060015F9 RID: 5625 RVA: 0x00060F4D File Offset: 0x0005F54D
			void IPropertyStorage.ReadPropertyNames(uint cpropid, uint[] rgpropid, string[] rglpwstrName)
			{
				this._unsafePropertyStorage.ReadPropertyNames(cpropid, rgpropid, rglpwstrName);
			}

			// Token: 0x060015FA RID: 5626 RVA: 0x00060F5D File Offset: 0x0005F55D
			void IPropertyStorage.WritePropertyNames(uint cpropid, uint[] rgpropid, string[] rglpwstrName)
			{
				this._unsafePropertyStorage.WritePropertyNames(cpropid, rgpropid, rglpwstrName);
			}

			// Token: 0x060015FB RID: 5627 RVA: 0x00060F6D File Offset: 0x0005F56D
			void IPropertyStorage.DeletePropertyNames(uint cpropid, uint[] rgpropid)
			{
				this._unsafePropertyStorage.DeletePropertyNames(cpropid, rgpropid);
			}

			// Token: 0x060015FC RID: 5628 RVA: 0x00060F7C File Offset: 0x0005F57C
			void IPropertyStorage.Commit(uint grfCommitFlags)
			{
				this._unsafePropertyStorage.Commit(grfCommitFlags);
			}

			// Token: 0x060015FD RID: 5629 RVA: 0x00060F8A File Offset: 0x0005F58A
			void IPropertyStorage.Revert()
			{
				this._unsafePropertyStorage.Revert();
			}

			// Token: 0x060015FE RID: 5630 RVA: 0x00060F97 File Offset: 0x0005F597
			void IPropertyStorage.Enum(out IEnumSTATPROPSTG ppenum)
			{
				ppenum = null;
			}

			// Token: 0x060015FF RID: 5631 RVA: 0x00060F9C File Offset: 0x0005F59C
			void IPropertyStorage.SetTimes(ref FILETIME pctime, ref FILETIME patime, ref FILETIME pmtime)
			{
				this._unsafePropertyStorage.SetTimes(ref pctime, ref patime, ref pmtime);
			}

			// Token: 0x06001600 RID: 5632 RVA: 0x00060FAC File Offset: 0x0005F5AC
			void IPropertyStorage.SetClass(ref Guid clsid)
			{
				this._unsafePropertyStorage.SetClass(ref clsid);
			}

			// Token: 0x06001601 RID: 5633 RVA: 0x00060FBA File Offset: 0x0005F5BA
			void IPropertyStorage.Stat(out STATPROPSETSTG pstatpsstg)
			{
				this._unsafePropertyStorage.Stat(out pstatpsstg);
			}

			// Token: 0x040019C8 RID: 6600
			private UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertyStorage _unsafePropertyStorage;
		}

		// Token: 0x020002F1 RID: 753
		private class SafeIEnumSTATSTGImplementation : IEnumSTATSTG, IDisposable
		{
			// Token: 0x06001602 RID: 5634 RVA: 0x00060FC8 File Offset: 0x0005F5C8
			internal SafeIEnumSTATSTGImplementation(UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATSTG enumSTATSTG)
			{
				this._unsafeEnumSTATSTG = enumSTATSTG;
			}

			// Token: 0x06001603 RID: 5635 RVA: 0x00060FD7 File Offset: 0x0005F5D7
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x06001604 RID: 5636 RVA: 0x00060FE8 File Offset: 0x0005F5E8
			protected virtual void Dispose(bool disposing)
			{
				try
				{
					if (disposing && this._unsafeEnumSTATSTG != null)
					{
						UnsafeNativeMethods.SafeReleaseComObject(this._unsafeEnumSTATSTG);
					}
				}
				finally
				{
					this._unsafeEnumSTATSTG = null;
				}
			}

			// Token: 0x06001605 RID: 5637 RVA: 0x00061028 File Offset: 0x0005F628
			void IEnumSTATSTG.Next(uint celt, out STATSTG rgelt, out uint pceltFetched)
			{
				if (celt != 1U)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"celt",
						celt.ToString(CultureInfo.InvariantCulture)
					}));
				}
				this._unsafeEnumSTATSTG.Next(celt, out rgelt, out pceltFetched);
			}

			// Token: 0x06001606 RID: 5638 RVA: 0x00061074 File Offset: 0x0005F674
			void IEnumSTATSTG.Skip(uint celt)
			{
				this._unsafeEnumSTATSTG.Skip(celt);
			}

			// Token: 0x06001607 RID: 5639 RVA: 0x00061082 File Offset: 0x0005F682
			void IEnumSTATSTG.Reset()
			{
				this._unsafeEnumSTATSTG.Reset();
			}

			// Token: 0x06001608 RID: 5640 RVA: 0x00061090 File Offset: 0x0005F690
			void IEnumSTATSTG.Clone(out IEnumSTATSTG ppenum)
			{
				UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATSTG unsafeNativeIEnumSTATSTG;
				this._unsafeEnumSTATSTG.Clone(out unsafeNativeIEnumSTATSTG);
				if (unsafeNativeIEnumSTATSTG != null)
				{
					ppenum = new SafeNativeCompoundFileMethods.SafeIEnumSTATSTGImplementation(unsafeNativeIEnumSTATSTG);
					return;
				}
				ppenum = null;
			}

			// Token: 0x040019C9 RID: 6601
			private UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATSTG _unsafeEnumSTATSTG;
		}
	}
}
