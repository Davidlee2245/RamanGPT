using System;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200020A RID: 522
	public sealed class TextLineBreak : IDisposable
	{
		// Token: 0x06001958 RID: 6488 RVA: 0x000D10E5 File Offset: 0x000CF6E5
		internal TextLineBreak(TextModifierScope currentScope, SecurityCriticalDataForSet<IntPtr> breakRecord)
		{
			this._currentScope = currentScope;
			this._breakRecord = breakRecord;
			if (breakRecord.Value == IntPtr.Zero)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x000D1114 File Offset: 0x000CF714
		~TextLineBreak()
		{
			this.DisposeInternal(true);
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x000D1144 File Offset: 0x000CF744
		public void Dispose()
		{
			this.DisposeInternal(false);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x000D1154 File Offset: 0x000CF754
		public TextLineBreak Clone()
		{
			IntPtr zero = IntPtr.Zero;
			if (this._breakRecord.Value != IntPtr.Zero)
			{
				LsErr lsErr = UnsafeNativeMethods.LoCloneBreakRecord(this._breakRecord.Value, out zero);
				if (lsErr != LsErr.None)
				{
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("CloneBreakRecordFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
			}
			return new TextLineBreak(this._currentScope, new SecurityCriticalDataForSet<IntPtr>(zero));
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x000D11C4 File Offset: 0x000CF7C4
		private void DisposeInternal(bool finalizing)
		{
			if (this._breakRecord.Value != IntPtr.Zero)
			{
				UnsafeNativeMethods.LoDisposeBreakRecord(this._breakRecord.Value, finalizing);
				this._breakRecord.Value = IntPtr.Zero;
				GC.KeepAlive(this);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x000D1210 File Offset: 0x000CF810
		internal TextModifierScope TextModifierScope
		{
			get
			{
				return this._currentScope;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x000D1218 File Offset: 0x000CF818
		internal SecurityCriticalDataForSet<IntPtr> BreakRecord
		{
			get
			{
				return this._breakRecord;
			}
		}

		// Token: 0x04000F93 RID: 3987
		private TextModifierScope _currentScope;

		// Token: 0x04000F94 RID: 3988
		private SecurityCriticalDataForSet<IntPtr> _breakRecord;
	}
}
