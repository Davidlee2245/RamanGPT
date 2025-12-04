using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000069 RID: 105
	internal sealed class SafeRightsManagementQueryHandle : SafeHandle
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x000328B8 File Offset: 0x00030EB8
		private SafeRightsManagementQueryHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x000328C6 File Offset: 0x00030EC6
		internal SafeRightsManagementQueryHandle(uint handle) : base((IntPtr)((long)((ulong)handle)), true)
		{
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00032974 File Offset: 0x00030F74
		protected override bool ReleaseHandle()
		{
			int num = 0;
			if (!this.IsInvalid)
			{
				num = SafeNativeMethods.DRMCloseQueryHandle((uint)((int)this.handle));
				base.SetHandle(IntPtr.Zero);
			}
			return num >= 0;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00032912 File Offset: 0x00030F12
		public override bool IsInvalid
		{
			get
			{
				return this.handle.Equals(IntPtr.Zero);
			}
		}
	}
}
