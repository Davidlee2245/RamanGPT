using System;
using System.Windows.Media.TextFormatting;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020002AB RID: 683
	[FriendAccessAllowed]
	internal sealed class TextPenaltyModule : IDisposable
	{
		// Token: 0x06001D97 RID: 7575 RVA: 0x000E12D0 File Offset: 0x000DF8D0
		internal TextPenaltyModule(SecurityCriticalDataForSet<IntPtr> ploc)
		{
			IntPtr value;
			LsErr lsErr = UnsafeNativeMethods.LoAcquirePenaltyModule(ploc.Value, out value);
			if (lsErr != LsErr.None)
			{
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("AcquirePenaltyModuleFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
			this._ploPenaltyModule.Value = value;
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x000E1320 File Offset: 0x000DF920
		~TextPenaltyModule()
		{
			this.Dispose(false);
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x000E1350 File Offset: 0x000DF950
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x000E1360 File Offset: 0x000DF960
		private void Dispose(bool disposing)
		{
			if (this._ploPenaltyModule.Value != IntPtr.Zero)
			{
				UnsafeNativeMethods.LoDisposePenaltyModule(this._ploPenaltyModule.Value);
				this._ploPenaltyModule.Value = IntPtr.Zero;
				this._isDisposed = true;
				GC.KeepAlive(this);
			}
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000E13B4 File Offset: 0x000DF9B4
		internal IntPtr DangerousGetHandle()
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException(SR.Get("TextPenaltyModuleHasBeenDisposed"));
			}
			IntPtr result;
			LsErr lsErr = UnsafeNativeMethods.LoGetPenaltyModuleInternalHandle(this._ploPenaltyModule.Value, out result);
			if (lsErr != LsErr.None)
			{
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("GetPenaltyModuleHandleFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
			GC.KeepAlive(this);
			return result;
		}

		// Token: 0x040013E5 RID: 5093
		private SecurityCriticalDataForSet<IntPtr> _ploPenaltyModule;

		// Token: 0x040013E6 RID: 5094
		private bool _isDisposed;
	}
}
