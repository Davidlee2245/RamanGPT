using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200006B RID: 107
	internal sealed class SafeRightsManagementSessionHandle : SafeHandle
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x000328B8 File Offset: 0x00030EB8
		private SafeRightsManagementSessionHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000328C6 File Offset: 0x00030EC6
		internal SafeRightsManagementSessionHandle(uint handle) : base((IntPtr)((long)((ulong)handle)), true)
		{
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00032A00 File Offset: 0x00031000
		protected override bool ReleaseHandle()
		{
			int num = 0;
			if (!this.IsInvalid)
			{
				num = SafeNativeMethods.DRMCloseSession((uint)((int)this.handle));
				base.SetHandle(IntPtr.Zero);
			}
			return num >= 0;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00032912 File Offset: 0x00030F12
		public override bool IsInvalid
		{
			get
			{
				return this.handle.Equals(IntPtr.Zero);
			}
		}
	}
}
