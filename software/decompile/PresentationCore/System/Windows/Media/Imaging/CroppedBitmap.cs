using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000887 RID: 2183
	public sealed class CroppedBitmap : BitmapSource, ISupportInitialize
	{
		// Token: 0x0600562A RID: 22058 RVA: 0x0014B560 File Offset: 0x00149B60
		public CroppedBitmap() : base(true)
		{
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x001A24B4 File Offset: 0x001A0AB4
		public CroppedBitmap(BitmapSource source, Int32Rect sourceRect) : base(true)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			this._bitmapInit.BeginInit();
			this.Source = source;
			this.SourceRect = sourceRect;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x001A0B5C File Offset: 0x0019F15C
		public void BeginInit()
		{
			base.WritePreamble();
			this._bitmapInit.BeginInit();
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x001A1D82 File Offset: 0x001A0382
		public void EndInit()
		{
			base.WritePreamble();
			this._bitmapInit.EndInit();
			this.IsValidForFinalizeCreation(true);
			this.FinalizeCreation();
		}

		// Token: 0x0600562E RID: 22062 RVA: 0x001A2500 File Offset: 0x001A0B00
		private void ClonePrequel(CroppedBitmap otherCroppedBitmap)
		{
			this.BeginInit();
		}

		// Token: 0x0600562F RID: 22063 RVA: 0x001A2508 File Offset: 0x001A0B08
		private void ClonePostscript(CroppedBitmap otherCroppedBitmap)
		{
			this.EndInit();
		}

		// Token: 0x06005630 RID: 22064 RVA: 0x001A2510 File Offset: 0x001A0B10
		internal override void FinalizeCreation()
		{
			this._bitmapInit.EnsureInitializedComplete();
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			Int32Rect sourceRect = this.SourceRect;
			BitmapSource source = this.Source;
			if (sourceRect.IsEmpty)
			{
				sourceRect.Width = source.PixelWidth;
				sourceRect.Height = source.PixelHeight;
			}
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				try
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapClipper(factoryMaker.ImagingFactoryPtr, out bitmapSourceSafeMILHandle));
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						HRESULT.Check(UnsafeNativeMethods.WICBitmapClipper.Initialize(bitmapSourceSafeMILHandle, source.WicSourceHandle, ref sourceRect));
					}
					base.WicSourceHandle = bitmapSourceSafeMILHandle;
					this._isSourceCached = source.IsSourceCached;
					bitmapSourceSafeMILHandle = null;
				}
				catch
				{
					this._bitmapInit.Reset();
					throw;
				}
				finally
				{
					if (bitmapSourceSafeMILHandle != null)
					{
						bitmapSourceSafeMILHandle.Close();
					}
				}
			}
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x06005631 RID: 22065 RVA: 0x001A2624 File Offset: 0x001A0C24
		private void SourcePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				BitmapSource bitmapSource = e.NewValue as BitmapSource;
				this._source = bitmapSource;
				base.RegisterDownloadEventSource(this._source);
				this._syncObject = ((bitmapSource != null) ? bitmapSource.SyncObject : this._bitmapInit);
			}
		}

		// Token: 0x06005632 RID: 22066 RVA: 0x001A2671 File Offset: 0x001A0C71
		internal override bool IsValidForFinalizeCreation(bool throwIfInvalid)
		{
			if (this.Source != null)
			{
				return true;
			}
			if (throwIfInvalid)
			{
				throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
				{
					"Source"
				}));
			}
			return false;
		}

		// Token: 0x06005633 RID: 22067 RVA: 0x001A269F File Offset: 0x001A0C9F
		private void SourceRectPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._sourceRect = (Int32Rect)e.NewValue;
			}
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x001A26BC File Offset: 0x001A0CBC
		private static object CoerceSource(DependencyObject d, object value)
		{
			CroppedBitmap croppedBitmap = (CroppedBitmap)d;
			if (!croppedBitmap._bitmapInit.IsInInit)
			{
				return croppedBitmap._source;
			}
			return value;
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x001A26E8 File Offset: 0x001A0CE8
		private static object CoerceSourceRect(DependencyObject d, object value)
		{
			CroppedBitmap croppedBitmap = (CroppedBitmap)d;
			if (!croppedBitmap._bitmapInit.IsInInit)
			{
				return croppedBitmap._sourceRect;
			}
			return value;
		}

		// Token: 0x06005636 RID: 22070 RVA: 0x001A2716 File Offset: 0x001A0D16
		public new CroppedBitmap Clone()
		{
			return (CroppedBitmap)base.Clone();
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x001A2723 File Offset: 0x001A0D23
		public new CroppedBitmap CloneCurrentValue()
		{
			return (CroppedBitmap)base.CloneCurrentValue();
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x001A2730 File Offset: 0x001A0D30
		private static void SourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			CroppedBitmap croppedBitmap = (CroppedBitmap)d;
			croppedBitmap.SourcePropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			croppedBitmap.PropertyChanged(CroppedBitmap.SourceProperty);
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x001A2770 File Offset: 0x001A0D70
		private static void SourceRectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			CroppedBitmap croppedBitmap = (CroppedBitmap)d;
			croppedBitmap.SourceRectPropertyChangedHook(e);
			croppedBitmap.PropertyChanged(CroppedBitmap.SourceRectProperty);
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x0600563A RID: 22074 RVA: 0x001A2789 File Offset: 0x001A0D89
		// (set) Token: 0x0600563B RID: 22075 RVA: 0x001A279B File Offset: 0x001A0D9B
		public BitmapSource Source
		{
			get
			{
				return (BitmapSource)base.GetValue(CroppedBitmap.SourceProperty);
			}
			set
			{
				base.SetValueInternal(CroppedBitmap.SourceProperty, value);
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x0600563C RID: 22076 RVA: 0x001A27A9 File Offset: 0x001A0DA9
		// (set) Token: 0x0600563D RID: 22077 RVA: 0x001A27BB File Offset: 0x001A0DBB
		public Int32Rect SourceRect
		{
			get
			{
				return (Int32Rect)base.GetValue(CroppedBitmap.SourceRectProperty);
			}
			set
			{
				base.SetValueInternal(CroppedBitmap.SourceRectProperty, value);
			}
		}

		// Token: 0x0600563E RID: 22078 RVA: 0x001A27CE File Offset: 0x001A0DCE
		protected override Freezable CreateInstanceCore()
		{
			return new CroppedBitmap();
		}

		// Token: 0x0600563F RID: 22079 RVA: 0x001A27D8 File Offset: 0x001A0DD8
		protected override void CloneCore(Freezable source)
		{
			CroppedBitmap otherCroppedBitmap = (CroppedBitmap)source;
			this.ClonePrequel(otherCroppedBitmap);
			base.CloneCore(source);
			this.ClonePostscript(otherCroppedBitmap);
		}

		// Token: 0x06005640 RID: 22080 RVA: 0x001A2804 File Offset: 0x001A0E04
		protected override void CloneCurrentValueCore(Freezable source)
		{
			CroppedBitmap otherCroppedBitmap = (CroppedBitmap)source;
			this.ClonePrequel(otherCroppedBitmap);
			base.CloneCurrentValueCore(source);
			this.ClonePostscript(otherCroppedBitmap);
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x001A2830 File Offset: 0x001A0E30
		protected override void GetAsFrozenCore(Freezable source)
		{
			CroppedBitmap otherCroppedBitmap = (CroppedBitmap)source;
			this.ClonePrequel(otherCroppedBitmap);
			base.GetAsFrozenCore(source);
			this.ClonePostscript(otherCroppedBitmap);
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x001A285C File Offset: 0x001A0E5C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			CroppedBitmap otherCroppedBitmap = (CroppedBitmap)source;
			this.ClonePrequel(otherCroppedBitmap);
			base.GetCurrentValueAsFrozenCore(source);
			this.ClonePostscript(otherCroppedBitmap);
		}

		// Token: 0x06005643 RID: 22083 RVA: 0x001A2888 File Offset: 0x001A0E88
		static CroppedBitmap()
		{
			Type typeFromHandle = typeof(CroppedBitmap);
			CroppedBitmap.SourceProperty = Animatable.RegisterProperty("Source", typeof(BitmapSource), typeFromHandle, null, new PropertyChangedCallback(CroppedBitmap.SourcePropertyChanged), null, false, new CoerceValueCallback(CroppedBitmap.CoerceSource));
			CroppedBitmap.SourceRectProperty = Animatable.RegisterProperty("SourceRect", typeof(Int32Rect), typeFromHandle, Int32Rect.Empty, new PropertyChangedCallback(CroppedBitmap.SourceRectPropertyChanged), null, false, new CoerceValueCallback(CroppedBitmap.CoerceSourceRect));
		}

		// Token: 0x04002FFC RID: 12284
		private BitmapSource _source;

		// Token: 0x04002FFD RID: 12285
		private Int32Rect _sourceRect;

		// Token: 0x04002FFE RID: 12286
		public static readonly DependencyProperty SourceProperty;

		// Token: 0x04002FFF RID: 12287
		public static readonly DependencyProperty SourceRectProperty;

		// Token: 0x04003000 RID: 12288
		internal static BitmapSource s_Source = null;

		// Token: 0x04003001 RID: 12289
		internal static Int32Rect s_SourceRect = Int32Rect.Empty;
	}
}
