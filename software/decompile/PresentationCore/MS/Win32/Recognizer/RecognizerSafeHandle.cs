using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using MS.Internal;

namespace MS.Win32.Recognizer
{
	// Token: 0x0200004F RID: 79
	internal class RecognizerSafeHandle : SafeHandle
	{
		// Token: 0x060000FD RID: 253 RVA: 0x00085BAF File Offset: 0x000841AF
		private RecognizerSafeHandle() : this(true)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00085BB8 File Offset: 0x000841B8
		private RecognizerSafeHandle(bool ownHandle) : base(IntPtr.Zero, ownHandle)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00085BC6 File Offset: 0x000841C6
		public override bool IsInvalid
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return base.IsClosed || this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00085BE2 File Offset: 0x000841E2
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected override bool ReleaseHandle()
		{
			return HRESULT.Succeeded(UnsafeNativeMethods.DestroyRecognizer(this.handle));
		}
	}
}
