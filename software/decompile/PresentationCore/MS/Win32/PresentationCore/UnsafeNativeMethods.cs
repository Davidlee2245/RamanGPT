using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Composition;
using System.Windows.Media.Imaging;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace MS.Win32.PresentationCore
{
	// Token: 0x0200000D RID: 13
	internal static class UnsafeNativeMethods
	{
		// Token: 0x0200000E RID: 14
		internal static class MilCoreApi
		{
			// Token: 0x0600001D RID: 29
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilCompositionEngine_EnterCompositionEngineLock")]
			internal static extern void EnterCompositionEngineLock();

			// Token: 0x0600001E RID: 30
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilCompositionEngine_ExitCompositionEngineLock")]
			internal static extern void ExitCompositionEngineLock();

			// Token: 0x0600001F RID: 31
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilCompositionEngine_EnterMediaSystemLock")]
			internal static extern void EnterMediaSystemLock();

			// Token: 0x06000020 RID: 32
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilCompositionEngine_ExitMediaSystemLock")]
			internal static extern void ExitMediaSystemLock();

			// Token: 0x06000021 RID: 33
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilVersionCheck(uint uiCallerMilSdkVersion);

			// Token: 0x06000022 RID: 34
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern bool WgxConnection_ShouldForceSoftwareForGraphicsStreamClient();

			// Token: 0x06000023 RID: 35
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int WgxConnection_Create(bool requestSynchronousTransport, out IntPtr ppConnection);

			// Token: 0x06000024 RID: 36
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int WgxConnection_Disconnect(IntPtr pTranspManager);

			// Token: 0x06000025 RID: 37
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MILCreateStreamFromStreamDescriptor(ref StreamDescriptor pSD, out IntPtr ppStream);

			// Token: 0x06000026 RID: 38
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern void MilUtility_GetTileBrushMapping(D3DMATRIX* transform, D3DMATRIX* relativeTransform, Stretch stretch, AlignmentX alignmentX, AlignmentY alignmentY, BrushMappingMode viewPortUnits, BrushMappingMode viewBoxUnits, Rect* shapeFillBounds, Rect* contentBounds, ref Rect viewport, ref Rect viewbox, out D3DMATRIX contentToShape, out int brushIsEmpty);

			// Token: 0x06000027 RID: 39
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilUtility_PathGeometryBounds(MIL_PEN_DATA* pPenData, double* pDashArray, MilMatrix3x2D* pWorldMatrix, FillRule fillRule, byte* pPathData, uint nSize, MilMatrix3x2D* pGeometryMatrix, double rTolerance, bool fRelative, bool fSkipHollows, MilRectD* pBounds);

			// Token: 0x06000028 RID: 40
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilUtility_PathGeometryCombine(MilMatrix3x2D* pMatrix, MilMatrix3x2D* pMatrix1, FillRule fillRule1, byte* pPathData1, uint nSize1, MilMatrix3x2D* pMatrix2, FillRule fillRule2, byte* pPathData2, uint nSize2, double rTolerance, bool fRelative, Delegate addFigureCallback, GeometryCombineMode combineMode, out FillRule resultFillRule);

			// Token: 0x06000029 RID: 41
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilUtility_PathGeometryWiden(MIL_PEN_DATA* pPenData, double* pDashArray, MilMatrix3x2D* pMatrix, FillRule fillRule, byte* pPathData, uint nSize, double rTolerance, bool fRelative, Delegate addFigureCallback, out FillRule widenedFillRule);

			// Token: 0x0600002A RID: 42
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilUtility_PathGeometryOutline(MilMatrix3x2D* pMatrix, FillRule fillRule, byte* pPathData, uint nSize, double rTolerance, bool fRelative, Delegate addFigureCallback, out FillRule outlinedFillRule);

			// Token: 0x0600002B RID: 43
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilUtility_PathGeometryFlatten(MilMatrix3x2D* pMatrix, FillRule fillRule, byte* pPathData, uint nSize, double rTolerance, bool fRelative, Delegate addFigureCallback, out FillRule resultFillRule);

			// Token: 0x0600002C RID: 44
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilGlyphCache_SetCreateGlyphBitmapsCallback(MulticastDelegate del);

			// Token: 0x0600002D RID: 45
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilGlyphCache_BeginCommandAtRenderTime(IntPtr pMilSlaveGlyphCacheTarget, byte* pbData, uint cbSize, uint cbExtra);

			// Token: 0x0600002E RID: 46
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilGlyphCache_AppendCommandDataAtRenderTime(IntPtr pMilSlaveGlyphCacheTarget, byte* pbData, uint cbSize);

			// Token: 0x0600002F RID: 47
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilGlyphCache_EndCommandAtRenderTime(IntPtr pMilSlaveGlyphCacheTarget);

			// Token: 0x06000030 RID: 48
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilGlyphRun_SetGeometryAtRenderTime(IntPtr pMilGlyphRunTarget, byte* pCmd, uint cbCmd);

			// Token: 0x06000031 RID: 49
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilGlyphRun_GetGlyphOutline(IntPtr pFontFace, ushort glyphIndex, bool sideways, double renderingEmSize, out byte* pPathGeometryData, out uint pSize, out FillRule pFillRule);

			// Token: 0x06000032 RID: 50
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilGlyphRun_ReleasePathGeometryData(byte* pPathGeometryData);

			// Token: 0x06000033 RID: 51
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilCreateReversePInvokeWrapper(IntPtr pFcn, out IntPtr reversePInvokeWrapper);

			// Token: 0x06000034 RID: 52
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern void MilReleasePInvokePtrBlocking(IntPtr reversePInvokeWrapper);

			// Token: 0x06000035 RID: 53
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern void RenderOptions_ForceSoftwareRenderingModeForProcess(bool fForce);

			// Token: 0x06000036 RID: 54
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern bool RenderOptions_IsSoftwareRenderingForcedForProcess();

			// Token: 0x06000037 RID: 55
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilResource_CreateCWICWrapperBitmap")]
			internal static extern int CreateCWICWrapperBitmap(BitmapSourceSafeMILHandle pIWICBitmapSource, out BitmapSourceSafeMILHandle pCWICWrapperBitmap);
		}

		// Token: 0x0200001B RID: 27
		internal static class WICComponentInfo
		{
			// Token: 0x06000045 RID: 69
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentInfo_GetCLSID_Proxy")]
			internal static extern int GetCLSID(SafeMILHandle THIS_PTR, out Guid pclsid);

			// Token: 0x06000046 RID: 70
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentInfo_GetAuthor_Proxy")]
			internal static extern int GetAuthor(SafeMILHandle THIS_PTR, uint cchAuthor, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzAuthor, out uint pcchActual);

			// Token: 0x06000047 RID: 71
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentInfo_GetVersion_Proxy")]
			internal static extern int GetVersion(SafeMILHandle THIS_PTR, uint cchVersion, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzVersion, out uint pcchActual);

			// Token: 0x06000048 RID: 72
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentInfo_GetSpecVersion_Proxy")]
			internal static extern int GetSpecVersion(SafeMILHandle THIS_PTR, uint cchSpecVersion, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzSpecVersion, out uint pcchActual);

			// Token: 0x06000049 RID: 73
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentInfo_GetFriendlyName_Proxy")]
			internal static extern int GetFriendlyName(SafeMILHandle THIS_PTR, uint cchFriendlyName, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzFriendlyName, out uint pcchActual);
		}

		// Token: 0x0200001D RID: 29
		internal static class WICBitmapCodecInfo
		{
			// Token: 0x0600004F RID: 79
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_GetContainerFormat_Proxy")]
			internal static extern int GetContainerFormat(SafeMILHandle THIS_PTR, out Guid pguidContainerFormat);

			// Token: 0x06000050 RID: 80
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_GetDeviceManufacturer_Proxy")]
			internal static extern int GetDeviceManufacturer(SafeMILHandle THIS_PTR, uint cchDeviceManufacturer, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzDeviceManufacturer, out uint pcchActual);

			// Token: 0x06000051 RID: 81
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_GetDeviceModels_Proxy")]
			internal static extern int GetDeviceModels(SafeMILHandle THIS_PTR, uint cchDeviceModels, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzDeviceModels, out uint pcchActual);

			// Token: 0x06000052 RID: 82
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_GetMimeTypes_Proxy")]
			internal static extern int GetMimeTypes(SafeMILHandle THIS_PTR, uint cchMimeTypes, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzMimeTypes, out uint pcchActual);

			// Token: 0x06000053 RID: 83
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_GetFileExtensions_Proxy")]
			internal static extern int GetFileExtensions(SafeMILHandle THIS_PTR, uint cchFileExtensions, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzFileExtensions, out uint pcchActual);

			// Token: 0x06000054 RID: 84
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_DoesSupportAnimation_Proxy")]
			internal static extern int DoesSupportAnimation(SafeMILHandle THIS_PTR, out bool pfSupportAnimation);

			// Token: 0x06000055 RID: 85
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_DoesSupportLossless_Proxy")]
			internal static extern int DoesSupportLossless(SafeMILHandle THIS_PTR, out bool pfSupportLossless);

			// Token: 0x06000056 RID: 86
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapCodecInfo_DoesSupportMultiframe_Proxy")]
			internal static extern int DoesSupportMultiframe(SafeMILHandle THIS_PTR, out bool pfSupportMultiframe);
		}

		// Token: 0x0200001E RID: 30
		internal static class WICMetadataQueryReader
		{
			// Token: 0x06000057 RID: 87
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryReader_GetContainerFormat_Proxy")]
			internal static extern int GetContainerFormat(SafeMILHandle THIS_PTR, out Guid pguidContainerFormat);

			// Token: 0x06000058 RID: 88
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryReader_GetLocation_Proxy")]
			internal static extern int GetLocation(SafeMILHandle THIS_PTR, uint cchLocation, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzNamespace, out uint pcchActual);

			// Token: 0x06000059 RID: 89
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryReader_GetMetadataByName_Proxy")]
			internal static extern int GetMetadataByName(SafeMILHandle THIS_PTR, [MarshalAs(UnmanagedType.LPWStr)] string wzName, ref PROPVARIANT propValue);

			// Token: 0x0600005A RID: 90
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryReader_GetMetadataByName_Proxy")]
			internal static extern int ContainsMetadataByName(SafeMILHandle THIS_PTR, [MarshalAs(UnmanagedType.LPWStr)] string wzName, IntPtr propVar);

			// Token: 0x0600005B RID: 91
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryReader_GetEnumerator_Proxy")]
			internal static extern int GetEnumerator(SafeMILHandle THIS_PTR, out SafeMILHandle enumString);
		}

		// Token: 0x02000020 RID: 32
		internal static class WICMetadataQueryWriter
		{
			// Token: 0x06000064 RID: 100
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryWriter_SetMetadataByName_Proxy")]
			internal static extern int SetMetadataByName(SafeMILHandle THIS_PTR, [MarshalAs(UnmanagedType.LPWStr)] string wzName, ref PROPVARIANT propValue);

			// Token: 0x06000065 RID: 101
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataQueryWriter_RemoveMetadataByName_Proxy")]
			internal static extern int RemoveMetadataByName(SafeMILHandle THIS_PTR, [MarshalAs(UnmanagedType.LPWStr)] string wzName);
		}

		// Token: 0x02000021 RID: 33
		internal static class WICFastMetadataEncoder
		{
			// Token: 0x06000066 RID: 102
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICFastMetadataEncoder_Commit_Proxy")]
			internal static extern int Commit(SafeMILHandle THIS_PTR);

			// Token: 0x06000067 RID: 103
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICFastMetadataEncoder_GetMetadataQueryWriter_Proxy")]
			internal static extern int GetMetadataQueryWriter(SafeMILHandle THIS_PTR, out SafeMILHandle ppIQueryWriter);
		}

		// Token: 0x02000022 RID: 34
		internal static class EnumString
		{
			// Token: 0x06000068 RID: 104
			[DllImport("WindowsCodecs.dll", EntryPoint = "IEnumString_Next_WIC_Proxy")]
			internal static extern int Next(SafeMILHandle THIS_PTR, int celt, ref IntPtr rgElt, ref int pceltFetched);

			// Token: 0x06000069 RID: 105
			[DllImport("WindowsCodecs.dll", EntryPoint = "IEnumString_Reset_WIC_Proxy")]
			internal static extern int Reset(SafeMILHandle THIS_PTR);
		}

		// Token: 0x02000023 RID: 35
		internal static class IPropertyBag2
		{
			// Token: 0x0600006A RID: 106
			[DllImport("WindowsCodecs.dll", EntryPoint = "IPropertyBag2_Write_Proxy")]
			internal static extern int Write(SafeMILHandle THIS_PTR, uint cProperties, ref PROPBAG2 propBag, ref PROPVARIANT propValue);
		}

		// Token: 0x02000025 RID: 37
		internal static class WICBitmapSource
		{
			// Token: 0x0600006D RID: 109
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_GetSize_Proxy")]
			internal static extern int GetSize(SafeMILHandle THIS_PTR, out uint puiWidth, out uint puiHeight);

			// Token: 0x0600006E RID: 110
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_GetPixelFormat_Proxy")]
			internal static extern int GetPixelFormat(SafeMILHandle THIS_PTR, out Guid pPixelFormatEnum);

			// Token: 0x0600006F RID: 111
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_GetResolution_Proxy")]
			internal static extern int GetResolution(SafeMILHandle THIS_PTR, out double pDpiX, out double pDpiY);

			// Token: 0x06000070 RID: 112
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_CopyPalette_Proxy")]
			internal static extern int CopyPalette(SafeMILHandle THIS_PTR, SafeMILHandle pIPalette);

			// Token: 0x06000071 RID: 113
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_CopyPixels_Proxy")]
			internal static extern int CopyPixels(SafeMILHandle THIS_PTR, ref Int32Rect prc, uint cbStride, uint cbBufferSize, IntPtr pvPixels);
		}

		// Token: 0x02000026 RID: 38
		internal static class WICBitmapDecoder
		{
			// Token: 0x06000072 RID: 114
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetDecoderInfo_Proxy")]
			internal static extern int GetDecoderInfo(SafeMILHandle THIS_PTR, out SafeMILHandle ppIDecoderInfo);

			// Token: 0x06000073 RID: 115
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_CopyPalette_Proxy")]
			internal static extern int CopyPalette(SafeMILHandle THIS_PTR, SafeMILHandle pIPalette);

			// Token: 0x06000074 RID: 116
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetPreview_Proxy")]
			internal static extern int GetPreview(SafeMILHandle THIS_PTR, out IntPtr ppIBitmapSource);

			// Token: 0x06000075 RID: 117
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetColorContexts_Proxy")]
			internal static extern int GetColorContexts(SafeMILHandle THIS_PTR, uint count, IntPtr[] ppIColorContext, out uint pActualCount);

			// Token: 0x06000076 RID: 118
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetThumbnail_Proxy")]
			internal static extern int GetThumbnail(SafeMILHandle THIS_PTR, out IntPtr ppIThumbnail);

			// Token: 0x06000077 RID: 119
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetMetadataQueryReader_Proxy")]
			internal static extern int GetMetadataQueryReader(SafeMILHandle THIS_PTR, out IntPtr ppIQueryReader);

			// Token: 0x06000078 RID: 120
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetFrameCount_Proxy")]
			internal static extern int GetFrameCount(SafeMILHandle THIS_PTR, out uint pFrameCount);

			// Token: 0x06000079 RID: 121
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetFrame_Proxy")]
			internal static extern int GetFrame(SafeMILHandle THIS_PTR, uint index, out IntPtr ppIFrameDecode);
		}

		// Token: 0x02000027 RID: 39
		internal static class WICBitmapFrameDecode
		{
			// Token: 0x0600007A RID: 122
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameDecode_GetThumbnail_Proxy")]
			internal static extern int GetThumbnail(SafeMILHandle THIS_PTR, out IntPtr ppIThumbnail);

			// Token: 0x0600007B RID: 123
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameDecode_GetMetadataQueryReader_Proxy")]
			internal static extern int GetMetadataQueryReader(SafeMILHandle THIS_PTR, out IntPtr ppIQueryReader);

			// Token: 0x0600007C RID: 124
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameDecode_GetColorContexts_Proxy")]
			internal static extern int GetColorContexts(SafeMILHandle THIS_PTR, uint count, IntPtr[] ppIColorContext, out uint pActualCount);
		}

		// Token: 0x02000028 RID: 40
		internal static class MILUnknown
		{
			// Token: 0x0600007D RID: 125
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILAddRef")]
			internal static extern uint AddRef(SafeMILHandle pIUnkown);

			// Token: 0x0600007E RID: 126
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILAddRef")]
			internal static extern uint AddRef(SafeReversePInvokeWrapper pIUnknown);

			// Token: 0x0600007F RID: 127
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILRelease")]
			internal static extern int Release(IntPtr pIUnkown);

			// Token: 0x06000080 RID: 128 RVA: 0x00085B02 File Offset: 0x00084102
			internal static void ReleaseInterface(ref IntPtr ptr)
			{
				if (ptr != IntPtr.Zero)
				{
					UnsafeNativeMethods.MILUnknown.Release(ptr);
					ptr = IntPtr.Zero;
				}
			}

			// Token: 0x06000081 RID: 129
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILQueryInterface")]
			internal static extern int QueryInterface(IntPtr pIUnknown, ref Guid guid, out IntPtr ppvObject);

			// Token: 0x06000082 RID: 130
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILQueryInterface")]
			internal static extern int QueryInterface(SafeMILHandle pIUnknown, ref Guid guid, out IntPtr ppvObject);
		}

		// Token: 0x0200002A RID: 42
		internal static class WICStream
		{
			// Token: 0x06000086 RID: 134
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICStream_InitializeFromIStream_Proxy")]
			internal static extern int InitializeFromIStream(IntPtr pIWICStream, IntPtr pIStream);

			// Token: 0x06000087 RID: 135
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICStream_InitializeFromMemory_Proxy")]
			internal static extern int InitializeFromMemory(IntPtr pIWICStream, IntPtr pbBuffer, uint cbSize);
		}

		// Token: 0x0200002B RID: 43
		internal static class WindowsCodecApi
		{
			// Token: 0x06000088 RID: 136
			[DllImport("WindowsCodecs.dll", EntryPoint = "WICCreateBitmapFromSection")]
			internal static extern int CreateBitmapFromSection(uint width, uint height, ref Guid pixelFormatGuid, IntPtr hSection, uint stride, uint offset, out BitmapSourceSafeMILHandle ppIBitmap);
		}

		// Token: 0x0200002C RID: 44
		internal static class WICBitmapFrameEncode
		{
			// Token: 0x06000089 RID: 137
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, SafeMILHandle pIEncoderOptions);

			// Token: 0x0600008A RID: 138
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_Commit_Proxy")]
			internal static extern int Commit(SafeMILHandle THIS_PTR);

			// Token: 0x0600008B RID: 139
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_SetSize_Proxy")]
			internal static extern int SetSize(SafeMILHandle THIS_PTR, int width, int height);

			// Token: 0x0600008C RID: 140
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_SetResolution_Proxy")]
			internal static extern int SetResolution(SafeMILHandle THIS_PTR, double dpiX, double dpiY);

			// Token: 0x0600008D RID: 141
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_WriteSource_Proxy")]
			internal static extern int WriteSource(SafeMILHandle THIS_PTR, SafeMILHandle pIBitmapSource, ref Int32Rect r);

			// Token: 0x0600008E RID: 142
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_SetThumbnail_Proxy")]
			internal static extern int SetThumbnail(SafeMILHandle THIS_PTR, SafeMILHandle pIThumbnail);

			// Token: 0x0600008F RID: 143
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_GetMetadataQueryWriter_Proxy")]
			internal static extern int GetMetadataQueryWriter(SafeMILHandle THIS_PTR, out SafeMILHandle ppIQueryWriter);

			// Token: 0x06000090 RID: 144
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFrameEncode_SetColorContexts_Proxy")]
			internal static extern int SetColorContexts(SafeMILHandle THIS_PTR, uint nIndex, IntPtr[] ppIColorContext);
		}

		// Token: 0x0200002D RID: 45
		internal static class WICBitmapEncoder
		{
			// Token: 0x06000091 RID: 145
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, IntPtr pStream, WICBitmapEncodeCacheOption option);

			// Token: 0x06000092 RID: 146
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_GetEncoderInfo_Proxy")]
			internal static extern int GetEncoderInfo(SafeMILHandle THIS_PTR, out SafeMILHandle ppIEncoderInfo);

			// Token: 0x06000093 RID: 147
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_CreateNewFrame_Proxy")]
			internal static extern int CreateNewFrame(SafeMILHandle THIS_PTR, out SafeMILHandle ppIFramEncode, out SafeMILHandle ppIEncoderOptions);

			// Token: 0x06000094 RID: 148
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_SetThumbnail_Proxy")]
			internal static extern int SetThumbnail(SafeMILHandle THIS_PTR, SafeMILHandle pIThumbnail);

			// Token: 0x06000095 RID: 149
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_SetPalette_Proxy")]
			internal static extern int SetPalette(SafeMILHandle THIS_PTR, SafeMILHandle pIPalette);

			// Token: 0x06000096 RID: 150
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_GetMetadataQueryWriter_Proxy")]
			internal static extern int GetMetadataQueryWriter(SafeMILHandle THIS_PTR, out SafeMILHandle ppIQueryWriter);

			// Token: 0x06000097 RID: 151
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapEncoder_Commit_Proxy")]
			internal static extern int Commit(SafeMILHandle THIS_PTR);
		}

		// Token: 0x0200002F RID: 47
		internal static class WICPalette
		{
			// Token: 0x06000098 RID: 152
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_InitializePredefined_Proxy")]
			internal static extern int InitializePredefined(SafeMILHandle THIS_PTR, WICPaletteType ePaletteType, bool fAddTransparentColor);

			// Token: 0x06000099 RID: 153
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_InitializeCustom_Proxy")]
			internal static extern int InitializeCustom(SafeMILHandle THIS_PTR, IntPtr pColors, int colorCount);

			// Token: 0x0600009A RID: 154
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_InitializeFromBitmap_Proxy")]
			internal static extern int InitializeFromBitmap(SafeMILHandle THIS_PTR, SafeMILHandle pISurface, int colorCount, bool fAddTransparentColor);

			// Token: 0x0600009B RID: 155
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_InitializeFromPalette_Proxy")]
			internal static extern int InitializeFromPalette(IntPtr THIS_PTR, SafeMILHandle pIWICPalette);

			// Token: 0x0600009C RID: 156
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_GetType_Proxy")]
			internal static extern int GetType(SafeMILHandle THIS_PTR, out WICPaletteType pePaletteType);

			// Token: 0x0600009D RID: 157
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_GetColorCount_Proxy")]
			internal static extern int GetColorCount(SafeMILHandle THIS_PTR, out int pColorCount);

			// Token: 0x0600009E RID: 158
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_GetColors_Proxy")]
			internal static extern int GetColors(SafeMILHandle THIS_PTR, int colorCount, IntPtr pColors, out int pcActualCount);

			// Token: 0x0600009F RID: 159
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPalette_HasAlpha_Proxy")]
			internal static extern int HasAlpha(SafeMILHandle THIS_PTR, out bool pfHasAlpha);
		}

		// Token: 0x02000031 RID: 49
		internal static class WICImagingFactory
		{
			// Token: 0x060000A0 RID: 160
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateDecoderFromStream_Proxy")]
			internal static extern int CreateDecoderFromStream(IntPtr pICodecFactory, IntPtr pIStream, ref Guid guidVendor, uint metadataFlags, out IntPtr ppIDecode);

			// Token: 0x060000A1 RID: 161
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateDecoderFromFileHandle_Proxy")]
			internal static extern int CreateDecoderFromFileHandle(IntPtr pICodecFactory, SafeFileHandle hFileHandle, ref Guid guidVendor, uint metadataFlags, out IntPtr ppIDecode);

			// Token: 0x060000A2 RID: 162
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateComponentInfo_Proxy")]
			internal static extern int CreateComponentInfo(IntPtr pICodecFactory, ref Guid clsidComponent, out IntPtr ppIComponentInfo);

			// Token: 0x060000A3 RID: 163
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreatePalette_Proxy")]
			internal static extern int CreatePalette(IntPtr pICodecFactory, out SafeMILHandle ppIPalette);

			// Token: 0x060000A4 RID: 164
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateFormatConverter_Proxy")]
			internal static extern int CreateFormatConverter(IntPtr pICodecFactory, out BitmapSourceSafeMILHandle ppFormatConverter);

			// Token: 0x060000A5 RID: 165
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapScaler_Proxy")]
			internal static extern int CreateBitmapScaler(IntPtr pICodecFactory, out BitmapSourceSafeMILHandle ppBitmapScaler);

			// Token: 0x060000A6 RID: 166
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapClipper_Proxy")]
			internal static extern int CreateBitmapClipper(IntPtr pICodecFactory, out BitmapSourceSafeMILHandle ppBitmapClipper);

			// Token: 0x060000A7 RID: 167
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapFlipRotator_Proxy")]
			internal static extern int CreateBitmapFlipRotator(IntPtr pICodecFactory, out BitmapSourceSafeMILHandle ppBitmapFlipRotator);

			// Token: 0x060000A8 RID: 168
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateStream_Proxy")]
			internal static extern int CreateStream(IntPtr pICodecFactory, out IntPtr ppIStream);

			// Token: 0x060000A9 RID: 169
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateEncoder_Proxy")]
			internal static extern int CreateEncoder(IntPtr pICodecFactory, ref Guid guidContainerFormat, ref Guid guidVendor, out SafeMILHandle ppICodec);

			// Token: 0x060000AA RID: 170
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapFromSource_Proxy")]
			internal static extern int CreateBitmapFromSource(IntPtr THIS_PTR, SafeMILHandle pIBitmapSource, WICBitmapCreateCacheOptions options, out BitmapSourceSafeMILHandle ppIBitmap);

			// Token: 0x060000AB RID: 171
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapFromMemory_Proxy")]
			internal static extern int CreateBitmapFromMemory(IntPtr THIS_PTR, uint width, uint height, ref Guid pixelFormatGuid, uint stride, uint cbBufferSize, IntPtr pvPixels, out BitmapSourceSafeMILHandle ppIBitmap);

			// Token: 0x060000AC RID: 172
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmap_Proxy")]
			internal static extern int CreateBitmap(IntPtr THIS_PTR, uint width, uint height, ref Guid pixelFormatGuid, WICBitmapCreateCacheOptions options, out BitmapSourceSafeMILHandle ppIBitmap);

			// Token: 0x060000AD RID: 173
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapFromHBITMAP_Proxy")]
			internal static extern int CreateBitmapFromHBITMAP(IntPtr THIS_PTR, IntPtr hBitmap, IntPtr hPalette, WICBitmapAlphaChannelOption options, out BitmapSourceSafeMILHandle ppIBitmap);

			// Token: 0x060000AE RID: 174
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapFromHICON_Proxy")]
			internal static extern int CreateBitmapFromHICON(IntPtr THIS_PTR, IntPtr hIcon, out BitmapSourceSafeMILHandle ppIBitmap);

			// Token: 0x060000AF RID: 175
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateFastMetadataEncoderFromDecoder_Proxy")]
			internal static extern int CreateFastMetadataEncoderFromDecoder(IntPtr THIS_PTR, SafeMILHandle pIDecoder, out SafeMILHandle ppIFME);

			// Token: 0x060000B0 RID: 176
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateFastMetadataEncoderFromFrameDecode_Proxy")]
			internal static extern int CreateFastMetadataEncoderFromFrameDecode(IntPtr THIS_PTR, BitmapSourceSafeMILHandle pIFrameDecode, out SafeMILHandle ppIBitmap);

			// Token: 0x060000B1 RID: 177
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateQueryWriter_Proxy")]
			internal static extern int CreateQueryWriter(IntPtr THIS_PTR, ref Guid metadataFormat, ref Guid guidVendor, out IntPtr queryWriter);

			// Token: 0x060000B2 RID: 178
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateQueryWriterFromReader_Proxy")]
			internal static extern int CreateQueryWriterFromReader(IntPtr THIS_PTR, SafeMILHandle queryReader, ref Guid guidVendor, out IntPtr queryWriter);
		}

		// Token: 0x02000034 RID: 52
		internal static class WICComponentFactory
		{
			// Token: 0x060000B3 RID: 179
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentFactory_CreateMetadataWriterFromReader_Proxy")]
			internal static extern int CreateMetadataWriterFromReader(IntPtr pICodecFactory, SafeMILHandle pIMetadataReader, ref Guid guidVendor, out IntPtr metadataWriter);

			// Token: 0x060000B4 RID: 180
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICComponentFactory_CreateQueryWriterFromBlockWriter_Proxy")]
			internal static extern int CreateQueryWriterFromBlockWriter(IntPtr pICodecFactory, IntPtr pIBlockWriter, ref IntPtr ppIQueryWriter);
		}

		// Token: 0x02000035 RID: 53
		internal static class WICMetadataBlockReader
		{
			// Token: 0x060000B5 RID: 181
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataBlockReader_GetCount_Proxy")]
			internal static extern int GetCount(IntPtr pIBlockReader, out uint count);

			// Token: 0x060000B6 RID: 182
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICMetadataBlockReader_GetReaderByIndex_Proxy")]
			internal static extern int GetReaderByIndex(IntPtr pIBlockReader, uint index, out SafeMILHandle pIMetadataReader);
		}

		// Token: 0x02000036 RID: 54
		internal static class WICPixelFormatInfo
		{
			// Token: 0x060000B7 RID: 183
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPixelFormatInfo_GetBitsPerPixel_Proxy")]
			internal static extern int GetBitsPerPixel(IntPtr pIPixelFormatInfo, out uint uiBitsPerPixel);

			// Token: 0x060000B8 RID: 184
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPixelFormatInfo_GetChannelCount_Proxy")]
			internal static extern int GetChannelCount(IntPtr pIPixelFormatInfo, out uint uiChannelCount);

			// Token: 0x060000B9 RID: 185
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICPixelFormatInfo_GetChannelMask_Proxy")]
			internal unsafe static extern int GetChannelMask(IntPtr pIPixelFormatInfo, uint uiChannelIndex, uint cbMaskBuffer, byte* pbMaskBuffer, out uint cbActual);
		}

		// Token: 0x02000037 RID: 55
		internal static class WICBitmapClipper
		{
			// Token: 0x060000BA RID: 186
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapClipper_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, SafeMILHandle source, ref Int32Rect prc);
		}

		// Token: 0x02000038 RID: 56
		internal static class WICBitmapFlipRotator
		{
			// Token: 0x060000BB RID: 187
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFlipRotator_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, SafeMILHandle source, WICBitmapTransformOptions options);
		}

		// Token: 0x0200003A RID: 58
		internal static class WICBitmapScaler
		{
			// Token: 0x060000BC RID: 188
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapScaler_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, SafeMILHandle source, uint width, uint height, WICInterpolationMode mode);
		}

		// Token: 0x0200003C RID: 60
		internal static class WICFormatConverter
		{
			// Token: 0x060000BD RID: 189
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICFormatConverter_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, SafeMILHandle source, ref Guid dstFormat, DitherType dither, SafeMILHandle bitmapPalette, double alphaThreshold, WICPaletteType paletteTranslate);
		}

		// Token: 0x0200003E RID: 62
		internal static class IWICColorContext
		{
			// Token: 0x060000BE RID: 190
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICColorContext_InitializeFromMemory_Proxy")]
			internal static extern int InitializeFromMemory(SafeMILHandle THIS_PTR, byte[] pbBuffer, uint cbBufferSize);

			// Token: 0x060000BF RID: 191
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "IWICColorContext_GetProfileBytes_Proxy")]
			internal static extern int GetProfileBytes(SafeMILHandle THIS_PTR, uint cbBuffer, byte[] pbBuffer, out uint pcbActual);

			// Token: 0x060000C0 RID: 192
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "IWICColorContext_GetType_Proxy")]
			internal static extern int GetType(SafeMILHandle THIS_PTR, out UnsafeNativeMethods.IWICColorContext.WICColorContextType pType);

			// Token: 0x060000C1 RID: 193
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "IWICColorContext_GetExifColorSpace_Proxy")]
			internal static extern int GetExifColorSpace(SafeMILHandle THIS_PTR, out uint pValue);

			// Token: 0x0200003F RID: 63
			internal enum WICColorContextType : uint
			{
				// Token: 0x040000A0 RID: 160
				WICColorContextUninitialized,
				// Token: 0x040000A1 RID: 161
				WICColorContextProfile,
				// Token: 0x040000A2 RID: 162
				WICColorContextExifColorSpace
			}
		}

		// Token: 0x02000040 RID: 64
		internal static class WICColorTransform
		{
			// Token: 0x060000C2 RID: 194
			[DllImport("WindowsCodecsExt.dll", EntryPoint = "IWICColorTransform_Initialize_Proxy")]
			internal static extern int Initialize(SafeMILHandle THIS_PTR, SafeMILHandle source, SafeMILHandle pIContextSource, SafeMILHandle pIContextDest, ref Guid pixelFmtDest);
		}

		// Token: 0x02000041 RID: 65
		internal static class WICBitmap
		{
			// Token: 0x060000C3 RID: 195
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmap_Lock_Proxy")]
			internal static extern int Lock(SafeMILHandle THIS_PTR, ref Int32Rect prcLock, LockFlags flags, out SafeMILHandle ppILock);

			// Token: 0x060000C4 RID: 196
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmap_SetResolution_Proxy")]
			internal static extern int SetResolution(SafeMILHandle THIS_PTR, double dpiX, double dpiY);

			// Token: 0x060000C5 RID: 197
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmap_SetPalette_Proxy")]
			internal static extern int SetPalette(SafeMILHandle THIS_PTR, SafeMILHandle pIPalette);
		}

		// Token: 0x02000043 RID: 67
		internal static class WICBitmapLock
		{
			// Token: 0x060000C6 RID: 198
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapLock_GetStride_Proxy")]
			internal static extern int GetStride(SafeMILHandle pILock, ref uint pcbStride);

			// Token: 0x060000C7 RID: 199
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapLock_GetDataPointer_STA_Proxy")]
			internal static extern int GetDataPointer(SafeMILHandle pILock, ref uint pcbBufferSize, ref IntPtr ppbData);
		}

		// Token: 0x02000044 RID: 68
		internal static class WICCodec
		{
			// Token: 0x060000C8 RID: 200
			[DllImport("WindowsCodecs.dll", EntryPoint = "WICCreateImagingFactory_Proxy")]
			internal static extern int CreateImagingFactory(uint SDKVersion, out IntPtr ppICodecFactory);

			// Token: 0x060000C9 RID: 201
			[DllImport("WindowsCodecs.dll")]
			internal static extern int WICConvertBitmapSource(ref Guid dstPixelFormatGuid, SafeMILHandle pISrc, out BitmapSourceSafeMILHandle ppIDst);

			// Token: 0x060000CA RID: 202
			[DllImport("WindowsCodecs.dll", EntryPoint = "WICSetEncoderFormat_Proxy")]
			internal static extern int WICSetEncoderFormat(SafeMILHandle pSourceIn, SafeMILHandle pIPalette, SafeMILHandle pIFrameEncode, out SafeMILHandle ppSourceOut);

			// Token: 0x060000CB RID: 203
			[DllImport("WindowsCodecs.dll")]
			internal static extern int WICMapGuidToShortName(ref Guid guid, uint cchName, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder wzName, ref uint pcchActual);

			// Token: 0x060000CC RID: 204
			[DllImport("WindowsCodecs.dll")]
			internal static extern int WICMapShortNameToGuid([MarshalAs(UnmanagedType.LPWStr)] string wzName, ref Guid guid);

			// Token: 0x060000CD RID: 205
			[DllImport("WindowsCodecsExt.dll", EntryPoint = "WICCreateColorTransform_Proxy")]
			internal static extern int CreateColorTransform(out BitmapSourceSafeMILHandle ppWICColorTransform);

			// Token: 0x060000CE RID: 206
			[DllImport("WindowsCodecs.dll", EntryPoint = "WICCreateColorContext_Proxy")]
			internal static extern int CreateColorContext(IntPtr pICodecFactory, out SafeMILHandle ppColorContext);

			// Token: 0x060000CF RID: 207
			[DllImport("ole32.dll")]
			internal static extern int CoInitialize(IntPtr reserved);

			// Token: 0x060000D0 RID: 208
			[DllImport("ole32.dll")]
			internal static extern void CoUninitialize();

			// Token: 0x040000A6 RID: 166
			internal const int WINCODEC_SDK_VERSION = 566;
		}

		// Token: 0x02000045 RID: 69
		internal static class Mscms
		{
			// Token: 0x060000D1 RID: 209
			[DllImport("mscms.dll")]
			internal static extern ColorTransformHandle CreateMultiProfileTransform(IntPtr[] pahProfiles, uint nProfiles, uint[] padwIntent, uint nIntents, uint dwFlags, uint indexPreferredCMM);

			// Token: 0x060000D2 RID: 210
			[DllImport("mscms.dll", SetLastError = true)]
			internal static extern bool DeleteColorTransform(IntPtr hColorTransform);

			// Token: 0x060000D3 RID: 211
			[DllImport("mscms.dll")]
			internal static extern int TranslateColors(ColorTransformHandle hColorTransform, IntPtr paInputColors, uint nColors, uint ctInput, IntPtr paOutputColors, uint ctOutput);

			// Token: 0x060000D4 RID: 212
			[DllImport("mscms.dll")]
			internal static extern SafeProfileHandle OpenColorProfile(ref UnsafeNativeMethods.PROFILE pProfile, uint dwDesiredAccess, uint dwShareMode, uint dwCreationMode);

			// Token: 0x060000D5 RID: 213
			[DllImport("mscms.dll", SetLastError = true)]
			internal static extern bool CloseColorProfile(IntPtr phProfile);

			// Token: 0x060000D6 RID: 214
			[DllImport("mscms.dll", SetLastError = true)]
			internal static extern bool GetColorProfileHeader(SafeProfileHandle phProfile, out UnsafeNativeMethods.PROFILEHEADER pHeader);

			// Token: 0x060000D7 RID: 215
			[DllImport("mscms.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
			internal static extern int GetColorDirectory(IntPtr pMachineName, StringBuilder pBuffer, out uint pdwSize);

			// Token: 0x060000D8 RID: 216
			[DllImport("mscms.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
			internal static extern int GetStandardColorSpaceProfile(IntPtr pMachineName, uint dwProfileID, StringBuilder pProfileName, out uint pdwSize);

			// Token: 0x060000D9 RID: 217
			[DllImport("mscms.dll", SetLastError = true)]
			internal static extern bool GetColorProfileFromHandle(SafeProfileHandle hProfile, byte[] pBuffer, ref uint pdwSize);
		}

		// Token: 0x02000048 RID: 72
		internal static class MILFactory2
		{
			// Token: 0x060000E0 RID: 224
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILCreateFactory")]
			internal static extern int CreateFactory(out IntPtr ppIFactory, uint SDKVersion);

			// Token: 0x060000E1 RID: 225
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILFactoryCreateMediaPlayer")]
			internal static extern int CreateMediaPlayer(IntPtr THIS_PTR, SafeMILHandle pEventProxy, bool canOpenAllMedia, out SafeMediaHandle ppMedia);

			// Token: 0x060000E2 RID: 226
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILFactoryCreateBitmapRenderTarget")]
			internal static extern int CreateBitmapRenderTarget(IntPtr THIS_PTR, uint width, uint height, PixelFormatEnum pixelFormatEnum, float dpiX, float dpiY, MILRTInitializationFlags dwFlags, out SafeMILHandle ppIRenderTargetBitmap);

			// Token: 0x060000E3 RID: 227
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILFactoryCreateSWRenderTargetForBitmap")]
			internal static extern int CreateBitmapRenderTargetForBitmap(IntPtr THIS_PTR, BitmapSourceSafeMILHandle pIBitmap, out SafeMILHandle ppIRenderTargetBitmap);
		}

		// Token: 0x0200004C RID: 76
		internal static class InteropDeviceBitmap
		{
			// Token: 0x060000E7 RID: 231
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "InteropDeviceBitmap_Create")]
			internal static extern int Create(IntPtr d3dResource, double dpiX, double dpiY, uint version, UnsafeNativeMethods.InteropDeviceBitmap.FrontBufferAvailableCallback pfnCallback, bool isSoftwareFallbackEnabled, out SafeMILHandle ppInteropDeviceBitmap, out uint pixelWidth, out uint pixelHeight);

			// Token: 0x060000E8 RID: 232
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "InteropDeviceBitmap_Detach")]
			internal static extern void Detach(SafeMILHandle pInteropDeviceBitmap);

			// Token: 0x060000E9 RID: 233
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "InteropDeviceBitmap_AddDirtyRect")]
			internal static extern int AddDirtyRect(int x, int y, int w, int h, SafeMILHandle pInteropDeviceBitmap);

			// Token: 0x060000EA RID: 234
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "InteropDeviceBitmap_GetAsSoftwareBitmap")]
			internal static extern int GetAsSoftwareBitmap(SafeMILHandle pInteropDeviceBitmap, out BitmapSourceSafeMILHandle pIWICBitmapSource);

			// Token: 0x0200004D RID: 77
			// (Invoke) Token: 0x060000EC RID: 236
			internal delegate void FrontBufferAvailableCallback(bool lost, uint version);
		}
	}
}
