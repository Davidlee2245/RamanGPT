using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E0 RID: 224
	internal static class UnsafeNativeCompoundFileMethods
	{
		// Token: 0x06000711 RID: 1809
		[DllImport("ole32.dll")]
		internal static extern int StgCreateDocfileOnILockBytes(UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes plkbyt, int grfMode, int reserved, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppstgOpen);

		// Token: 0x06000712 RID: 1810
		[DllImport("ole32.dll")]
		internal static extern int StgOpenStorageOnILockBytes(UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes plkbyt, UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage pStgPriority, int grfMode, IntPtr snbExclude, int reserved, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppstgOpen);

		// Token: 0x06000713 RID: 1811
		[DllImport("ole32.dll")]
		internal static extern int StgCreateStorageEx([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, int grfMode, int stgfmt, int grfAttrs, IntPtr pStgOptions, IntPtr reserved2, ref Guid riid, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppObjectOpen);

		// Token: 0x06000714 RID: 1812
		[DllImport("ole32.dll")]
		internal static extern int StgOpenStorageEx([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, int grfMode, int stgfmt, int grfAttrs, IntPtr pStgOptions, IntPtr reserved2, ref Guid riid, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppObjectOpen);

		// Token: 0x06000715 RID: 1813
		[DllImport("ole32.dll")]
		internal static extern int PropVariantClear(ref PROPVARIANT pvar);

		// Token: 0x020002F2 RID: 754
		internal class UnsafeLockBytesOnStream : UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes, IDisposable
		{
			// Token: 0x06001609 RID: 5641 RVA: 0x000610B9 File Offset: 0x0005F6B9
			internal UnsafeLockBytesOnStream(Stream underlyingStream)
			{
				if (!underlyingStream.CanSeek)
				{
					throw new NotSupportedException(SR.Get("ILockBytesStreamMustSeek"));
				}
				this._baseStream = underlyingStream;
			}

			// Token: 0x0600160A RID: 5642 RVA: 0x000610E0 File Offset: 0x0005F6E0
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600160B RID: 5643 RVA: 0x000610EF File Offset: 0x0005F6EF
			protected virtual void Dispose(bool disposing)
			{
				if (disposing && this._baseStream != null)
				{
					this._baseStream = null;
				}
			}

			// Token: 0x0600160C RID: 5644 RVA: 0x00061103 File Offset: 0x0005F703
			private void CheckDisposed()
			{
				if (this._baseStream == null)
				{
					throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
				}
			}

			// Token: 0x0600160D RID: 5645 RVA: 0x0006111E File Offset: 0x0005F71E
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.ReadAt(ulong offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] byte[] pv, int cb, out int pcbRead)
			{
				this.CheckDisposed();
				this._baseStream.Seek(checked((long)offset), SeekOrigin.Begin);
				pcbRead = this._baseStream.Read(pv, 0, cb);
			}

			// Token: 0x0600160E RID: 5646 RVA: 0x00061146 File Offset: 0x0005F746
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.WriteAt(ulong offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] pv, int cb, out int pcbWritten)
			{
				this.CheckDisposed();
				this._baseStream.Seek(checked((long)offset), SeekOrigin.Begin);
				this._baseStream.Write(pv, 0, cb);
				pcbWritten = cb;
			}

			// Token: 0x0600160F RID: 5647 RVA: 0x0006116F File Offset: 0x0005F76F
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.Flush()
			{
				this.CheckDisposed();
				this._baseStream.Flush();
			}

			// Token: 0x06001610 RID: 5648 RVA: 0x00061182 File Offset: 0x0005F782
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.SetSize(ulong cb)
			{
				this.CheckDisposed();
				this._baseStream.SetLength(checked((long)cb));
			}

			// Token: 0x06001611 RID: 5649 RVA: 0x00061197 File Offset: 0x0005F797
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.LockRegion(ulong libOffset, ulong cb, int dwLockType)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001612 RID: 5650 RVA: 0x00061197 File Offset: 0x0005F797
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.UnlockRegion(ulong libOffset, ulong cb, int dwLockType)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001613 RID: 5651 RVA: 0x000611A0 File Offset: 0x0005F7A0
			void UnsafeNativeCompoundFileMethods.UnsafeNativeILockBytes.Stat(out STATSTG pstatstg, int grfStatFlag)
			{
				this.CheckDisposed();
				if ((grfStatFlag & -4) != 0)
				{
					throw new ArgumentException(SR.Get("InvalidArgumentValue", new object[]
					{
						"grfStatFlag",
						grfStatFlag.ToString(CultureInfo.InvariantCulture)
					}));
				}
				pstatstg = new STATSTG
				{
					grfLocksSupported = 0,
					cbSize = this._baseStream.Length,
					type = 3
				};
			}

			// Token: 0x040019CA RID: 6602
			private Stream _baseStream;
		}

		// Token: 0x020002F3 RID: 755
		[Guid("0000000a-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface UnsafeNativeILockBytes
		{
			// Token: 0x06001614 RID: 5652
			void ReadAt(ulong offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] byte[] pv, int cb, out int pcbRead);

			// Token: 0x06001615 RID: 5653
			void WriteAt(ulong offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] pv, int cb, out int pcbWritten);

			// Token: 0x06001616 RID: 5654
			void Flush();

			// Token: 0x06001617 RID: 5655
			void SetSize(ulong cb);

			// Token: 0x06001618 RID: 5656
			void LockRegion(ulong libOffset, ulong cb, int dwLockType);

			// Token: 0x06001619 RID: 5657
			void UnlockRegion(ulong libOffset, ulong cb, int dwLockType);

			// Token: 0x0600161A RID: 5658
			void Stat(out STATSTG pstatstg, int grfStatFlag);
		}

		// Token: 0x020002F4 RID: 756
		[Guid("0000000b-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface UnsafeNativeIStorage
		{
			// Token: 0x0600161B RID: 5659
			[PreserveSig]
			int CreateStream([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, int grfMode, int reserved1, int reserved2, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStream ppstm);

			// Token: 0x0600161C RID: 5660
			[PreserveSig]
			int OpenStream([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, int reserved1, int grfMode, int reserved2, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStream ppstm);

			// Token: 0x0600161D RID: 5661
			[PreserveSig]
			int CreateStorage([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, int grfMode, int reserved1, int reserved2, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppstg);

			// Token: 0x0600161E RID: 5662
			[PreserveSig]
			int OpenStorage([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage pstgPriority, int grfMode, IntPtr snbExclude, int reserved, out UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppstg);

			// Token: 0x0600161F RID: 5663
			void CopyTo(int ciidExclude, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] Guid[] rgiidExclude, IntPtr snbExclude, UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage ppstg);

			// Token: 0x06001620 RID: 5664
			void MoveElementTo([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, UnsafeNativeCompoundFileMethods.UnsafeNativeIStorage pstgDest, [MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsNewName, int grfFlags);

			// Token: 0x06001621 RID: 5665
			void Commit(int grfCommitFlags);

			// Token: 0x06001622 RID: 5666
			void Revert();

			// Token: 0x06001623 RID: 5667
			void EnumElements(int reserved1, IntPtr reserved2, int reserved3, out UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATSTG ppEnum);

			// Token: 0x06001624 RID: 5668
			void DestroyElement([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName);

			// Token: 0x06001625 RID: 5669
			void RenameElement([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsOldName, [MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsNewName);

			// Token: 0x06001626 RID: 5670
			void SetElementTimes([MarshalAs(UnmanagedType.LPWStr)] [In] string pwcsName, FILETIME pctime, FILETIME patime, FILETIME pmtime);

			// Token: 0x06001627 RID: 5671
			void SetClass(ref Guid clsid);

			// Token: 0x06001628 RID: 5672
			void SetStateBits(int grfStateBits, int grfMask);

			// Token: 0x06001629 RID: 5673
			void Stat(out STATSTG pstatstg, int grfStatFlag);
		}

		// Token: 0x020002F5 RID: 757
		[Guid("0000000c-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface UnsafeNativeIStream
		{
			// Token: 0x0600162A RID: 5674
			void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] pv, int cb, out int pcbRead);

			// Token: 0x0600162B RID: 5675
			void Write([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, int cb, out int pcbWritten);

			// Token: 0x0600162C RID: 5676
			void Seek(long dlibMove, int dwOrigin, out long plibNewPosition);

			// Token: 0x0600162D RID: 5677
			void SetSize(long libNewSize);

			// Token: 0x0600162E RID: 5678
			void CopyTo(UnsafeNativeCompoundFileMethods.UnsafeNativeIStream pstm, long cb, out long pcbRead, out long pcbWritten);

			// Token: 0x0600162F RID: 5679
			void Commit(int grfCommitFlags);

			// Token: 0x06001630 RID: 5680
			void Revert();

			// Token: 0x06001631 RID: 5681
			void LockRegion(long libOffset, long cb, int dwLockType);

			// Token: 0x06001632 RID: 5682
			void UnlockRegion(long libOffset, long cb, int dwLockType);

			// Token: 0x06001633 RID: 5683
			void Stat(out STATSTG pstatstg, int grfStatFlag);

			// Token: 0x06001634 RID: 5684
			void Clone(out UnsafeNativeCompoundFileMethods.UnsafeNativeIStream ppstm);
		}

		// Token: 0x020002F6 RID: 758
		[Guid("0000013A-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface UnsafeNativeIPropertySetStorage
		{
			// Token: 0x06001635 RID: 5685
			void Create(ref Guid rfmtid, ref Guid pclsid, uint grfFlags, uint grfMode, out UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertyStorage ppprstg);

			// Token: 0x06001636 RID: 5686
			[PreserveSig]
			int Open(ref Guid rfmtid, uint grfMode, out UnsafeNativeCompoundFileMethods.UnsafeNativeIPropertyStorage ppprstg);

			// Token: 0x06001637 RID: 5687
			void Delete(ref Guid rfmtid);

			// Token: 0x06001638 RID: 5688
			void Enum(out UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSETSTG ppenum);
		}

		// Token: 0x020002F7 RID: 759
		[Guid("0000013B-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface UnsafeNativeIEnumSTATPROPSETSTG
		{
			// Token: 0x06001639 RID: 5689
			[PreserveSig]
			int Next(uint celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] STATPROPSETSTG rgelt, out uint pceltFetched);

			// Token: 0x0600163A RID: 5690
			void Skip(uint celt);

			// Token: 0x0600163B RID: 5691
			void Reset();

			// Token: 0x0600163C RID: 5692
			void Clone(out UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSETSTG ppenum);
		}

		// Token: 0x020002F8 RID: 760
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00000138-0000-0000-C000-000000000046")]
		[ComImport]
		internal interface UnsafeNativeIPropertyStorage
		{
			// Token: 0x0600163D RID: 5693
			[PreserveSig]
			int ReadMultiple(uint cpspec, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] PROPSPEC[] rgpspec, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] PROPVARIANT[] rgpropvar);

			// Token: 0x0600163E RID: 5694
			void WriteMultiple(uint cpspec, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] PROPSPEC[] rgpspec, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] PROPVARIANT[] rgpropvar, uint propidNameFirst);

			// Token: 0x0600163F RID: 5695
			void DeleteMultiple(uint cpspec, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] PROPSPEC[] rgpspec);

			// Token: 0x06001640 RID: 5696
			void ReadPropertyNames(uint cpropid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] uint[] rgpropid, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 0)] [Out] string[] rglpwstrName);

			// Token: 0x06001641 RID: 5697
			void WritePropertyNames(uint cpropid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] uint[] rgpropid, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 0)] [In] string[] rglpwstrName);

			// Token: 0x06001642 RID: 5698
			void DeletePropertyNames(uint cpropid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] uint[] rgpropid);

			// Token: 0x06001643 RID: 5699
			void Commit(uint grfCommitFlags);

			// Token: 0x06001644 RID: 5700
			void Revert();

			// Token: 0x06001645 RID: 5701
			void Enum(out UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSTG ppenum);

			// Token: 0x06001646 RID: 5702
			void SetTimes(ref FILETIME pctime, ref FILETIME patime, ref FILETIME pmtime);

			// Token: 0x06001647 RID: 5703
			void SetClass(ref Guid clsid);

			// Token: 0x06001648 RID: 5704
			void Stat(out STATPROPSETSTG pstatpsstg);
		}

		// Token: 0x020002F9 RID: 761
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00000139-0000-0000-C000-000000000046")]
		[ComImport]
		internal interface UnsafeNativeIEnumSTATPROPSTG
		{
			// Token: 0x06001649 RID: 5705
			[PreserveSig]
			int Next(uint celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] STATPROPSTG rgelt, out uint pceltFetched);

			// Token: 0x0600164A RID: 5706
			void Skip(uint celt);

			// Token: 0x0600164B RID: 5707
			void Reset();

			// Token: 0x0600164C RID: 5708
			void Clone(out UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATPROPSTG ppenum);
		}

		// Token: 0x020002FA RID: 762
		[Guid("0000000d-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface UnsafeNativeIEnumSTATSTG
		{
			// Token: 0x0600164D RID: 5709
			void Next(uint celt, out STATSTG rgelt, out uint pceltFetched);

			// Token: 0x0600164E RID: 5710
			void Skip(uint celt);

			// Token: 0x0600164F RID: 5711
			void Reset();

			// Token: 0x06001650 RID: 5712
			void Clone(out UnsafeNativeCompoundFileMethods.UnsafeNativeIEnumSTATSTG ppenum);
		}
	}
}
