using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x020005AE RID: 1454
	internal class BitmapInitialize : ISupportInitialize
	{
		// Token: 0x06003A57 RID: 14935 RVA: 0x00150D8E File Offset: 0x0014F38E
		public void BeginInit()
		{
			if (this.IsInitAtLeastOnce)
			{
				throw new InvalidOperationException(SR.Get("Image_OnlyOneInit", null));
			}
			if (this.IsInInit)
			{
				throw new InvalidOperationException(SR.Get("Image_InInitialize", null));
			}
			this._inInit = true;
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x00150DC9 File Offset: 0x0014F3C9
		public void EndInit()
		{
			if (!this.IsInInit)
			{
				throw new InvalidOperationException(SR.Get("Image_EndInitWithoutBeginInit", null));
			}
			this._inInit = false;
			this._isInitialized = true;
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x00150DF2 File Offset: 0x0014F3F2
		public void SetPrologue()
		{
			if (!this.IsInInit)
			{
				throw new InvalidOperationException(SR.Get("Image_SetPropertyOutsideBeginEndInit", null));
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06003A5A RID: 14938 RVA: 0x00150E0D File Offset: 0x0014F40D
		public bool IsInInit
		{
			get
			{
				return this._inInit;
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06003A5B RID: 14939 RVA: 0x00150E15 File Offset: 0x0014F415
		public bool IsInitAtLeastOnce
		{
			get
			{
				return this._isInitialized;
			}
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x00150E1D File Offset: 0x0014F41D
		public void EnsureInitializedComplete()
		{
			if (this.IsInInit)
			{
				throw new InvalidOperationException(SR.Get("Image_InitializationIncomplete", null));
			}
			if (!this.IsInitAtLeastOnce)
			{
				throw new InvalidOperationException(SR.Get("Image_NotInitialized", null));
			}
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x00150E51 File Offset: 0x0014F451
		public void Reset()
		{
			this._inInit = false;
			this._isInitialized = false;
		}

		// Token: 0x0400264E RID: 9806
		private bool _inInit;

		// Token: 0x0400264F RID: 9807
		private bool _isInitialized;
	}
}
