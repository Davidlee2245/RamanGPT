using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using MS.Internal;

namespace MS.Win32.Recognizer
{
	// Token: 0x02000050 RID: 80
	internal class ContextSafeHandle : SafeHandle
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00085BF4 File Offset: 0x000841F4
		private ContextSafeHandle() : this(true)
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00085BB8 File Offset: 0x000841B8
		private ContextSafeHandle(bool ownHandle) : base(IntPtr.Zero, ownHandle)
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00085BC6 File Offset: 0x000841C6
		public override bool IsInvalid
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return base.IsClosed || this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00085BFD File Offset: 0x000841FD
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected override bool ReleaseHandle()
		{
			int hr = UnsafeNativeMethods.DestroyContext(this.handle);
			this._recognizerHandle = null;
			return HRESULT.Succeeded(hr);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00085C16 File Offset: 0x00084216
		internal void AddReferenceOnRecognizer(RecognizerSafeHandle handle)
		{
			this._recognizerHandle = handle;
		}

		// Token: 0x040000E0 RID: 224
		private RecognizerSafeHandle _recognizerHandle;
	}
}
