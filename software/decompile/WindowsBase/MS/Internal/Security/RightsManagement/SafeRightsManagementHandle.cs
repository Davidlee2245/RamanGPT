using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000068 RID: 104
	internal sealed class SafeRightsManagementHandle : SafeHandle
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x000328B8 File Offset: 0x00030EB8
		private SafeRightsManagementHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000328C6 File Offset: 0x00030EC6
		internal SafeRightsManagementHandle(uint handle) : base((IntPtr)((long)((ulong)handle)), true)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00032924 File Offset: 0x00030F24
		protected override bool ReleaseHandle()
		{
			int num = 0;
			if (!this.IsInvalid)
			{
				num = SafeNativeMethods.DRMCloseHandle((uint)((int)this.handle));
				base.SetHandle(IntPtr.Zero);
			}
			return num >= 0;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00032912 File Offset: 0x00030F12
		public override bool IsInvalid
		{
			get
			{
				return this.handle.Equals(IntPtr.Zero);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0003295E File Offset: 0x00030F5E
		internal static SafeRightsManagementHandle InvalidHandle
		{
			get
			{
				return SafeRightsManagementHandle._invalidHandle;
			}
		}

		// Token: 0x040008C4 RID: 2244
		private static readonly SafeRightsManagementHandle _invalidHandle = new SafeRightsManagementHandle(0U);
	}
}
