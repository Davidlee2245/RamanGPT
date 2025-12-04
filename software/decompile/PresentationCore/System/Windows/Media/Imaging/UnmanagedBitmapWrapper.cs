using System;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000877 RID: 2167
	internal sealed class UnmanagedBitmapWrapper : BitmapSource
	{
		// Token: 0x0600551D RID: 21789 RVA: 0x0019E35B File Offset: 0x0019C95B
		public UnmanagedBitmapWrapper(BitmapSourceSafeMILHandle bitmapSource) : base(true)
		{
			this._bitmapInit.BeginInit();
			base.WicSourceHandle = bitmapSource;
			this._bitmapInit.EndInit();
			this.UpdateCachedSettings();
		}

		// Token: 0x0600551E RID: 21790 RVA: 0x0019E387 File Offset: 0x0019C987
		internal UnmanagedBitmapWrapper(bool initialize) : base(true)
		{
			if (initialize)
			{
				this._bitmapInit.BeginInit();
				this._bitmapInit.EndInit();
			}
		}

		// Token: 0x0600551F RID: 21791 RVA: 0x0019E3A9 File Offset: 0x0019C9A9
		protected override Freezable CreateInstanceCore()
		{
			return new UnmanagedBitmapWrapper(false);
		}

		// Token: 0x06005520 RID: 21792 RVA: 0x0019E3B1 File Offset: 0x0019C9B1
		private void CopyCommon(UnmanagedBitmapWrapper sourceBitmap)
		{
			this._bitmapInit.BeginInit();
			this._bitmapInit.EndInit();
		}

		// Token: 0x06005521 RID: 21793 RVA: 0x0019E3CC File Offset: 0x0019C9CC
		protected override void CloneCore(Freezable sourceFreezable)
		{
			UnmanagedBitmapWrapper sourceBitmap = (UnmanagedBitmapWrapper)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x0019E3F0 File Offset: 0x0019C9F0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			UnmanagedBitmapWrapper sourceBitmap = (UnmanagedBitmapWrapper)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x0019E414 File Offset: 0x0019CA14
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			UnmanagedBitmapWrapper sourceBitmap = (UnmanagedBitmapWrapper)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x0019E438 File Offset: 0x0019CA38
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			UnmanagedBitmapWrapper sourceBitmap = (UnmanagedBitmapWrapper)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmap);
		}
	}
}
