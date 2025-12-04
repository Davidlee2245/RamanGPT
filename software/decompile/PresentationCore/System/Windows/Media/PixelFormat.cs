using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005AC RID: 1452
	[TypeConverter(typeof(PixelFormatConverter))]
	[Serializable]
	public struct PixelFormat : IEquatable<PixelFormat>
	{
		// Token: 0x06003A34 RID: 14900 RVA: 0x0014FBB4 File Offset: 0x0014E1B4
		internal unsafe PixelFormat(Guid guidPixelFormat)
		{
			Guid wicpixelFormatDontCare = WICPixelFormatGUIDs.WICPixelFormatDontCare;
			byte* ptr = (byte*)(&guidPixelFormat);
			byte* ptr2 = (byte*)(&wicpixelFormatDontCare);
			int num = 15;
			bool flag = true;
			for (int i = 0; i < num; i++)
			{
				if (ptr[i] != ptr2[i])
				{
					flag = false;
					break;
				}
			}
			if (flag && ptr[num] <= 28)
			{
				this._format = (PixelFormatEnum)ptr[num];
			}
			else
			{
				this._format = PixelFormatEnum.Default;
			}
			this._flags = (PixelFormat.GetPixelFormatFlagsFromEnum(this._format) | PixelFormat.GetPixelFormatFlagsFromGuid(guidPixelFormat));
			this._bitsPerPixel = PixelFormat.GetBitsPerPixelFromEnum(this._format);
			this._guidFormat = new SecurityCriticalDataForSet<Guid>(guidPixelFormat);
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x0014FC4A File Offset: 0x0014E24A
		internal PixelFormat(PixelFormatEnum format)
		{
			this._format = format;
			this._flags = PixelFormat.GetPixelFormatFlagsFromEnum(format);
			this._bitsPerPixel = PixelFormat.GetBitsPerPixelFromEnum(format);
			this._guidFormat = new SecurityCriticalDataForSet<Guid>(PixelFormat.GetGuidFromFormat(format));
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x0014FC7C File Offset: 0x0014E27C
		internal PixelFormat(string pixelFormatString)
		{
			if (pixelFormatString == null)
			{
				throw new ArgumentNullException("pixelFormatString");
			}
			string text = pixelFormatString.ToUpper(CultureInfo.InvariantCulture);
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			PixelFormatEnum pixelFormatEnum;
			if (num <= 1762844733U)
			{
				if (num <= 574174817U)
				{
					if (num <= 350733258U)
					{
						if (num != 65143215U)
						{
							if (num != 306043868U)
							{
								if (num == 350733258U)
								{
									if (text == "BGRA32")
									{
										pixelFormatEnum = PixelFormatEnum.Bgra32;
										goto IL_4BB;
									}
								}
							}
							else if (text == "PRGBA128FLOAT")
							{
								pixelFormatEnum = PixelFormatEnum.Prgba128Float;
								goto IL_4BB;
							}
						}
						else if (text == "GRAY32FLOAT")
						{
							pixelFormatEnum = PixelFormatEnum.Gray32Float;
							goto IL_4BB;
						}
					}
					else if (num != 423176246U)
					{
						if (num != 523841960U)
						{
							if (num == 574174817U)
							{
								if (text == "INDEXED1")
								{
									pixelFormatEnum = PixelFormatEnum.Indexed1;
									goto IL_4BB;
								}
							}
						}
						else if (text == "INDEXED2")
						{
							pixelFormatEnum = PixelFormatEnum.Indexed2;
							goto IL_4BB;
						}
					}
					else if (text == "INDEXED8")
					{
						pixelFormatEnum = PixelFormatEnum.Indexed8;
						goto IL_4BB;
					}
				}
				else if (num <= 1378349157U)
				{
					if (num != 624507674U)
					{
						if (num != 646699810U)
						{
							if (num == 1378349157U)
							{
								if (text == "RGB128FLOAT")
								{
									pixelFormatEnum = PixelFormatEnum.Rgb128Float;
									goto IL_4BB;
								}
							}
						}
						else if (text == "RGBA128FLOAT")
						{
							pixelFormatEnum = PixelFormatEnum.Rgba128Float;
							goto IL_4BB;
						}
					}
					else if (text == "INDEXED4")
					{
						pixelFormatEnum = PixelFormatEnum.Indexed4;
						goto IL_4BB;
					}
				}
				else if (num <= 1494255734U)
				{
					if (num != 1447314567U)
					{
						if (num == 1494255734U)
						{
							if (text == "BGR565")
							{
								pixelFormatEnum = PixelFormatEnum.Bgr565;
								goto IL_4BB;
							}
						}
					}
					else if (text == "PRGBA64")
					{
						pixelFormatEnum = PixelFormatEnum.Prgba64;
						goto IL_4BB;
					}
				}
				else if (num != 1731590586U)
				{
					if (num == 1762844733U)
					{
						if (text == "BGR555")
						{
							pixelFormatEnum = PixelFormatEnum.Bgr555;
							goto IL_4BB;
						}
					}
				}
				else if (text == "BGR24")
				{
					pixelFormatEnum = PixelFormatEnum.Bgr24;
					goto IL_4BB;
				}
			}
			else if (num <= 3346824533U)
			{
				if (num <= 2368543792U)
				{
					if (num != 1798848157U)
					{
						if (num != 2095186942U)
						{
							if (num == 2368543792U)
							{
								if (text == "PBGRA32")
								{
									pixelFormatEnum = PixelFormatEnum.Pbgra32;
									goto IL_4BB;
								}
							}
						}
						else if (text == "DEFAULT")
						{
							pixelFormatEnum = PixelFormatEnum.Default;
							goto IL_4BB;
						}
					}
					else if (text == "BGR32")
					{
						pixelFormatEnum = PixelFormatEnum.Bgr32;
						goto IL_4BB;
					}
				}
				else if (num <= 2690820613U)
				{
					if (num != 2598479921U)
					{
						if (num == 2690820613U)
						{
							if (text == "GRAY16")
							{
								pixelFormatEnum = PixelFormatEnum.Gray16;
								goto IL_4BB;
							}
						}
					}
					else if (text == "BLACKWHITE")
					{
						pixelFormatEnum = PixelFormatEnum.BlackWhite;
						goto IL_4BB;
					}
				}
				else if (num != 3298921965U)
				{
					if (num == 3346824533U)
					{
						if (text == "RGBA64")
						{
							pixelFormatEnum = PixelFormatEnum.Rgba64;
							goto IL_4BB;
						}
					}
				}
				else if (text == "BGR101010")
				{
					pixelFormatEnum = PixelFormatEnum.Bgr101010;
					goto IL_4BB;
				}
			}
			else if (num <= 3791142272U)
			{
				if (num != 3409171936U)
				{
					if (num != 3543145856U)
					{
						if (num == 3791142272U)
						{
							if (text == "CMYK32")
							{
								pixelFormatEnum = PixelFormatEnum.Cmyk32;
								goto IL_4BB;
							}
						}
					}
					else if (text == "RGB48")
					{
						pixelFormatEnum = PixelFormatEnum.Rgb48;
						goto IL_4BB;
					}
				}
				else if (text == "EXTENDED")
				{
					pixelFormatEnum = PixelFormatEnum.Default;
					goto IL_4BB;
				}
			}
			else if (num <= 3958519558U)
			{
				if (num != 3812573498U)
				{
					if (num == 3958519558U)
					{
						if (text == "GRAY8")
						{
							pixelFormatEnum = PixelFormatEnum.Gray8;
							goto IL_4BB;
						}
					}
				}
				else if (text == "RGB24")
				{
					pixelFormatEnum = PixelFormatEnum.Rgb24;
					goto IL_4BB;
				}
			}
			else if (num != 4059185272U)
			{
				if (num == 4159850986U)
				{
					if (text == "GRAY4")
					{
						pixelFormatEnum = PixelFormatEnum.Gray4;
						goto IL_4BB;
					}
				}
			}
			else if (text == "GRAY2")
			{
				pixelFormatEnum = PixelFormatEnum.Gray2;
				goto IL_4BB;
			}
			throw new ArgumentException(SR.Get("Image_BadPixelFormat", new object[]
			{
				pixelFormatString
			}), "pixelFormatString");
			IL_4BB:
			this._format = pixelFormatEnum;
			this._flags = PixelFormat.GetPixelFormatFlagsFromEnum(pixelFormatEnum);
			this._bitsPerPixel = PixelFormat.GetBitsPerPixelFromEnum(pixelFormatEnum);
			this._guidFormat = new SecurityCriticalDataForSet<Guid>(PixelFormat.GetGuidFromFormat(pixelFormatEnum));
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x00150174 File Offset: 0x0014E774
		private static Guid GetGuidFromFormat(PixelFormatEnum format)
		{
			switch (format)
			{
			case PixelFormatEnum.Default:
				return WICPixelFormatGUIDs.WICPixelFormatDontCare;
			case PixelFormatEnum.Indexed1:
				return WICPixelFormatGUIDs.WICPixelFormat1bppIndexed;
			case PixelFormatEnum.Indexed2:
				return WICPixelFormatGUIDs.WICPixelFormat2bppIndexed;
			case PixelFormatEnum.Indexed4:
				return WICPixelFormatGUIDs.WICPixelFormat4bppIndexed;
			case PixelFormatEnum.Indexed8:
				return WICPixelFormatGUIDs.WICPixelFormat8bppIndexed;
			case PixelFormatEnum.BlackWhite:
				return WICPixelFormatGUIDs.WICPixelFormatBlackWhite;
			case PixelFormatEnum.Gray2:
				return WICPixelFormatGUIDs.WICPixelFormat2bppGray;
			case PixelFormatEnum.Gray4:
				return WICPixelFormatGUIDs.WICPixelFormat4bppGray;
			case PixelFormatEnum.Gray8:
				return WICPixelFormatGUIDs.WICPixelFormat8bppGray;
			case PixelFormatEnum.Bgr555:
				return WICPixelFormatGUIDs.WICPixelFormat16bppBGR555;
			case PixelFormatEnum.Bgr565:
				return WICPixelFormatGUIDs.WICPixelFormat16bppBGR565;
			case PixelFormatEnum.Gray16:
				return WICPixelFormatGUIDs.WICPixelFormat16bppGray;
			case PixelFormatEnum.Bgr24:
				return WICPixelFormatGUIDs.WICPixelFormat24bppBGR;
			case PixelFormatEnum.Rgb24:
				return WICPixelFormatGUIDs.WICPixelFormat24bppRGB;
			case PixelFormatEnum.Bgr32:
				return WICPixelFormatGUIDs.WICPixelFormat32bppBGR;
			case PixelFormatEnum.Bgra32:
				return WICPixelFormatGUIDs.WICPixelFormat32bppBGRA;
			case PixelFormatEnum.Pbgra32:
				return WICPixelFormatGUIDs.WICPixelFormat32bppPBGRA;
			case PixelFormatEnum.Gray32Float:
				return WICPixelFormatGUIDs.WICPixelFormat32bppGrayFloat;
			case PixelFormatEnum.Bgr101010:
				return WICPixelFormatGUIDs.WICPixelFormat32bppBGR101010;
			case PixelFormatEnum.Rgb48:
				return WICPixelFormatGUIDs.WICPixelFormat48bppRGB;
			case PixelFormatEnum.Rgba64:
				return WICPixelFormatGUIDs.WICPixelFormat64bppRGBA;
			case PixelFormatEnum.Prgba64:
				return WICPixelFormatGUIDs.WICPixelFormat64bppPRGBA;
			case PixelFormatEnum.Rgba128Float:
				return WICPixelFormatGUIDs.WICPixelFormat128bppRGBAFloat;
			case PixelFormatEnum.Prgba128Float:
				return WICPixelFormatGUIDs.WICPixelFormat128bppPRGBAFloat;
			case PixelFormatEnum.Rgb128Float:
				return WICPixelFormatGUIDs.WICPixelFormat128bppRGBFloat;
			case PixelFormatEnum.Cmyk32:
				return WICPixelFormatGUIDs.WICPixelFormat32bppCMYK;
			}
			throw new ArgumentException(SR.Get("Image_BadPixelFormat", new object[]
			{
				format
			}), "format");
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06003A38 RID: 14904 RVA: 0x001502BF File Offset: 0x0014E8BF
		private PixelFormatFlags FormatFlags
		{
			get
			{
				return this._flags;
			}
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x001502C7 File Offset: 0x0014E8C7
		public static bool operator ==(PixelFormat left, PixelFormat right)
		{
			return left.Guid == right.Guid;
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x001502DC File Offset: 0x0014E8DC
		public static bool operator !=(PixelFormat left, PixelFormat right)
		{
			return left.Guid != right.Guid;
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x001502C7 File Offset: 0x0014E8C7
		public static bool Equals(PixelFormat left, PixelFormat right)
		{
			return left.Guid == right.Guid;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x001502F1 File Offset: 0x0014E8F1
		public bool Equals(PixelFormat pixelFormat)
		{
			return this == pixelFormat;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x001502FF File Offset: 0x0014E8FF
		public override bool Equals(object obj)
		{
			return obj != null && obj is PixelFormat && this == (PixelFormat)obj;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x00150320 File Offset: 0x0014E920
		public override int GetHashCode()
		{
			return this.Guid.GetHashCode();
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06003A3F RID: 14911 RVA: 0x00150341 File Offset: 0x0014E941
		public int BitsPerPixel
		{
			get
			{
				return this.InternalBitsPerPixel;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06003A40 RID: 14912 RVA: 0x0015034C File Offset: 0x0014E94C
		public unsafe IList<PixelFormatChannelMask> Masks
		{
			get
			{
				IntPtr intPtr = this.CreatePixelFormatInfo();
				uint num = 0U;
				PixelFormatChannelMask[] array = null;
				uint num2 = 0U;
				try
				{
					HRESULT.Check(UnsafeNativeMethods.WICPixelFormatInfo.GetChannelCount(intPtr, out num));
					array = new PixelFormatChannelMask[num];
					for (uint num3 = 0U; num3 < num; num3 += 1U)
					{
						HRESULT.Check(UnsafeNativeMethods.WICPixelFormatInfo.GetChannelMask(intPtr, num3, 0U, null, out num2));
						byte[] array2 = new byte[num2];
						try
						{
							byte[] array3;
							byte* pbMaskBuffer;
							if ((array3 = array2) == null || array3.Length == 0)
							{
								pbMaskBuffer = null;
							}
							else
							{
								pbMaskBuffer = &array3[0];
							}
							HRESULT.Check(UnsafeNativeMethods.WICPixelFormatInfo.GetChannelMask(intPtr, num3, num2, pbMaskBuffer, out num2));
						}
						finally
						{
							byte[] array3 = null;
						}
						array[(int)num3] = new PixelFormatChannelMask(array2);
					}
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref intPtr);
					}
				}
				return new PartialList<PixelFormatChannelMask>(array);
			}
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x00150424 File Offset: 0x0014EA24
		internal IntPtr CreatePixelFormatInfo()
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				try
				{
					Guid guid = this.Guid;
					int num = UnsafeNativeMethods.WICImagingFactory.CreateComponentInfo(factoryMaker.ImagingFactoryPtr, ref guid, out zero);
					if (num == -2003292277 || num == -2003292336)
					{
						throw new NotSupportedException(SR.Get("Image_NoPixelFormatFound"));
					}
					HRESULT.Check(num);
					Guid iid_IWICPixelFormatInfo = MILGuidData.IID_IWICPixelFormatInfo;
					HRESULT.Check(UnsafeNativeMethods.MILUnknown.QueryInterface(zero, ref iid_IWICPixelFormatInfo, out zero2));
				}
				finally
				{
					if (zero != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref zero);
					}
				}
			}
			return zero2;
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06003A42 RID: 14914 RVA: 0x001504D8 File Offset: 0x0014EAD8
		internal int InternalBitsPerPixel
		{
			get
			{
				if (this._bitsPerPixel == 0U)
				{
					uint bitsPerPixel = 0U;
					IntPtr intPtr = this.CreatePixelFormatInfo();
					try
					{
						HRESULT.Check(UnsafeNativeMethods.WICPixelFormatInfo.GetBitsPerPixel(intPtr, out bitsPerPixel));
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref intPtr);
						}
					}
					this._bitsPerPixel = bitsPerPixel;
				}
				return (int)this._bitsPerPixel;
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06003A43 RID: 14915 RVA: 0x00150538 File Offset: 0x0014EB38
		internal bool HasAlpha
		{
			get
			{
				return (this.FormatFlags & PixelFormatFlags.ChannelOrderABGR) != PixelFormatFlags.BitsPerPixelUndefined || (this.FormatFlags & PixelFormatFlags.ChannelOrderARGB) != PixelFormatFlags.BitsPerPixelUndefined || (this.FormatFlags & PixelFormatFlags.NChannelAlpha) > PixelFormatFlags.BitsPerPixelUndefined;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06003A44 RID: 14916 RVA: 0x00150567 File Offset: 0x0014EB67
		internal bool Palettized
		{
			get
			{
				return (this.FormatFlags & PixelFormatFlags.Palettized) > PixelFormatFlags.BitsPerPixelUndefined;
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06003A45 RID: 14917 RVA: 0x00150578 File Offset: 0x0014EB78
		internal PixelFormatEnum Format
		{
			get
			{
				return this._format;
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06003A46 RID: 14918 RVA: 0x00150580 File Offset: 0x0014EB80
		internal Guid Guid
		{
			get
			{
				return this._guidFormat.Value;
			}
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x0015058D File Offset: 0x0014EB8D
		public override string ToString()
		{
			return this._format.ToString();
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x001505A0 File Offset: 0x0014EBA0
		internal static PixelFormat GetPixelFormat(SafeMILHandle bitmapSource)
		{
			Guid wicpixelFormatDontCare = WICPixelFormatGUIDs.WICPixelFormatDontCare;
			HRESULT.Check(UnsafeNativeMethods.WICBitmapSource.GetPixelFormat(bitmapSource, out wicpixelFormatDontCare));
			return new PixelFormat(wicpixelFormatDontCare);
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x001505C6 File Offset: 0x0014EBC6
		internal static PixelFormat GetPixelFormat(Guid pixelFormatGuid)
		{
			byte[] array = pixelFormatGuid.ToByteArray();
			return PixelFormat.GetPixelFormat((PixelFormatEnum)array[array.Length - 1]);
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x001505DC File Offset: 0x0014EBDC
		internal static PixelFormat GetPixelFormat(PixelFormatEnum pixelFormatEnum)
		{
			switch (pixelFormatEnum)
			{
			case PixelFormatEnum.Indexed1:
				return PixelFormats.Indexed1;
			case PixelFormatEnum.Indexed2:
				return PixelFormats.Indexed2;
			case PixelFormatEnum.Indexed4:
				return PixelFormats.Indexed4;
			case PixelFormatEnum.Indexed8:
				return PixelFormats.Indexed8;
			case PixelFormatEnum.BlackWhite:
				return PixelFormats.BlackWhite;
			case PixelFormatEnum.Gray2:
				return PixelFormats.Gray2;
			case PixelFormatEnum.Gray4:
				return PixelFormats.Gray4;
			case PixelFormatEnum.Gray8:
				return PixelFormats.Gray8;
			case PixelFormatEnum.Bgr555:
				return PixelFormats.Bgr555;
			case PixelFormatEnum.Bgr565:
				return PixelFormats.Bgr565;
			case PixelFormatEnum.Gray16:
				return PixelFormats.Gray16;
			case PixelFormatEnum.Bgr24:
				return PixelFormats.Bgr24;
			case PixelFormatEnum.Rgb24:
				return PixelFormats.Rgb24;
			case PixelFormatEnum.Bgr32:
				return PixelFormats.Bgr32;
			case PixelFormatEnum.Bgra32:
				return PixelFormats.Bgra32;
			case PixelFormatEnum.Pbgra32:
				return PixelFormats.Pbgra32;
			case PixelFormatEnum.Gray32Float:
				return PixelFormats.Gray32Float;
			case PixelFormatEnum.Bgr101010:
				return PixelFormats.Bgr101010;
			case PixelFormatEnum.Rgb48:
				return PixelFormats.Rgb48;
			case PixelFormatEnum.Rgba64:
				return PixelFormats.Rgba64;
			case PixelFormatEnum.Prgba64:
				return PixelFormats.Prgba64;
			case PixelFormatEnum.Rgba128Float:
				return PixelFormats.Rgba128Float;
			case PixelFormatEnum.Prgba128Float:
				return PixelFormats.Prgba128Float;
			case PixelFormatEnum.Rgb128Float:
				return PixelFormats.Rgb128Float;
			case PixelFormatEnum.Cmyk32:
				return PixelFormats.Cmyk32;
			}
			return PixelFormats.Default;
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x00150704 File Offset: 0x0014ED04
		private static PixelFormatFlags GetPixelFormatFlagsFromGuid(Guid pixelFormatGuid)
		{
			PixelFormatFlags result = PixelFormatFlags.BitsPerPixelUndefined;
			if (pixelFormatGuid.CompareTo(PixelFormat.WICPixelFormatPhotonFirst) >= 0 && pixelFormatGuid.CompareTo(PixelFormat.WICPixelFormatPhotonLast) <= 0)
			{
				switch (pixelFormatGuid.ToByteArray()[15])
				{
				case 29:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderARGB);
					break;
				case 30:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderARGB);
					break;
				case 31:
					result = PixelFormatFlags.IsCMYK;
					break;
				case 32:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 33:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 34:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 35:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 36:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 37:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 38:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 39:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 40:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 41:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 42:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 43:
					result = PixelFormatFlags.IsNChannel;
					break;
				case 44:
					result = (PixelFormatFlags.IsCMYK | PixelFormatFlags.NChannelAlpha);
					break;
				case 45:
					result = (PixelFormatFlags.IsCMYK | PixelFormatFlags.NChannelAlpha);
					break;
				case 46:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 47:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 48:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 49:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 50:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 51:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 52:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 53:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 54:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 55:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 56:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 57:
					result = (PixelFormatFlags.NChannelAlpha | PixelFormatFlags.IsNChannel);
					break;
				case 58:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderARGB);
					break;
				case 59:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderRGB);
					break;
				case 61:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderRGB);
					break;
				case 62:
					result = (PixelFormatFlags.IsGray | PixelFormatFlags.IsScRGB);
					break;
				case 63:
					result = (PixelFormatFlags.IsGray | PixelFormatFlags.IsScRGB);
					break;
				case 64:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderRGB);
					break;
				case 65:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderRGB);
					break;
				case 66:
					result = (PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderRGB);
					break;
				}
			}
			return result;
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x0015094C File Offset: 0x0014EF4C
		private static PixelFormatFlags GetPixelFormatFlagsFromEnum(PixelFormatEnum pixelFormatEnum)
		{
			switch (pixelFormatEnum)
			{
			case PixelFormatEnum.Default:
				return PixelFormatFlags.BitsPerPixelUndefined;
			case PixelFormatEnum.Indexed1:
				return PixelFormatFlags.BitsPerPixel1 | PixelFormatFlags.Palettized;
			case PixelFormatEnum.Indexed2:
				return PixelFormatFlags.BitsPerPixel2 | PixelFormatFlags.Palettized;
			case PixelFormatEnum.Indexed4:
				return PixelFormatFlags.BitsPerPixel4 | PixelFormatFlags.Palettized;
			case PixelFormatEnum.Indexed8:
				return PixelFormatFlags.BitsPerPixel8 | PixelFormatFlags.Palettized;
			case PixelFormatEnum.BlackWhite:
				return PixelFormatFlags.BitsPerPixel1 | PixelFormatFlags.IsGray;
			case PixelFormatEnum.Gray2:
				return PixelFormatFlags.BitsPerPixel2 | PixelFormatFlags.IsGray;
			case PixelFormatEnum.Gray4:
				return PixelFormatFlags.BitsPerPixel4 | PixelFormatFlags.IsGray;
			case PixelFormatEnum.Gray8:
				return PixelFormatFlags.BitsPerPixel8 | PixelFormatFlags.IsGray;
			case PixelFormatEnum.Bgr555:
				return PixelFormatFlags.BitsPerPixel16 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderBGR;
			case PixelFormatEnum.Bgr565:
				return PixelFormatFlags.BitsPerPixel16 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderBGR;
			case PixelFormatEnum.Gray16:
				return PixelFormatFlags.BitsPerPixel16 | PixelFormatFlags.IsGray | PixelFormatFlags.IsSRGB;
			case PixelFormatEnum.Bgr24:
				return PixelFormatFlags.BitsPerPixel8 | PixelFormatFlags.BitsPerPixel16 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderBGR;
			case PixelFormatEnum.Rgb24:
				return PixelFormatFlags.BitsPerPixel8 | PixelFormatFlags.BitsPerPixel16 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderRGB;
			case PixelFormatEnum.Bgr32:
				return PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderBGR;
			case PixelFormatEnum.Bgra32:
				return PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderABGR;
			case PixelFormatEnum.Pbgra32:
				return PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsSRGB | PixelFormatFlags.Premultiplied | PixelFormatFlags.ChannelOrderABGR;
			case PixelFormatEnum.Gray32Float:
				return PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsGray | PixelFormatFlags.IsScRGB;
			case PixelFormatEnum.Bgr101010:
				return PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderBGR;
			case PixelFormatEnum.Rgb48:
				return PixelFormatFlags.BitsPerPixel16 | PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderRGB;
			case PixelFormatEnum.Rgba64:
				return PixelFormatFlags.BitsPerPixel64 | PixelFormatFlags.IsSRGB | PixelFormatFlags.ChannelOrderARGB;
			case PixelFormatEnum.Prgba64:
				return PixelFormatFlags.BitsPerPixel64 | PixelFormatFlags.IsSRGB | PixelFormatFlags.Premultiplied | PixelFormatFlags.ChannelOrderARGB;
			case PixelFormatEnum.Rgba128Float:
				return PixelFormatFlags.BitsPerPixel128 | PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderARGB;
			case PixelFormatEnum.Prgba128Float:
				return PixelFormatFlags.BitsPerPixel128 | PixelFormatFlags.IsScRGB | PixelFormatFlags.Premultiplied | PixelFormatFlags.ChannelOrderARGB;
			case PixelFormatEnum.Rgb128Float:
				return PixelFormatFlags.BitsPerPixel128 | PixelFormatFlags.IsScRGB | PixelFormatFlags.ChannelOrderRGB;
			case PixelFormatEnum.Cmyk32:
				return PixelFormatFlags.BitsPerPixel32 | PixelFormatFlags.IsCMYK;
			}
			return PixelFormatFlags.BitsPerPixelUndefined;
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x00150A74 File Offset: 0x0014F074
		private static uint GetBitsPerPixelFromEnum(PixelFormatEnum pixelFormatEnum)
		{
			switch (pixelFormatEnum)
			{
			case PixelFormatEnum.Default:
				return 0U;
			case PixelFormatEnum.Indexed1:
				return 1U;
			case PixelFormatEnum.Indexed2:
				return 2U;
			case PixelFormatEnum.Indexed4:
				return 4U;
			case PixelFormatEnum.Indexed8:
				return 8U;
			case PixelFormatEnum.BlackWhite:
				return 1U;
			case PixelFormatEnum.Gray2:
				return 2U;
			case PixelFormatEnum.Gray4:
				return 4U;
			case PixelFormatEnum.Gray8:
				return 8U;
			case PixelFormatEnum.Bgr555:
			case PixelFormatEnum.Bgr565:
				return 16U;
			case PixelFormatEnum.Gray16:
				return 16U;
			case PixelFormatEnum.Bgr24:
			case PixelFormatEnum.Rgb24:
				return 24U;
			case PixelFormatEnum.Bgr32:
			case PixelFormatEnum.Bgra32:
			case PixelFormatEnum.Pbgra32:
				return 32U;
			case PixelFormatEnum.Gray32Float:
				return 32U;
			case PixelFormatEnum.Bgr101010:
				return 32U;
			case PixelFormatEnum.Rgb48:
				return 48U;
			case PixelFormatEnum.Rgba64:
			case PixelFormatEnum.Prgba64:
				return 64U;
			case PixelFormatEnum.Rgba128Float:
			case PixelFormatEnum.Prgba128Float:
			case PixelFormatEnum.Rgb128Float:
				return 128U;
			case PixelFormatEnum.Cmyk32:
				return 32U;
			}
			return 0U;
		}

		// Token: 0x04002642 RID: 9794
		[NonSerialized]
		private PixelFormatFlags _flags;

		// Token: 0x04002643 RID: 9795
		[NonSerialized]
		private PixelFormatEnum _format;

		// Token: 0x04002644 RID: 9796
		[NonSerialized]
		private uint _bitsPerPixel;

		// Token: 0x04002645 RID: 9797
		[NonSerialized]
		private SecurityCriticalDataForSet<Guid> _guidFormat;

		// Token: 0x04002646 RID: 9798
		[NonSerialized]
		private static readonly Guid WICPixelFormatPhotonFirst = new Guid(1876804388, 19971, 19454, 177, 133, 61, 119, 118, 141, 201, 29);

		// Token: 0x04002647 RID: 9799
		[NonSerialized]
		private static readonly Guid WICPixelFormatPhotonLast = new Guid(1876804388, 19971, 19454, 177, 133, 61, 119, 118, 141, 201, 66);
	}
}
