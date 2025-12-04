using System;
using System.Runtime.InteropServices;

namespace System.IO.Compression
{
	// Token: 0x0200010F RID: 271
	internal static class ZLibNative
	{
		// Token: 0x060008DF RID: 2271 RVA: 0x000435E6 File Offset: 0x00041BE6
		public static ZLibNative.ErrorCode CreateZLibStreamForDeflate(out ZLibNative.ZLibStreamHandle zLibStreamHandle, ZLibNative.CompressionLevel level, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy)
		{
			zLibStreamHandle = new ZLibNative.ZLibStreamHandle();
			return zLibStreamHandle.DeflateInit2_(level, windowBits, memLevel, strategy);
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x000435FB File Offset: 0x00041BFB
		public static ZLibNative.ErrorCode CreateZLibStreamForInflate(out ZLibNative.ZLibStreamHandle zLibStreamHandle, int windowBits)
		{
			zLibStreamHandle = new ZLibNative.ZLibStreamHandle();
			return zLibStreamHandle.InflateInit2_(windowBits);
		}

		// Token: 0x040010A6 RID: 4262
		internal static readonly IntPtr ZNullPtr = IntPtr.Zero;

		// Token: 0x040010A7 RID: 4263
		public const int Deflate_DefaultWindowBits = -15;

		// Token: 0x040010A8 RID: 4264
		public const int GZip_DefaultWindowBits = 31;

		// Token: 0x040010A9 RID: 4265
		public const int Deflate_DefaultMemLevel = 8;

		// Token: 0x040010AA RID: 4266
		public const int Deflate_NoCompressionMemLevel = 7;

		// Token: 0x020002FF RID: 767
		public enum FlushCode
		{
			// Token: 0x040019CE RID: 6606
			NoFlush,
			// Token: 0x040019CF RID: 6607
			SyncFlush = 2,
			// Token: 0x040019D0 RID: 6608
			Finish = 4
		}

		// Token: 0x02000300 RID: 768
		public enum ErrorCode
		{
			// Token: 0x040019D2 RID: 6610
			Ok,
			// Token: 0x040019D3 RID: 6611
			StreamEnd,
			// Token: 0x040019D4 RID: 6612
			NeedDictionary,
			// Token: 0x040019D5 RID: 6613
			StreamError = -2,
			// Token: 0x040019D6 RID: 6614
			DataError = -3,
			// Token: 0x040019D7 RID: 6615
			MemError = -4,
			// Token: 0x040019D8 RID: 6616
			BufError = -5,
			// Token: 0x040019D9 RID: 6617
			VersionError = -6
		}

		// Token: 0x02000301 RID: 769
		public enum CompressionLevel
		{
			// Token: 0x040019DB RID: 6619
			NoCompression,
			// Token: 0x040019DC RID: 6620
			BestSpeed,
			// Token: 0x040019DD RID: 6621
			DefaultCompression = -1
		}

		// Token: 0x02000302 RID: 770
		public enum CompressionStrategy
		{
			// Token: 0x040019DF RID: 6623
			DefaultStrategy
		}

		// Token: 0x02000303 RID: 771
		public enum CompressionMethod
		{
			// Token: 0x040019E1 RID: 6625
			Deflated = 8
		}

		// Token: 0x02000304 RID: 772
		public sealed class ZLibStreamHandle : SafeHandle
		{
			// Token: 0x06001660 RID: 5728 RVA: 0x00061273 File Offset: 0x0005F873
			public ZLibStreamHandle() : base(new IntPtr(-1), true)
			{
				this._zStream = default(ZLibNative.ZStream);
				this._initializationState = ZLibNative.ZLibStreamHandle.State.NotInitialized;
				base.SetHandle(IntPtr.Zero);
			}

			// Token: 0x17000387 RID: 903
			// (get) Token: 0x06001661 RID: 5729 RVA: 0x000612A2 File Offset: 0x0005F8A2
			public override bool IsInvalid
			{
				get
				{
					return this.handle == new IntPtr(-1);
				}
			}

			// Token: 0x17000388 RID: 904
			// (get) Token: 0x06001662 RID: 5730 RVA: 0x000612B5 File Offset: 0x0005F8B5
			public ZLibNative.ZLibStreamHandle.State InitializationState
			{
				get
				{
					return this._initializationState;
				}
			}

			// Token: 0x06001663 RID: 5731 RVA: 0x000612C0 File Offset: 0x0005F8C0
			protected override bool ReleaseHandle()
			{
				switch (this.InitializationState)
				{
				case ZLibNative.ZLibStreamHandle.State.NotInitialized:
					return true;
				case ZLibNative.ZLibStreamHandle.State.InitializedForDeflate:
					return this.DeflateEnd() == ZLibNative.ErrorCode.Ok;
				case ZLibNative.ZLibStreamHandle.State.InitializedForInflate:
					return this.InflateEnd() == ZLibNative.ErrorCode.Ok;
				case ZLibNative.ZLibStreamHandle.State.Disposed:
					return true;
				default:
					return false;
				}
			}

			// Token: 0x17000389 RID: 905
			// (get) Token: 0x06001664 RID: 5732 RVA: 0x00061305 File Offset: 0x0005F905
			// (set) Token: 0x06001665 RID: 5733 RVA: 0x00061312 File Offset: 0x0005F912
			public IntPtr NextIn
			{
				get
				{
					return this._zStream.nextIn;
				}
				set
				{
					this._zStream.nextIn = value;
				}
			}

			// Token: 0x1700038A RID: 906
			// (get) Token: 0x06001666 RID: 5734 RVA: 0x00061320 File Offset: 0x0005F920
			// (set) Token: 0x06001667 RID: 5735 RVA: 0x0006132D File Offset: 0x0005F92D
			public uint AvailIn
			{
				get
				{
					return this._zStream.availIn;
				}
				set
				{
					this._zStream.availIn = value;
				}
			}

			// Token: 0x1700038B RID: 907
			// (get) Token: 0x06001668 RID: 5736 RVA: 0x0006133B File Offset: 0x0005F93B
			// (set) Token: 0x06001669 RID: 5737 RVA: 0x00061348 File Offset: 0x0005F948
			public IntPtr NextOut
			{
				get
				{
					return this._zStream.nextOut;
				}
				set
				{
					this._zStream.nextOut = value;
				}
			}

			// Token: 0x1700038C RID: 908
			// (get) Token: 0x0600166A RID: 5738 RVA: 0x00061356 File Offset: 0x0005F956
			// (set) Token: 0x0600166B RID: 5739 RVA: 0x00061363 File Offset: 0x0005F963
			public uint AvailOut
			{
				get
				{
					return this._zStream.availOut;
				}
				set
				{
					this._zStream.availOut = value;
				}
			}

			// Token: 0x0600166C RID: 5740 RVA: 0x00061371 File Offset: 0x0005F971
			private void EnsureNotDisposed()
			{
				if (this.InitializationState == ZLibNative.ZLibStreamHandle.State.Disposed)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
			}

			// Token: 0x0600166D RID: 5741 RVA: 0x0006138D File Offset: 0x0005F98D
			private void EnsureState(ZLibNative.ZLibStreamHandle.State requiredState)
			{
				if (this.InitializationState != requiredState)
				{
					throw new InvalidOperationException("InitializationState != " + requiredState.ToString());
				}
			}

			// Token: 0x0600166E RID: 5742 RVA: 0x000613B5 File Offset: 0x0005F9B5
			public ZLibNative.ErrorCode DeflateInit2_(ZLibNative.CompressionLevel level, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.NotInitialized);
				ZLibNative.ErrorCode result = Interop.zlib.DeflateInit2_(ref this._zStream, level, ZLibNative.CompressionMethod.Deflated, windowBits, memLevel, strategy);
				this._initializationState = ZLibNative.ZLibStreamHandle.State.InitializedForDeflate;
				return result;
			}

			// Token: 0x0600166F RID: 5743 RVA: 0x000613DE File Offset: 0x0005F9DE
			public ZLibNative.ErrorCode Deflate(ZLibNative.FlushCode flush)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForDeflate);
				return Interop.zlib.Deflate(ref this._zStream, flush);
			}

