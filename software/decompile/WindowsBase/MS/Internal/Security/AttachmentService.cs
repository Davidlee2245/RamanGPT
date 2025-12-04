using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MS.Internal.WindowsBase;

namespace MS.Internal.Security
{
	// Token: 0x02000066 RID: 102
	[FriendAccessAllowed]
	internal sealed class AttachmentService : IDisposable
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x000327C4 File Offset: 0x00030DC4
		private AttachmentService()
		{
			this._native = (AttachmentService.ISecuritySuppressedIAttachmentExecute)new AttachmentService.AttachmentServices();
			this._native.SetClientGuid(ref this._clientId);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00032800 File Offset: 0x00030E00
		internal static void SaveWithUI(IntPtr parent, Uri source, Uri target)
		{
			using (AttachmentService attachmentService = new AttachmentService())
			{
				AttachmentService.ISecuritySuppressedIAttachmentExecute native = attachmentService._native;
				native.SetSource(source.OriginalString);
				native.SetLocalPath(target.LocalPath);
				native.SaveWithUI(parent);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00032858 File Offset: 0x00030E58
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00032867 File Offset: 0x00030E67
		private void Dispose(bool disposing)
		{
			if (disposing && this._native != null)
			{
				Marshal.ReleaseComObject(this._native);
				this._native = null;
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00032888 File Offset: 0x00030E88
		~AttachmentService()
		{
			this.Dispose(true);
		}

		// Token: 0x040008C2 RID: 2242
		private AttachmentService.ISecuritySuppressedIAttachmentExecute _native;

		// Token: 0x040008C3 RID: 2243
		private readonly Guid _clientId = new Guid("{D5734190-005C-4d76-B0DD-2FA89BE0B622}");

		// Token: 0x020002DE RID: 734
		[Guid("4125DD96-E03A-4103-8F70-E0597D803B9C")]
		[ComImport]
		private class AttachmentServices
		{
			// Token: 0x06001561 RID: 5473
			[MethodImpl(MethodImplOptions.InternalCall)]
			public extern AttachmentServices();
		}

		// Token: 0x020002DF RID: 735
		[Guid("73DB1241-1E85-4581-8E4F-A81E1D0F8C57")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		private interface ISecuritySuppressedIAttachmentExecute
		{
			// Token: 0x06001562 RID: 5474
			int SetClientTitle(string pszTitle);

			// Token: 0x06001563 RID: 5475
			int SetClientGuid(ref Guid guid);

			// Token: 0x06001564 RID: 5476
			int SetLocalPath(string pszLocalPath);

			// Token: 0x06001565 RID: 5477
			int SetFileName(string pszFileName);

			// Token: 0x06001566 RID: 5478
			int SetSource(string pszSource);

			// Token: 0x06001567 RID: 5479
			int SetReferrer(string pszReferrer);

			// Token: 0x06001568 RID: 5480
			int CheckPolicy();

			// Token: 0x06001569 RID: 5481
			int Prompt(IntPtr hwnd, AttachmentService.ATTACHMENT_PROMPT prompt, out AttachmentService.ATTACHMENT_ACTION paction);

			// Token: 0x0600156A RID: 5482
			int Save();

			// Token: 0x0600156B RID: 5483
			int Execute(IntPtr hwnd, string pszVerb, out IntPtr phProcess);

			// Token: 0x0600156C RID: 5484
			int SaveWithUI(IntPtr hwnd);

			// Token: 0x0600156D RID: 5485
			int ClearClientState();
		}

		// Token: 0x020002E0 RID: 736
		private enum ATTACHMENT_PROMPT
		{
			// Token: 0x04001979 RID: 6521
			ATTACHMENT_PROMPT_NONE,
			// Token: 0x0400197A RID: 6522
			ATTACHMENT_PROMPT_SAVE,
			// Token: 0x0400197B RID: 6523
			ATTACHMENT_PROMPT_EXEC,
			// Token: 0x0400197C RID: 6524
			ATTACHMENT_PROMPT_EXEC_OR_SAVE
		}

		// Token: 0x020002E1 RID: 737
		private enum ATTACHMENT_ACTION
		{
			// Token: 0x0400197E RID: 6526
			ATTACHMENT_ACTION_CANCEL,
			// Token: 0x0400197F RID: 6527
			ATTACHMENT_ACTION_SAVE,
			// Token: 0x04001980 RID: 6528
			ATTACHMENT_ACTION_EXEC
		}
	}
}
