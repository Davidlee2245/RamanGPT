using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000067 RID: 103
	internal sealed class SafeRightsManagementEnvironmentHandle : SafeHandle
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x000328B8 File Offset: 0x00030EB8
		private SafeRightsManagementEnvironmentHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000328C6 File Offset: 0x00030EC6
		internal SafeRightsManagementEnvironmentHandle(uint handle) : base((IntPtr)((long)((ulong)handle)), true)
		{
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000328D8 File Offset: 0x00030ED8
		protected override bool ReleaseHandle()
		{
			int num = 0;
			if (!this.IsInvalid)
			{
				num = SafeNativeMethods.DRMCloseEnvironmentHandle((uint)((int)this.handle));
				base.SetHandle(IntPtr.Zero);
			}
			return num >= 0;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00032912 File Offset: 0x00030F12
		public override bool IsInvalid
		{
			get
			{
				return this.handle.Equals(IntPtr.Zero);
			}
		}
	}
}
