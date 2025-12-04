using System;
using System.Collections.Generic;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200086A RID: 2154
	public sealed class BitmapPalette : DispatcherObject
	{
		// Token: 0x0600549C RID: 21660 RVA: 0x0019CB3E File Offset: 0x0019B13E
		private BitmapPalette()
		{
		}

		// Token: 0x0600549D RID: 21661 RVA: 0x0019CB58 File Offset: 0x0019B158
		public BitmapPalette(IList<Color> colors)
		{
			if (colors == null)
			{
				throw new ArgumentNullException("colors");
			}
			int count = colors.Count;
			if (count < 1 || count > 256)
			{
				throw new InvalidOperationException(SR.Get("Image_PaletteZeroColors", null));
			}
			Color[] array = new Color[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = colors[i];
			}
			this._colors = new PartialList<Color>(array);
			this._palette = BitmapPalette.CreateInternalPalette();
			this.UpdateUnmanaged();
		}

		// Token: 0x0600549E RID: 21662 RVA: 0x0019CBEC File Offset: 0x0019B1EC
		public BitmapPalette(BitmapSource bitmapSource, int maxColorCount)
		{
			if (bitmapSource == null)
			{
				throw new ArgumentNullException("bitmapSource");
			}
			SafeMILHandle wicSourceHandle = bitmapSource.WicSourceHandle;
			this._palette = BitmapPalette.CreateInternalPalette();
			object syncObject = bitmapSource.SyncObject;
			lock (syncObject)
			{
				HRESULT.Check(UnsafeNativeMethods.WICPalette.InitializeFromBitmap(this._palette, wicSourceHandle, maxColorCount, false));
			}
			this.UpdateManaged();
		}

		// Token: 0x0600549F RID: 21663 RVA: 0x0019CC78 File Offset: 0x0019B278
		internal BitmapPalette(WICPaletteType paletteType, bool addtransparentColor)
		{
			if (paletteType - WICPaletteType.WICPaletteTypeFixedBW > 10)
			{
				throw new ArgumentException(SR.Get("Image_PaletteFixedType", new object[]
				{
					paletteType
				}));
			}
			this._palette = BitmapPalette.CreateInternalPalette();
			HRESULT.Check(UnsafeNativeMethods.WICPalette.InitializePredefined(this._palette, paletteType, addtransparentColor));
			this.UpdateManaged();
		}

		// Token: 0x060054A0 RID: 21664 RVA: 0x0019CCE4 File Offset: 0x0019B2E4
		internal BitmapPalette(SafeMILHandle unmanagedPalette)
		{
			this._palette = unmanagedPalette;
			this.UpdateManaged();
		}

		// Token: 0x060054A1 RID: 21665 RVA: 0x0019CD0C File Offset: 0x0019B30C
		internal static BitmapPalette CreateFromBitmapSource(BitmapSource source)
		{
			SafeMILHandle wicSourceHandle = source.WicSourceHandle;
			SafeMILHandle safeMILHandle = BitmapPalette.CreateInternalPalette();
			object syncObject = source.SyncObject;
			lock (syncObject)
			{
				if (UnsafeNativeMethods.WICBitmapSource.CopyPalette(wicSourceHandle, safeMILHandle) != 0)
				{
					return null;
				}
			}
			WICPaletteType wicpaletteType;
			HRESULT.Check(UnsafeNativeMethods.WICPalette.GetType(safeMILHandle, out wicpaletteType));
			bool hasAlpha;
			HRESULT.Check(UnsafeNativeMethods.WICPalette.HasAlpha(safeMILHandle, out hasAlpha));
			BitmapPalette result;
			if (wicpaletteType == WICPaletteType.WICPaletteTypeCustom || wicpaletteType == WICPaletteType.WICPaletteTypeOptimal)
			{
				result = new BitmapPalette(safeMILHandle);
			}
			else
			{
				result = BitmapPalettes.FromMILPaletteType(wicpaletteType, hasAlpha);
			}
			return result;
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x060054A2 RID: 21666 RVA: 0x0019CDA0 File Offset: 0x0019B3A0
		public IList<Color> Colors
		{
			get
			{
				return this._colors;
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x060054A3 RID: 21667 RVA: 0x0019CDA8 File Offset: 0x0019B3A8
		internal SafeMILHandle InternalPalette
		{
			get
			{
				if (this._palette == null || this._palette.IsInvalid)
				{
					this._palette = BitmapPalette.CreateInternalPalette();
				}
				return this._palette;
			}
		}

		// Token: 0x060054A4 RID: 21668 RVA: 0x0019CDD0 File Offset: 0x0019B3D0
		internal static bool DoesPaletteHaveAlpha(BitmapPalette palette)
		{
			if (palette != null)
			{
				foreach (Color color in palette.Colors)
				{
					if (color.A != 255)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060054A5 RID: 21669 RVA: 0x0019CE30 File Offset: 0x0019B430
		internal static SafeMILHandle CreateInternalPalette()
		{
			SafeMILHandle result = null;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreatePalette(factoryMaker.ImagingFactoryPtr, out result));
			}
			return result;
		}

		// Token: 0x060054A6 RID: 21670 RVA: 0x0019CE74 File Offset: 0x0019B474
		private unsafe void UpdateUnmanaged()
		{
			int num = Math.Min(256, this._colors.Count);
			BitmapPalette.ImagePaletteColor[] array = new BitmapPalette.ImagePaletteColor[num];
			for (int i = 0; i < num; i++)
			{
				Color color = this._colors[i];
				array[i].B = color.B;
				array[i].G = color.G;
				array[i].R = color.R;
				array[i].A = color.A;
			}
			BitmapPalette.ImagePaletteColor[] array2;
			void* value;
			if ((array2 = array) == null || array2.Length == 0)
			{
				value = null;
			}
			else
			{
				value = (void*)(&array2[0]);
			}
			HRESULT.Check(UnsafeNativeMethods.WICPalette.InitializeCustom(this._palette, (IntPtr)value, num));
			array2 = null;
		}

		// Token: 0x060054A7 RID: 21671 RVA: 0x0019CF3C File Offset: 0x0019B53C
		private unsafe void UpdateManaged()
		{
			int num = 0;
			int num2 = 0;
			HRESULT.Check(UnsafeNativeMethods.WICPalette.GetColorCount(this._palette, out num));
			List<Color> list = new List<Color>();
			if (num < 1 || num > 256)
			{
				throw new InvalidOperationException(SR.Get("Image_PaletteZeroColors", null));
			}
			BitmapPalette.ImagePaletteColor[] array = new BitmapPalette.ImagePaletteColor[num];
			BitmapPalette.ImagePaletteColor[] array2;
			void* value;
			if ((array2 = array) == null || array2.Length == 0)
			{
				value = null;
			}
			else
			{
				value = (void*)(&array2[0]);
			}
			HRESULT.Check(UnsafeNativeMethods.WICPalette.GetColors(this._palette, num, (IntPtr)value, out num2));
			array2 = null;
			for (int i = 0; i < num; i++)
			{
				BitmapPalette.ImagePaletteColor imagePaletteColor = array[i];
				list.Add(Color.FromArgb(imagePaletteColor.A, imagePaletteColor.R, imagePaletteColor.G, imagePaletteColor.B));
			}
			this._colors = new PartialList<Color>(list);
		}

		// Token: 0x04002F5D RID: 12125
		private SafeMILHandle _palette;

		// Token: 0x04002F5E RID: 12126
		private IList<Color> _colors = new PartialList<Color>(new List<Color>());

		// Token: 0x02000891 RID: 2193
		private struct ImagePaletteColor
		{
			// Token: 0x04003023 RID: 12323
			public byte B;

			// Token: 0x04003024 RID: 12324
			public byte G;

			// Token: 0x04003025 RID: 12325
			public byte R;

			// Token: 0x04003026 RID: 12326
			public byte A;
		}
	}
}
