using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000886 RID: 2182
	public sealed class TransformedBitmap : BitmapSource, ISupportInitialize
	{
		// Token: 0x0600560E RID: 22030 RVA: 0x0014B560 File Offset: 0x00149B60
		public TransformedBitmap() : base(true)
		{
		}

		// Token: 0x0600560F RID: 22031 RVA: 0x001A1CFC File Offset: 0x001A02FC
		public TransformedBitmap(BitmapSource source, Transform newTransform) : base(true)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (newTransform == null)
			{
				throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
				{
					"Transform"
				}));
			}
			if (!this.CheckTransform(newTransform))
			{
				throw new InvalidOperationException(SR.Get("Image_OnlyOrthogonal"));
			}
			this._bitmapInit.BeginInit();
			this.Source = source;
			this.Transform = newTransform;
			this._bitmapInit.EndInit();
			this.FinalizeCreation();
		}

		// Token: 0x06005610 RID: 22032 RVA: 0x001A0B5C File Offset: 0x0019F15C
		public void BeginInit()
		{
			base.WritePreamble();
			this._bitmapInit.BeginInit();
		}

		// Token: 0x06005611 RID: 22033 RVA: 0x001A1D82 File Offset: 0x001A0382
		public void EndInit()
		{
			base.WritePreamble();
			this._bitmapInit.EndInit();
			this.IsValidForFinalizeCreation(true);
			this.FinalizeCreation();
		}

		// Token: 0x06005612 RID: 22034 RVA: 0x001A1DA3 File Offset: 0x001A03A3
		private void ClonePrequel(TransformedBitmap otherTransformedBitmap)
		{
			this.BeginInit();
		}

		// Token: 0x06005613 RID: 22035 RVA: 0x001A1DAB File Offset: 0x001A03AB
		private void ClonePostscript(TransformedBitmap otherTransformedBitmap)
		{
			this.EndInit();
		}

		// Token: 0x06005614 RID: 22036 RVA: 0x001A1DB4 File Offset: 0x001A03B4
		internal bool CheckTransform(Transform newTransform)
		{
			Matrix value = newTransform.Value;
			bool result = false;
			if ((DoubleUtil.IsZero(value.M11) && DoubleUtil.IsZero(value.M22)) || (DoubleUtil.IsZero(value.M12) && DoubleUtil.IsZero(value.M21)))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06005615 RID: 22037 RVA: 0x001A1E08 File Offset: 0x001A0408
		internal void GetParamsFromTransform(Transform newTransform, out double scaleX, out double scaleY, out WICBitmapTransformOptions options)
		{
			Matrix value = newTransform.Value;
			if (DoubleUtil.IsZero(value.M12) && DoubleUtil.IsZero(value.M21))
			{
				scaleX = Math.Abs(value.M11);
				scaleY = Math.Abs(value.M22);
				options = WICBitmapTransformOptions.WICBitmapTransformRotate0;
				if (value.M11 < 0.0)
				{
					options |= WICBitmapTransformOptions.WICBitmapTransformFlipHorizontal;
				}
				if (value.M22 < 0.0)
				{
					options |= WICBitmapTransformOptions.WICBitmapTransformFlipVertical;
					return;
				}
			}
			else
			{
				scaleX = Math.Abs(value.M12);
				scaleY = Math.Abs(value.M21);
				options = WICBitmapTransformOptions.WICBitmapTransformRotate90;
				if (value.M12 < 0.0)
				{
					options |= WICBitmapTransformOptions.WICBitmapTransformFlipHorizontal;
				}
				if (value.M21 >= 0.0)
				{
					options |= WICBitmapTransformOptions.WICBitmapTransformFlipVertical;
				}
			}
		}

		// Token: 0x06005616 RID: 22038 RVA: 0x001A1EE4 File Offset: 0x001A04E4
		internal override void FinalizeCreation()
		{
			this._bitmapInit.EnsureInitializedComplete();
			BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = null;
			double num;
			double num2;
			WICBitmapTransformOptions wicbitmapTransformOptions;
			this.GetParamsFromTransform(this.Transform, out num, out num2, out wicbitmapTransformOptions);
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				try
				{
					IntPtr imagingFactoryPtr = factoryMaker.ImagingFactoryPtr;
					bitmapSourceSafeMILHandle = this._source.WicSourceHandle;
					if (!DoubleUtil.IsOne(num) || !DoubleUtil.IsOne(num2))
					{
						uint width = Math.Max(1U, (uint)(num * (double)this._source.PixelWidth + 0.5));
						uint height = Math.Max(1U, (uint)(num2 * (double)this._source.PixelHeight + 0.5));
						HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapScaler(imagingFactoryPtr, out bitmapSourceSafeMILHandle));
						object syncObject = this._syncObject;
						lock (syncObject)
						{
							HRESULT.Check(UnsafeNativeMethods.WICBitmapScaler.Initialize(bitmapSourceSafeMILHandle, this._source.WicSourceHandle, width, height, WICInterpolationMode.Fant));
						}
					}
					if (wicbitmapTransformOptions != WICBitmapTransformOptions.WICBitmapTransformRotate0)
					{
						bitmapSourceSafeMILHandle = BitmapSource.CreateCachedBitmap(null, bitmapSourceSafeMILHandle, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.Default, this._source.Palette);
						BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle2 = null;
						HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFlipRotator(imagingFactoryPtr, out bitmapSourceSafeMILHandle2));
						object syncObject = this._syncObject;
						lock (syncObject)
						{
							HRESULT.Check(UnsafeNativeMethods.WICBitmapFlipRotator.Initialize(bitmapSourceSafeMILHandle2, bitmapSourceSafeMILHandle, wicbitmapTransformOptions));
						}
						bitmapSourceSafeMILHandle = bitmapSourceSafeMILHandle2;
					}
					if (wicbitmapTransformOptions == WICBitmapTransformOptions.WICBitmapTransformRotate0 && DoubleUtil.IsOne(num) && DoubleUtil.IsOne(num2))
					{
						HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateBitmapFlipRotator(imagingFactoryPtr, out bitmapSourceSafeMILHandle));
						object syncObject = this._syncObject;
						lock (syncObject)
						{
							HRESULT.Check(UnsafeNativeMethods.WICBitmapFlipRotator.Initialize(bitmapSourceSafeMILHandle, this._source.WicSourceHandle, WICBitmapTransformOptions.WICBitmapTransformRotate0));
						}
					}
					base.WicSourceHandle = bitmapSourceSafeMILHandle;
					this._isSourceCached = this._source.IsSourceCached;
				}
				catch
				{
					this._bitmapInit.Reset();
					throw;
				}
			}
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
		}

		// Token: 0x06005617 RID: 22039 RVA: 0x001A2140 File Offset: 0x001A0740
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

		// Token: 0x06005618 RID: 22040 RVA: 0x001A2190 File Offset: 0x001A0790
		internal override bool IsValidForFinalizeCreation(bool throwIfInvalid)
		{
			if (this.Source == null)
			{
				if (throwIfInvalid)
				{
					throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
					{
						"Source"
					}));
				}
				return false;
			}
			else
			{
				Transform transform = this.Transform;
				if (transform == null)
				{
					if (throwIfInvalid)
					{
						throw new InvalidOperationException(SR.Get("Image_NoArgument", new object[]
						{
							"Transform"
						}));
					}
					return false;
				}
				else
				{
					if (this.CheckTransform(transform))
					{
						return true;
					}
					if (throwIfInvalid)
					{
						throw new InvalidOperationException(SR.Get("Image_OnlyOrthogonal"));
					}
					return false;
				}
			}
		}

		// Token: 0x06005619 RID: 22041 RVA: 0x001A2214 File Offset: 0x001A0814
		private void TransformPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if (!e.IsASubPropertyChange)
			{
				this._transform = (e.NewValue as Transform);
			}
		}

		// Token: 0x0600561A RID: 22042 RVA: 0x001A2234 File Offset: 0x001A0834
		private static object CoerceSource(DependencyObject d, object value)
		{
			TransformedBitmap transformedBitmap = (TransformedBitmap)d;
			if (!transformedBitmap._bitmapInit.IsInInit)
			{
				return transformedBitmap._source;
			}
			return value;
		}

		// Token: 0x0600561B RID: 22043 RVA: 0x001A2260 File Offset: 0x001A0860
		private static object CoerceTransform(DependencyObject d, object value)
		{
			TransformedBitmap transformedBitmap = (TransformedBitmap)d;
			if (!transformedBitmap._bitmapInit.IsInInit)
			{
				return transformedBitmap._transform;
			}
			return value;
		}

		// Token: 0x0600561C RID: 22044 RVA: 0x001A2289 File Offset: 0x001A0889
		public new TransformedBitmap Clone()
		{
			return (TransformedBitmap)base.Clone();
		}

		// Token: 0x0600561D RID: 22045 RVA: 0x001A2296 File Offset: 0x001A0896
		public new TransformedBitmap CloneCurrentValue()
		{
			return (TransformedBitmap)base.CloneCurrentValue();
		}

		// Token: 0x0600561E RID: 22046 RVA: 0x001A22A4 File Offset: 0x001A08A4
		private static void SourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TransformedBitmap transformedBitmap = (TransformedBitmap)d;
			transformedBitmap.SourcePropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			transformedBitmap.PropertyChanged(TransformedBitmap.SourceProperty);
		}

		// Token: 0x0600561F RID: 22047 RVA: 0x001A22E4 File Offset: 0x001A08E4
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TransformedBitmap transformedBitmap = (TransformedBitmap)d;
			transformedBitmap.TransformPropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			transformedBitmap.PropertyChanged(TransformedBitmap.TransformProperty);
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06005620 RID: 22048 RVA: 0x001A2324 File Offset: 0x001A0924
		// (set) Token: 0x06005621 RID: 22049 RVA: 0x001A2336 File Offset: 0x001A0936
		public BitmapSource Source
		{
			get
			{
				return (BitmapSource)base.GetValue(TransformedBitmap.SourceProperty);
			}
			set
			{
				base.SetValueInternal(TransformedBitmap.SourceProperty, value);
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06005622 RID: 22050 RVA: 0x001A2344 File Offset: 0x001A0944
		// (set) Token: 0x06005623 RID: 22051 RVA: 0x001A2356 File Offset: 0x001A0956
		public Transform Transform
		{
			get
			{
				return (Transform)base.GetValue(TransformedBitmap.TransformProperty);
			}
			set
			{
				base.SetValueInternal(TransformedBitmap.TransformProperty, value);
			}
		}

		// Token: 0x06005624 RID: 22052 RVA: 0x001A2364 File Offset: 0x001A0964
		protected override Freezable CreateInstanceCore()
		{
			return new TransformedBitmap();
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x001A236C File Offset: 0x001A096C
		protected override void CloneCore(Freezable source)
		{
			TransformedBitmap otherTransformedBitmap = (TransformedBitmap)source;
			this.ClonePrequel(otherTransformedBitmap);
			base.CloneCore(source);
			this.ClonePostscript(otherTransformedBitmap);
		}

		// Token: 0x06005626 RID: 22054 RVA: 0x001A2398 File Offset: 0x001A0998
		protected override void CloneCurrentValueCore(Freezable source)
		{
			TransformedBitmap otherTransformedBitmap = (TransformedBitmap)source;
			this.ClonePrequel(otherTransformedBitmap);
			base.CloneCurrentValueCore(source);
			this.ClonePostscript(otherTransformedBitmap);
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x001A23C4 File Offset: 0x001A09C4
		protected override void GetAsFrozenCore(Freezable source)
		{
			TransformedBitmap otherTransformedBitmap = (TransformedBitmap)source;
			this.ClonePrequel(otherTransformedBitmap);
			base.GetAsFrozenCore(source);
			this.ClonePostscript(otherTransformedBitmap);
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x001A23F0 File Offset: 0x001A09F0
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			TransformedBitmap otherTransformedBitmap = (TransformedBitmap)source;
			this.ClonePrequel(otherTransformedBitmap);
			base.GetCurrentValueAsFrozenCore(source);
			this.ClonePostscript(otherTransformedBitmap);
		}

		// Token: 0x06005629 RID: 22057 RVA: 0x001A241C File Offset: 0x001A0A1C
		static TransformedBitmap()
		{
			Type typeFromHandle = typeof(TransformedBitmap);
			TransformedBitmap.SourceProperty = Animatable.RegisterProperty("Source", typeof(BitmapSource), typeFromHandle, null, new PropertyChangedCallback(TransformedBitmap.SourcePropertyChanged), null, false, new CoerceValueCallback(TransformedBitmap.CoerceSource));
			TransformedBitmap.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform), typeFromHandle, Transform.Identity, new PropertyChangedCallback(TransformedBitmap.TransformPropertyChanged), null, false, new CoerceValueCallback(TransformedBitmap.CoerceTransform));
		}

		// Token: 0x04002FF6 RID: 12278
		private BitmapSource _source;

		// Token: 0x04002FF7 RID: 12279
		private Transform _transform;

		// Token: 0x04002FF8 RID: 12280
		public static readonly DependencyProperty SourceProperty;

		// Token: 0x04002FF9 RID: 12281
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04002FFA RID: 12282
		internal static BitmapSource s_Source = null;

		// Token: 0x04002FFB RID: 12283
		internal static Transform s_Transform = Transform.Identity;
	}
}
