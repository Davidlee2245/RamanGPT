using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200006A RID: 106
	internal sealed class SafeRightsManagementPubHandle : SafeHandle
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x000328B8 File Offset: 0x00030EB8
		private SafeRightsManagementPubHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000328C6 File Offset: 0x00030EC6
		internal SafeRightsManagementPubHandle(uint handle) : base((IntPtr)((long)((ulong)handle)), true)
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000329B0 File Offset: 0x00030FB0
		protected override bool ReleaseHandle()
		{
			int num = 0;
			if (!this.IsInvalid)
			{
				num = SafeNativeMethods.DRMClosePubHandle((uint)((int)this.handle));
				base.SetHandle(IntPtr.Zero);
			}
			return num >= 0;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00032912 File Offset: 0x00030F12
		public override bool IsInvalid
		{
			get
			{
				return this.handle.Equals(IntPtr.Zero);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x000329EA File Offset: 0x00030FEA
		internal static SafeRightsManagementPubHandle InvalidHandle
		{
			get
			{
				return SafeRightsManagementPubHandle._invalidHandle;
			}
		}

		// Token: 0x040008C5 RID: 2245
		private static readonly SafeRightsManagementPubHandle _invalidHandle = new SafeRightsManagementPubHandle(0U);
	}
}