			// Token: 0x06001670 RID: 5744 RVA: 0x000613F9 File Offset: 0x0005F9F9
			public ZLibNative.ErrorCode DeflateEnd()
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForDeflate);
				ZLibNative.ErrorCode result = Interop.zlib.DeflateEnd(ref this._zStream);
				this._initializationState = ZLibNative.ZLibStreamHandle.State.Disposed;
				return result;
			}

			// Token: 0x06001671 RID: 5745 RVA: 0x0006141C File Offset: 0x0005FA1C
			public ZLibNative.ErrorCode InflateInit2_(int windowBits)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.NotInitialized);
				ZLibNative.ErrorCode result = Interop.zlib.InflateInit2_(ref this._zStream, windowBits);
				this._initializationState = ZLibNative.ZLibStreamHandle.State.InitializedForInflate;
				return result;
			}

			// Token: 0x06001672 RID: 5746 RVA: 0x00061440 File Offset: 0x0005FA40
			public ZLibNative.ErrorCode Inflate(ZLibNative.FlushCode flush)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForInflate);
				return Interop.zlib.Inflate(ref this._zStream, flush);
			}

			// Token: 0x06001673 RID: 5747 RVA: 0x0006145B File Offset: 0x0005FA5B
			public ZLibNative.ErrorCode InflateEnd()
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForInflate);
				ZLibNative.ErrorCode result = Interop.zlib.InflateEnd(ref this._zStream);
				this._initializationState = ZLibNative.ZLibStreamHandle.State.Disposed;
				return result;
			}

			// Token: 0x06001674 RID: 5748 RVA: 0x0006147E File Offset: 0x0005FA7E
			public string GetErrorMessage()
			{
				if (!(this._zStream.msg != ZLibNative.ZNullPtr))
				{
					return string.Empty;
				}
				return Marshal.PtrToStringAnsi(this._zStream.msg);
			}

			// Token: 0x040019E2 RID: 6626
			private ZLibNative.ZStream _zStream;

			// Token: 0x040019E3 RID: 6627
			private volatile ZLibNative.ZLibStreamHandle.State _initializationState;

			// Token: 0x02000337 RID: 823
			public enum State
			{
				// Token: 0x04001A96 RID: 6806
				NotInitialized,
				// Token: 0x04001A97 RID: 6807
				InitializedForDeflate,
				// Token: 0x04001A98 RID: 6808
				InitializedForInflate,
				// Token: 0x04001A99 RID: 6809
				Disposed
			}
		}

		// Token: 0x02000305 RID: 773
		internal struct ZStream
		{
			// Token: 0x040019E4 RID: 6628
			internal IntPtr nextIn;

			// Token: 0x040019E5 RID: 6629
			internal IntPtr nextOut;

			// Token: 0x040019E6 RID: 6630
			internal IntPtr msg;

			// Token: 0x040019E7 RID: 6631
			internal IntPtr state;

			// Token: 0x040019E8 RID: 6632
			internal uint availIn;

			// Token: 0x040019E9 RID: 6633
			internal uint availOut;
		}
	}
}
