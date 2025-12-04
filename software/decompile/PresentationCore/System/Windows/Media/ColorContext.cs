using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200011A RID: 282
	public class ColorContext
	{
		// Token: 0x06000E1A RID: 3610 RVA: 0x000A77AC File Offset: 0x000A5DAC
		private ColorContext(SafeMILHandle colorContextHandle)
		{
			this._colorContextHandle = colorContextHandle;
			UnsafeNativeMethods.IWICColorContext.WICColorContextType wiccolorContextType;
			if (HRESULT.Failed(UnsafeNativeMethods.IWICColorContext.GetType(this._colorContextHandle, out wiccolorContextType)))
			{
				return;
			}
			uint num2;
			if (wiccolorContextType != UnsafeNativeMethods.IWICColorContext.WICColorContextType.WICColorContextProfile)
			{
				if (wiccolorContextType != UnsafeNativeMethods.IWICColorContext.WICColorContextType.WICColorContextExifColorSpace)
				{
					if (Invariant.Strict)
					{
						Invariant.Assert(false, "IWICColorContext::GetType() returned WICColorContextUninitialized.");
					}
				}
				else
				{
					uint num;
					if (HRESULT.Failed(UnsafeNativeMethods.IWICColorContext.GetExifColorSpace(this._colorContextHandle, out num)))
					{
						return;
					}
					if (num == 1U || num == 65535U)
					{
						byte[] array = (byte[])new ResourceManager(ColorContext._colorProfileResources, Assembly.GetAssembly(typeof(ColorContext))).GetObject(ColorContext._sRGBProfileName);
						using (FactoryMaker factoryMaker = new FactoryMaker())
						{
							this._colorContextHandle.Dispose();
							this._colorContextHandle = null;
							if (HRESULT.Failed(UnsafeNativeMethods.WICCodec.CreateColorContext(factoryMaker.ImagingFactoryPtr, out this._colorContextHandle)))
							{
								return;
							}
							if (HRESULT.Failed(UnsafeNativeMethods.IWICColorContext.InitializeFromMemory(this._colorContextHandle, array, (uint)array.Length)))
							{
								return;
							}
						}
						this.FromRawBytes(array, array.Length, true);
						return;
					}
					if (Invariant.Strict)
					{
						Invariant.Assert(false, string.Format(CultureInfo.InvariantCulture, "IWICColorContext::GetExifColorSpace returned {0}.", num));
						return;
					}
				}
			}
			else if (HRESULT.Succeeded(UnsafeNativeMethods.IWICColorContext.GetProfileBytes(this._colorContextHandle, 0U, null, out num2)) && num2 != 0U)
			{
				byte[] array2 = new byte[num2];
				if (HRESULT.Failed(UnsafeNativeMethods.IWICColorContext.GetProfileBytes(this._colorContextHandle, num2, array2, out num2)))
				{
					return;
				}
				this.FromRawBytes(array2, (int)num2, true);
				return;
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000A792C File Offset: 0x000A5F2C
		public ColorContext(Uri profileUri)
		{
			this.Initialize(profileUri, false);
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x000A793C File Offset: 0x000A5F3C
		public ColorContext(PixelFormat pixelFormat)
		{
			switch (pixelFormat.Format)
			{
			default:
				this.Initialize(ColorContext.GetStandardColorSpaceProfile(), true);
				return;
			case PixelFormatEnum.BlackWhite:
			case PixelFormatEnum.Gray2:
			case PixelFormatEnum.Gray4:
			case PixelFormatEnum.Gray8:
			case PixelFormatEnum.Gray32Float:
			case PixelFormatEnum.Rgba64:
			case PixelFormatEnum.Prgba64:
			case PixelFormatEnum.Rgba128Float:
			case PixelFormatEnum.Prgba128Float:
			case PixelFormatEnum.Cmyk32:
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x000A79E4 File Offset: 0x000A5FE4
		public Stream OpenProfileStream()
		{
			if (this._colorContextHelper.IsInvalid)
			{
				throw new NullReferenceException();
			}
			uint num = 0U;
			this._colorContextHelper.GetColorProfileFromHandle(null, ref num);
			byte[] buffer = new byte[num];
			this._colorContextHelper.GetColorProfileFromHandle(buffer, ref num);
			return new MemoryStream(buffer);
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x000A7A30 File Offset: 0x000A6030
		public Uri ProfileUri
		{
			get
			{
				Uri value = this._profileUri.Value;
				if (this._isProfileUriNotFromUser.Value)
				{
					Invariant.Assert(value.IsFile);
				}
				return value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x000A7A62 File Offset: 0x000A6062
		internal SafeProfileHandle ProfileHandle
		{
			get
			{
				return this._colorContextHelper.ProfileHandle;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000A7A6F File Offset: 0x000A606F
		internal SafeMILHandle ColorContextHandle
		{
			get
			{
				return this._colorContextHandle;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x000A7A77 File Offset: 0x000A6077
		internal int NumChannels
		{
			get
			{
				if (this._colorContextHelper.IsInvalid)
				{
					return 3;
				}
				return this._numChannels;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x000A7A8E File Offset: 0x000A608E
		internal uint ColorType
		{
			get
			{
				return (uint)ColorContext._colorTypeFromChannels[this.NumChannels];
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x000A7A9C File Offset: 0x000A609C
		internal ColorContext.StandardColorSpace ColorSpaceFamily
		{
			get
			{
				if (this._colorContextHelper.IsInvalid)
				{
					return ColorContext.StandardColorSpace.Srgb;
				}
				return this._colorSpaceFamily;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x000A7AB3 File Offset: 0x000A60B3
		internal bool IsValid
		{
			get
			{
				return !this._colorContextHelper.IsInvalid;
			}
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x000A7AC4 File Offset: 0x000A60C4
		internal static IList<ColorContext> GetColorContextsHelper(ColorContext.GetColorContextsDelegate getColorContexts)
		{
			uint num = 0U;
			List<ColorContext> list = null;
			int num2 = getColorContexts(ref num, null);
			if (num2 != -2003292287)
			{
				HRESULT.Check(num2);
			}
			if (num > 0U)
			{
				SafeMILHandle[] array = new SafeMILHandle[num];
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					for (uint num3 = 0U; num3 < num; num3 += 1U)
					{
						HRESULT.Check(UnsafeNativeMethods.WICCodec.CreateColorContext(factoryMaker.ImagingFactoryPtr, out array[(int)num3]));
					}
				}
				IntPtr[] array2 = new IntPtr[num];
				for (uint num4 = 0U; num4 < num; num4 += 1U)
				{
					array2[(int)num4] = array[(int)num4].DangerousGetHandle();
				}
				HRESULT.Check(getColorContexts(ref num, array2));
				list = new List<ColorContext>((int)num);
				for (uint num5 = 0U; num5 < num; num5 += 1U)
				{
					list.Add(new ColorContext(array[(int)num5]));
				}
			}
			return list;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000A7BA8 File Offset: 0x000A61A8
		public override bool Equals(object obj)
		{
			return obj as ColorContext == this;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x000A7BB6 File Offset: 0x000A61B6
		public override int GetHashCode()
		{
			return (int)this._profileHeader.phDateTime_2;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x000A7BC4 File Offset: 0x000A61C4
		public static bool operator ==(ColorContext context1, ColorContext context2)
		{
			return (context1 == null && context2 == null) || (context1 != null && context2 != null && (context1._profileHeader.phSize == context2._profileHeader.phSize && context1._profileHeader.phCMMType == context2._profileHeader.phCMMType && context1._profileHeader.phVersion == context2._profileHeader.phVersion && context1._profileHeader.phClass == context2._profileHeader.phClass && context1._profileHeader.phDataColorSpace == context2._profileHeader.phDataColorSpace && context1._profileHeader.phConnectionSpace == context2._profileHeader.phConnectionSpace && context1._profileHeader.phDateTime_0 == context2._profileHeader.phDateTime_0 && context1._profileHeader.phDateTime_1 == context2._profileHeader.phDateTime_1 && context1._profileHeader.phDateTime_2 == context2._profileHeader.phDateTime_2 && context1._profileHeader.phSignature == context2._profileHeader.phSignature && context1._profileHeader.phPlatform == context2._profileHeader.phPlatform && context1._profileHeader.phProfileFlags == context2._profileHeader.phProfileFlags && context1._profileHeader.phManufacturer == context2._profileHeader.phManufacturer && context1._profileHeader.phModel == context2._profileHeader.phModel && context1._profileHeader.phAttributes_0 == context2._profileHeader.phAttributes_0 && context1._profileHeader.phAttributes_1 == context2._profileHeader.phAttributes_1 && context1._profileHeader.phRenderingIntent == context2._profileHeader.phRenderingIntent && context1._profileHeader.phIlluminant_0 == context2._profileHeader.phIlluminant_0 && context1._profileHeader.phIlluminant_1 == context2._profileHeader.phIlluminant_1 && context1._profileHeader.phIlluminant_2 == context2._profileHeader.phIlluminant_2) && context1._profileHeader.phCreator == context2._profileHeader.phCreator);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x000A7E12 File Offset: 0x000A6412
		public static bool operator !=(ColorContext context1, ColorContext context2)
		{
			return !(context1 == context2);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x000A7E20 File Offset: 0x000A6420
		private void Initialize(Uri profileUri, bool isStandardProfileUriNotFromUser)
		{
			bool flag = false;
			if (profileUri == null)
			{
				throw new ArgumentNullException("profileUri");
			}
			if (!profileUri.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.Get("UriNotAbsolute"), "profileUri");
			}
			this._profileUri = new SecurityCriticalData<Uri>(profileUri);
			this._isProfileUriNotFromUser = new SecurityCriticalDataForSet<bool>(isStandardProfileUriNotFromUser);
			Stream stream = null;
			try
			{
				stream = WpfWebRequestHelper.CreateRequestAndGetResponseStream(profileUri);
			}
			catch (WebException)
			{
				if (isStandardProfileUriNotFromUser)
				{
					flag = true;
				}
			}
			if (stream == null)
			{
				if (!flag)
				{
					Invariant.Assert(!isStandardProfileUriNotFromUser);
					throw new FileNotFoundException(SR.Get("FileNotFoundExceptionWithFileName", new object[]
					{
						profileUri.AbsolutePath
					}), profileUri.AbsolutePath);
				}
				stream = new MemoryStream((byte[])new ResourceManager(ColorContext._colorProfileResources, Assembly.GetAssembly(typeof(ColorContext))).GetObject(ColorContext._sRGBProfileName));
			}
			this.FromStream(stream, profileUri.AbsolutePath);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x000A7F0C File Offset: 0x000A650C
		private static Uri GetStandardColorSpaceProfile()
		{
			uint dwProfileID = 1934772034U;
			uint num = 260U;
			StringBuilder stringBuilder = new StringBuilder(260);
			HRESULT.Check(UnsafeNativeMethods.Mscms.GetStandardColorSpaceProfile(IntPtr.Zero, dwProfileID, stringBuilder, out num));
			string text = stringBuilder.ToString();
			Uri result;
			if (!Uri.TryCreate(text, UriKind.Absolute, out result))
			{
				num = 260U;
				HRESULT.Check(UnsafeNativeMethods.Mscms.GetColorDirectory(IntPtr.Zero, stringBuilder, out num));
				result = new Uri(Path.Combine(stringBuilder.ToString(), text));
			}
			return result;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x000A7F84 File Offset: 0x000A6584
		private void FromStream(Stream stm, string filename)
		{
			int i = 1048576;
			if (stm.CanSeek)
			{
				i = (int)stm.Length + 1;
			}
			byte[] array = new byte[i];
			int num = 0;
			while (i < 33554432)
			{
				num += stm.Read(array, num, i - num);
				if (num < i)
				{
					this.FromRawBytes(array, num, false);
					using (FactoryMaker factoryMaker = new FactoryMaker())
					{
						HRESULT.Check(UnsafeNativeMethods.WICCodec.CreateColorContext(factoryMaker.ImagingFactoryPtr, out this._colorContextHandle));
						HRESULT.Check(UnsafeNativeMethods.IWICColorContext.InitializeFromMemory(this._colorContextHandle, array, (uint)num));
					}
					return;
				}
				i += 1048576;
				byte[] array2 = new byte[i];
				array.CopyTo(array2, 0);
				array = array2;
			}
			throw new ArgumentException(SR.Get("ColorContext_FileTooLarge"), filename);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x000A8050 File Offset: 0x000A6650
		private unsafe void FromRawBytes(byte[] data, int dataLength, bool dontThrowException)
		{
			Invariant.Assert(dataLength <= data.Length);
			Invariant.Assert(dataLength >= 0);
			fixed (byte[] array = data)
			{
				void* pProfileData;
				if (data == null || array.Length == 0)
				{
					pProfileData = null;
				}
				else
				{
					pProfileData = (void*)(&array[0]);
				}
				UnsafeNativeMethods.PROFILE profile;
				profile.dwType = NativeMethods.ProfileType.PROFILE_MEMBUFFER;
				profile.pProfileData = pProfileData;
				profile.cbDataSize = (uint)dataLength;
				this._colorContextHelper.OpenColorProfile(ref profile);
				if (this._colorContextHelper.IsInvalid)
				{
					if (dontThrowException)
					{
						return;
					}
					HRESULT.Check(Marshal.GetHRForLastWin32Error());
				}
			}
			UnsafeNativeMethods.PROFILEHEADER profileheader;
			if (!this._colorContextHelper.GetColorProfileHeader(out profileheader))
			{
				if (dontThrowException)
				{
					return;
				}
				HRESULT.Check(Marshal.GetHRForLastWin32Error());
			}
			this._profileHeader.phSize = profileheader.phSize;
			this._profileHeader.phCMMType = profileheader.phCMMType;
			this._profileHeader.phVersion = profileheader.phVersion;
			this._profileHeader.phClass = profileheader.phClass;
			this._profileHeader.phDataColorSpace = profileheader.phDataColorSpace;
			this._profileHeader.phConnectionSpace = profileheader.phConnectionSpace;
			this._profileHeader.phDateTime_0 = profileheader.phDateTime_0;
			this._profileHeader.phDateTime_1 = profileheader.phDateTime_1;
			this._profileHeader.phDateTime_2 = profileheader.phDateTime_2;
			this._profileHeader.phSignature = profileheader.phSignature;
			this._profileHeader.phPlatform = profileheader.phPlatform;
			this._profileHeader.phProfileFlags = profileheader.phProfileFlags;
			this._profileHeader.phManufacturer = profileheader.phManufacturer;
			this._profileHeader.phModel = profileheader.phModel;
			this._profileHeader.phAttributes_0 = profileheader.phAttributes_0;
			this._profileHeader.phAttributes_1 = profileheader.phAttributes_1;
			this._profileHeader.phRenderingIntent = profileheader.phRenderingIntent;
			this._profileHeader.phIlluminant_0 = profileheader.phIlluminant_0;
			this._profileHeader.phIlluminant_1 = profileheader.phIlluminant_1;
			this._profileHeader.phIlluminant_2 = profileheader.phIlluminant_2;
			this._profileHeader.phCreator = profileheader.phCreator;
			NativeMethods.ColorSpace phDataColorSpace = this._profileHeader.phDataColorSpace;
			if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_CMY)
			{
				if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_7_CHANNEL)
				{
					if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_4_CHANNEL)
					{
						if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_2_CHANNEL)
						{
							this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
							this._numChannels = 2;
							return;
						}
						if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_3_CHANNEL)
						{
							this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
							this._numChannels = 3;
							return;
						}
						if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_4_CHANNEL)
						{
							goto IL_4A2;
						}
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						this._numChannels = 4;
						return;
					}
					else
					{
						if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_5_CHANNEL)
						{
							this._numChannels = 5;
							this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
							return;
						}
						if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_6_CHANNEL)
						{
							this._numChannels = 6;
							this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
							return;
						}
						if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_7_CHANNEL)
						{
							goto IL_4A2;
						}
						this._numChannels = 7;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
				}
				else if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_A_CHANNEL)
				{
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_8_CHANNEL)
					{
						this._numChannels = 8;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_9_CHANNEL)
					{
						this._numChannels = 9;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
					if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_A_CHANNEL)
					{
						goto IL_4A2;
					}
					this._numChannels = 10;
					this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
					return;
				}
				else
				{
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_B_CHANNEL)
					{
						this._numChannels = 11;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_C_CHANNEL)
					{
						this._numChannels = 12;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
					if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_CMY)
					{
						goto IL_4A2;
					}
				}
			}
			else if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_HLS)
			{
				if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_E_CHANNEL)
				{
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_CMYK)
					{
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Cmyk;
						this._numChannels = 4;
						return;
					}
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_D_CHANNEL)
					{
						this._numChannels = 13;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
					if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_E_CHANNEL)
					{
						goto IL_4A2;
					}
					this._numChannels = 14;
					this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
					return;
				}
				else
				{
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_F_CHANNEL)
					{
						this._numChannels = 15;
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Multichannel;
						return;
					}
					if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_GRAY)
					{
						this._colorSpaceFamily = ColorContext.StandardColorSpace.Gray;
						this._numChannels = 1;
						return;
					}
					if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_HLS)
					{
						goto IL_4A2;
					}
				}
			}
			else if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_Luv)
			{
				if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_HSV && phDataColorSpace != NativeMethods.ColorSpace.SPACE_Lab && phDataColorSpace != NativeMethods.ColorSpace.SPACE_Luv)
				{
					goto IL_4A2;
				}
			}
			else if (phDataColorSpace <= NativeMethods.ColorSpace.SPACE_XYZ)
			{
				if (phDataColorSpace == NativeMethods.ColorSpace.SPACE_RGB)
				{
					this._colorSpaceFamily = ColorContext.StandardColorSpace.Rgb;
					this._numChannels = 3;
					return;
				}
				if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_XYZ)
				{
					goto IL_4A2;
				}
			}
			else if (phDataColorSpace != NativeMethods.ColorSpace.SPACE_YCbCr && phDataColorSpace != NativeMethods.ColorSpace.SPACE_Yxy)
			{
				goto IL_4A2;
			}
			this._numChannels = 3;
			this._colorSpaceFamily = ColorContext.StandardColorSpace.Unknown;
			return;
			IL_4A2:
			this._numChannels = 0;
			this._colorSpaceFamily = ColorContext.StandardColorSpace.Unknown;
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x000A850D File Offset: 0x000A6B0D
		// Note: this type is marked as 'beforefieldinit'.
		static ColorContext()
		{
			NativeMethods.COLORTYPE[] array = new NativeMethods.COLORTYPE[9];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.0AD352765C5CCE0BF65A16EE5F0BEA1356F4747AE40E39B7AA0CFD74C60DC059).FieldHandle);
			ColorContext._colorTypeFromChannels = array;
			ColorContext._colorProfileResources = "ColorProfiles";
			ColorContext._sRGBProfileName = "sRGB_icm";
		}

		// Token: 0x04000A57 RID: 2647
		private ColorContextHelper _colorContextHelper;

		// Token: 0x04000A58 RID: 2648
		private ColorContext.StandardColorSpace _colorSpaceFamily;

		// Token: 0x04000A59 RID: 2649
		private int _numChannels;

		// Token: 0x04000A5A RID: 2650
		private SecurityCriticalData<Uri> _profileUri;

		// Token: 0x04000A5B RID: 2651
		private SecurityCriticalDataForSet<bool> _isProfileUriNotFromUser;

		// Token: 0x04000A5C RID: 2652
		private ColorContext.AbbreviatedPROFILEHEADER _profileHeader;

		// Token: 0x04000A5D RID: 2653
		private SafeMILHandle _colorContextHandle;

		// Token: 0x04000A5E RID: 2654
		private const int _bufferSizeIncrement = 1048576;

		// Token: 0x04000A5F RID: 2655
		private const int _maximumColorContextLength = 33554432;

		// Token: 0x04000A60 RID: 2656
		private static readonly NativeMethods.COLORTYPE[] _colorTypeFromChannels;

		// Token: 0x04000A61 RID: 2657
		private static readonly string _colorProfileResources;

		// Token: 0x04000A62 RID: 2658
		private static readonly string _sRGBProfileName;

		// Token: 0x0200060B RID: 1547
		internal enum StandardColorSpace
		{
			// Token: 0x040027D8 RID: 10200
			Unknown,
			// Token: 0x040027D9 RID: 10201
			Srgb,
			// Token: 0x040027DA RID: 10202
			ScRgb,
			// Token: 0x040027DB RID: 10203
			Rgb,
			// Token: 0x040027DC RID: 10204
			Cmyk,
			// Token: 0x040027DD RID: 10205
			Gray = 6,
			// Token: 0x040027DE RID: 10206
			Multichannel
		}

		// Token: 0x0200060C RID: 1548
		// (Invoke) Token: 0x06003D62 RID: 15714
		internal delegate int GetColorContextsDelegate(ref uint numContexts, IntPtr[] colorContextPtrs);

		// Token: 0x0200060D RID: 1549
		private struct AbbreviatedPROFILEHEADER
		{
			// Token: 0x040027DF RID: 10207
			public uint phSize;

			// Token: 0x040027E0 RID: 10208
			public uint phCMMType;

			// Token: 0x040027E1 RID: 10209
			public uint phVersion;

			// Token: 0x040027E2 RID: 10210
			public uint phClass;

			// Token: 0x040027E3 RID: 10211
			public NativeMethods.ColorSpace phDataColorSpace;

			// Token: 0x040027E4 RID: 10212
			public uint phConnectionSpace;

			// Token: 0x040027E5 RID: 10213
			public uint phDateTime_0;

			// Token: 0x040027E6 RID: 10214
			public uint phDateTime_1;

			// Token: 0x040027E7 RID: 10215
			public uint phDateTime_2;

			// Token: 0x040027E8 RID: 10216
			public uint phSignature;

			// Token: 0x040027E9 RID: 10217
			public uint phPlatform;

			// Token: 0x040027EA RID: 10218
			public uint phProfileFlags;

			// Token: 0x040027EB RID: 10219
			public uint phManufacturer;

			// Token: 0x040027EC RID: 10220
			public uint phModel;

			// Token: 0x040027ED RID: 10221
			public uint phAttributes_0;

			// Token: 0x040027EE RID: 10222
			public uint phAttributes_1;

			// Token: 0x040027EF RID: 10223
			public uint phRenderingIntent;

			// Token: 0x040027F0 RID: 10224
			public uint phIlluminant_0;

			// Token: 0x040027F1 RID: 10225
			public uint phIlluminant_1;

			// Token: 0x040027F2 RID: 10226
			public uint phIlluminant_2;

			// Token: 0x040027F3 RID: 10227
			public uint phCreator;
		}
	}
}
