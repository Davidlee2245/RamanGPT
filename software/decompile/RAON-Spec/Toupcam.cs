using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000002 RID: 2
public class Toupcam : IDisposable
{
	// Token: 0x06000001 RID: 1
	[DllImport("kernel32.dll")]
	public static extern void CopyMemory(IntPtr Destination, IntPtr Source, IntPtr Length);

	// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
	public static IntPtr IncIntPtr(IntPtr p, int offset)
	{
		return new IntPtr(p.ToInt64() + (long)offset);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
	private static bool IsUnicode()
	{
		return Environment.OSVersion.Platform == PlatformID.Win32NT;
	}

	// Token: 0x06000004 RID: 4
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.LPWStr)]
	private static extern string Toupcam_Version();

	// Token: 0x06000005 RID: 5
	[Obsolete("Use Toupcam_EnumV2")]
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_Enum(IntPtr ti);

	// Token: 0x06000006 RID: 6
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_EnumV2(IntPtr ti);

	// Token: 0x06000007 RID: 7
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern Toupcam.SafeCamHandle Toupcam_Open([MarshalAs(UnmanagedType.LPWStr)] string id);

	// Token: 0x06000008 RID: 8
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern Toupcam.SafeCamHandle Toupcam_OpenByIndex(uint index);

	// Token: 0x06000009 RID: 9
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_StartPullModeWithWndMsg(Toupcam.SafeCamHandle h, IntPtr hWnd, uint nMsg);

	// Token: 0x0600000A RID: 10
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_StartPullModeWithCallback(Toupcam.SafeCamHandle h, Toupcam.EVENT_CALLBACK pEventCallback, IntPtr pCallbackCtx);

	// Token: 0x0600000B RID: 11
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullImage(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, out uint pnWidth, out uint pnHeight);

	// Token: 0x0600000C RID: 12
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullStillImage(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, out uint pnWidth, out uint pnHeight);

	// Token: 0x0600000D RID: 13
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullImageWithRowPitch(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, int rowPitch, out uint pnWidth, out uint pnHeight);

	// Token: 0x0600000E RID: 14
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullStillImageWithRowPitch(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, int rowPitch, out uint pnWidth, out uint pnHeight);

	// Token: 0x0600000F RID: 15
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullImageV2(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, out Toupcam.FrameInfoV2 pInfo);

	// Token: 0x06000010 RID: 16
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullStillImageV2(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, out Toupcam.FrameInfoV2 pInfo);

	// Token: 0x06000011 RID: 17
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullImageWithRowPitchV2(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, int rowPitch, out Toupcam.FrameInfoV2 pInfo);

	// Token: 0x06000012 RID: 18
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_PullStillImageWithRowPitchV2(Toupcam.SafeCamHandle h, IntPtr pImageData, int bits, int rowPitch, out Toupcam.FrameInfoV2 pInfo);

	// Token: 0x06000013 RID: 19
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_StartPushModeV3(Toupcam.SafeCamHandle h, Toupcam.DATA_CALLBACK_V3 pDataCallback, IntPtr pDataCallbackCtx, Toupcam.EVENT_CALLBACK pEventCallback, IntPtr pEventCallbackCtx);

	// Token: 0x06000014 RID: 20
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Stop(Toupcam.SafeCamHandle h);

	// Token: 0x06000015 RID: 21
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Pause(Toupcam.SafeCamHandle h, int bPause);

	// Token: 0x06000016 RID: 22
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Snap(Toupcam.SafeCamHandle h, uint nResolutionIndex);

	// Token: 0x06000017 RID: 23
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_SnapN(Toupcam.SafeCamHandle h, uint nResolutionIndex, uint nNumber);

	// Token: 0x06000018 RID: 24
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Trigger(Toupcam.SafeCamHandle h, ushort nNumber);

	// Token: 0x06000019 RID: 25
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Size(Toupcam.SafeCamHandle h, int nWidth, int nHeight);

	// Token: 0x0600001A RID: 26
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Size(Toupcam.SafeCamHandle h, out int nWidth, out int nHeight);

	// Token: 0x0600001B RID: 27
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_eSize(Toupcam.SafeCamHandle h, uint nResolutionIndex);

	// Token: 0x0600001C RID: 28
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_eSize(Toupcam.SafeCamHandle h, out uint nResolutionIndex);

	// Token: 0x0600001D RID: 29
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_FinalSize(Toupcam.SafeCamHandle h, out int nWidth, out int nHeight);

	// Token: 0x0600001E RID: 30
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_get_ResolutionNumber(Toupcam.SafeCamHandle h);

	// Token: 0x0600001F RID: 31
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Resolution(Toupcam.SafeCamHandle h, uint nResolutionIndex, out int pWidth, out int pHeight);

	// Token: 0x06000020 RID: 32
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ResolutionRatio(Toupcam.SafeCamHandle h, uint nResolutionIndex, out int pNumerator, out int pDenominator);

	// Token: 0x06000021 RID: 33
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_get_Field(Toupcam.SafeCamHandle h);

	// Token: 0x06000022 RID: 34
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_RawFormat(Toupcam.SafeCamHandle h, out uint nFourCC, out uint bitdepth);

	// Token: 0x06000023 RID: 35
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_RealTime(Toupcam.SafeCamHandle h, int val);

	// Token: 0x06000024 RID: 36
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_RealTime(Toupcam.SafeCamHandle h, out int val);

	// Token: 0x06000025 RID: 37
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Flush(Toupcam.SafeCamHandle h);

	// Token: 0x06000026 RID: 38
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Temperature(Toupcam.SafeCamHandle h, out short pTemperature);

	// Token: 0x06000027 RID: 39
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Temperature(Toupcam.SafeCamHandle h, short nTemperature);

	// Token: 0x06000028 RID: 40
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Roi(Toupcam.SafeCamHandle h, out uint pxOffset, out uint pyOffset, out uint pxWidth, out uint pyHeight);

	// Token: 0x06000029 RID: 41
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Roi(Toupcam.SafeCamHandle h, uint xOffset, uint yOffset, uint xWidth, uint yHeight);

	// Token: 0x0600002A RID: 42
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_AutoExpoEnable(Toupcam.SafeCamHandle h, out int bAutoExposure);

	// Token: 0x0600002B RID: 43
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_AutoExpoEnable(Toupcam.SafeCamHandle h, int bAutoExposure);

	// Token: 0x0600002C RID: 44
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_AutoExpoTarget(Toupcam.SafeCamHandle h, out ushort Target);

	// Token: 0x0600002D RID: 45
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_AutoExpoTarget(Toupcam.SafeCamHandle h, ushort Target);

	// Token: 0x0600002E RID: 46
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_MaxAutoExpoTimeAGain(Toupcam.SafeCamHandle h, uint maxTime, ushort maxAGain);

	// Token: 0x0600002F RID: 47
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_MaxAutoExpoTimeAGain(Toupcam.SafeCamHandle h, out uint maxTime, out ushort maxAGain);

	// Token: 0x06000030 RID: 48
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_MinAutoExpoTimeAGain(Toupcam.SafeCamHandle h, uint minTime, ushort minAGain);

	// Token: 0x06000031 RID: 49
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_MinAutoExpoTimeAGain(Toupcam.SafeCamHandle h, out uint minTime, out ushort minAGain);

	// Token: 0x06000032 RID: 50
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ExpoTime(Toupcam.SafeCamHandle h, out uint Time);

	// Token: 0x06000033 RID: 51
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_ExpoTime(Toupcam.SafeCamHandle h, uint Time);

	// Token: 0x06000034 RID: 52
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ExpTimeRange(Toupcam.SafeCamHandle h, out uint nMin, out uint nMax, out uint nDef);

	// Token: 0x06000035 RID: 53
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ExpoAGain(Toupcam.SafeCamHandle h, out ushort AGain);

	// Token: 0x06000036 RID: 54
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_ExpoAGain(Toupcam.SafeCamHandle h, ushort AGain);

	// Token: 0x06000037 RID: 55
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ExpoAGainRange(Toupcam.SafeCamHandle h, out ushort nMin, out ushort nMax, out ushort nDef);

	// Token: 0x06000038 RID: 56
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_LevelRange(Toupcam.SafeCamHandle h, [In] ushort[] aLow, [In] ushort[] aHigh);

	// Token: 0x06000039 RID: 57
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_LevelRange(Toupcam.SafeCamHandle h, [Out] ushort[] aLow, [Out] ushort[] aHigh);

	// Token: 0x0600003A RID: 58
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_LevelRangeV2(Toupcam.SafeCamHandle h, ushort mode, ref Toupcam.RECT roiRect, [In] ushort[] aLow, [In] ushort[] aHigh);

	// Token: 0x0600003B RID: 59
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_LevelRangeV2(Toupcam.SafeCamHandle h, out ushort mode, out Toupcam.RECT pRoiRect, [Out] ushort[] aLow, [Out] ushort[] aHigh);

	// Token: 0x0600003C RID: 60
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Hue(Toupcam.SafeCamHandle h, int Hue);

	// Token: 0x0600003D RID: 61
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Hue(Toupcam.SafeCamHandle h, out int Hue);

	// Token: 0x0600003E RID: 62
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Saturation(Toupcam.SafeCamHandle h, int Saturation);

	// Token: 0x0600003F RID: 63
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Saturation(Toupcam.SafeCamHandle h, out int Saturation);

	// Token: 0x06000040 RID: 64
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Brightness(Toupcam.SafeCamHandle h, int Brightness);

	// Token: 0x06000041 RID: 65
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Brightness(Toupcam.SafeCamHandle h, out int Brightness);

	// Token: 0x06000042 RID: 66
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Contrast(Toupcam.SafeCamHandle h, out int Contrast);

	// Token: 0x06000043 RID: 67
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Contrast(Toupcam.SafeCamHandle h, int Contrast);

	// Token: 0x06000044 RID: 68
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Gamma(Toupcam.SafeCamHandle h, out int Gamma);

	// Token: 0x06000045 RID: 69
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Gamma(Toupcam.SafeCamHandle h, int Gamma);

	// Token: 0x06000046 RID: 70
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Chrome(Toupcam.SafeCamHandle h, out int bChrome);

	// Token: 0x06000047 RID: 71
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Chrome(Toupcam.SafeCamHandle h, int bChrome);

	// Token: 0x06000048 RID: 72
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_VFlip(Toupcam.SafeCamHandle h, out int bVFlip);

	// Token: 0x06000049 RID: 73
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_VFlip(Toupcam.SafeCamHandle h, int bVFlip);

	// Token: 0x0600004A RID: 74
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_HFlip(Toupcam.SafeCamHandle h, out int bHFlip);

	// Token: 0x0600004B RID: 75
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_HFlip(Toupcam.SafeCamHandle h, int bHFlip);

	// Token: 0x0600004C RID: 76
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Negative(Toupcam.SafeCamHandle h, out int bNegative);

	// Token: 0x0600004D RID: 77
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Negative(Toupcam.SafeCamHandle h, int bNegative);

	// Token: 0x0600004E RID: 78
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Speed(Toupcam.SafeCamHandle h, ushort nSpeed);

	// Token: 0x0600004F RID: 79
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Speed(Toupcam.SafeCamHandle h, out ushort pSpeed);

	// Token: 0x06000050 RID: 80
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_get_MaxSpeed(Toupcam.SafeCamHandle h);

	// Token: 0x06000051 RID: 81
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_get_MaxBitDepth(Toupcam.SafeCamHandle h);

	// Token: 0x06000052 RID: 82
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_get_FanMaxSpeed(Toupcam.SafeCamHandle h);

	// Token: 0x06000053 RID: 83
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_HZ(Toupcam.SafeCamHandle h, int nHZ);

	// Token: 0x06000054 RID: 84
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_HZ(Toupcam.SafeCamHandle h, out int nHZ);

	// Token: 0x06000055 RID: 85
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Mode(Toupcam.SafeCamHandle h, int bSkip);

	// Token: 0x06000056 RID: 86
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Mode(Toupcam.SafeCamHandle h, out int bSkip);

	// Token: 0x06000057 RID: 87
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_TempTint(Toupcam.SafeCamHandle h, int nTemp, int nTint);

	// Token: 0x06000058 RID: 88
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_TempTint(Toupcam.SafeCamHandle h, out int nTemp, out int nTint);

	// Token: 0x06000059 RID: 89
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_WhiteBalanceGain(Toupcam.SafeCamHandle h, [In] int[] aGain);

	// Token: 0x0600005A RID: 90
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_WhiteBalanceGain(Toupcam.SafeCamHandle h, [Out] int[] aGain);

	// Token: 0x0600005B RID: 91
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_BlackBalance(Toupcam.SafeCamHandle h, [In] ushort[] aSub);

	// Token: 0x0600005C RID: 92
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_BlackBalance(Toupcam.SafeCamHandle h, [Out] ushort[] aSub);

	// Token: 0x0600005D RID: 93
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_AWBAuxRect(Toupcam.SafeCamHandle h, ref Toupcam.RECT pAuxRect);

	// Token: 0x0600005E RID: 94
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_AWBAuxRect(Toupcam.SafeCamHandle h, out Toupcam.RECT pAuxRect);

	// Token: 0x0600005F RID: 95
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_AEAuxRect(Toupcam.SafeCamHandle h, ref Toupcam.RECT pAuxRect);

	// Token: 0x06000060 RID: 96
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_AEAuxRect(Toupcam.SafeCamHandle h, out Toupcam.RECT pAuxRect);

	// Token: 0x06000061 RID: 97
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_ABBAuxRect(Toupcam.SafeCamHandle h, ref Toupcam.RECT pAuxRect);

	// Token: 0x06000062 RID: 98
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ABBAuxRect(Toupcam.SafeCamHandle h, out Toupcam.RECT pAuxRect);

	// Token: 0x06000063 RID: 99
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_MonoMode(Toupcam.SafeCamHandle h);

	// Token: 0x06000064 RID: 100
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern uint Toupcam_get_StillResolutionNumber(Toupcam.SafeCamHandle h);

	// Token: 0x06000065 RID: 101
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_StillResolution(Toupcam.SafeCamHandle h, uint nResolutionIndex, out int pWidth, out int pHeight);

	// Token: 0x06000066 RID: 102
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Revision(Toupcam.SafeCamHandle h, out ushort pRevision);

	// Token: 0x06000067 RID: 103
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_SerialNumber(Toupcam.SafeCamHandle h, IntPtr sn);

	// Token: 0x06000068 RID: 104
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_FwVersion(Toupcam.SafeCamHandle h, IntPtr fwver);

	// Token: 0x06000069 RID: 105
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_HwVersion(Toupcam.SafeCamHandle h, IntPtr hwver);

	// Token: 0x0600006A RID: 106
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_FpgaVersion(Toupcam.SafeCamHandle h, IntPtr fpgaver);

	// Token: 0x0600006B RID: 107
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_ProductionDate(Toupcam.SafeCamHandle h, IntPtr pdate);

	// Token: 0x0600006C RID: 108
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_PixelSize(Toupcam.SafeCamHandle h, uint nResolutionIndex, out float x, out float y);

	// Token: 0x0600006D RID: 109
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_VignetEnable(Toupcam.SafeCamHandle h, int bEnable);

	// Token: 0x0600006E RID: 110
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_VignetEnable(Toupcam.SafeCamHandle h, out int bEnable);

	// Token: 0x0600006F RID: 111
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_VignetAmountInt(Toupcam.SafeCamHandle h, int nAmount);

	// Token: 0x06000070 RID: 112
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_VignetAmountInt(Toupcam.SafeCamHandle h, out int nAmount);

	// Token: 0x06000071 RID: 113
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_VignetMidPointInt(Toupcam.SafeCamHandle h, int nMidPoint);

	// Token: 0x06000072 RID: 114
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_VignetMidPointInt(Toupcam.SafeCamHandle h, out int nMidPoint);

	// Token: 0x06000073 RID: 115
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_AwbOnce(Toupcam.SafeCamHandle h, IntPtr fnTTProc, IntPtr pTTCtx);

	// Token: 0x06000074 RID: 116
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_AwbInit(Toupcam.SafeCamHandle h, IntPtr fnWBProc, IntPtr pWBCtx);

	// Token: 0x06000075 RID: 117
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_LevelRangeAuto(Toupcam.SafeCamHandle h);

	// Token: 0x06000076 RID: 118
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_GetHistogram(Toupcam.SafeCamHandle h, Toupcam.HISTOGRAM_CALLBACK fnHistogramProc, IntPtr pHistogramCtx);

	// Token: 0x06000077 RID: 119
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_AbbOnce(Toupcam.SafeCamHandle h, IntPtr fnBBProc, IntPtr pBBCtx);

	// Token: 0x06000078 RID: 120
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_LEDState(Toupcam.SafeCamHandle h, ushort iLed, ushort iState, ushort iPeriod);

	// Token: 0x06000079 RID: 121
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_write_EEPROM(Toupcam.SafeCamHandle h, uint addr, IntPtr pBuffer, uint nBufferLen);

	// Token: 0x0600007A RID: 122
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_read_EEPROM(Toupcam.SafeCamHandle h, uint addr, IntPtr pBuffer, uint nBufferLen);

	// Token: 0x0600007B RID: 123
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_write_Pipe(Toupcam.SafeCamHandle h, uint pipeNum, IntPtr pBuffer, uint nBufferLen);

	// Token: 0x0600007C RID: 124
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_read_Pipe(Toupcam.SafeCamHandle h, uint pipeNum, IntPtr pBuffer, uint nBufferLen);

	// Token: 0x0600007D RID: 125
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_feed_Pipe(Toupcam.SafeCamHandle h, uint pipeNum);

	// Token: 0x0600007E RID: 126
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_write_UART(Toupcam.SafeCamHandle h, IntPtr pBuffer, uint nBufferLen);

	// Token: 0x0600007F RID: 127
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_read_UART(Toupcam.SafeCamHandle h, IntPtr pBuffer, uint nBufferLen);

	// Token: 0x06000080 RID: 128
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Option(Toupcam.SafeCamHandle h, Toupcam.eOPTION iOption, int iValue);

	// Token: 0x06000081 RID: 129
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_Option(Toupcam.SafeCamHandle h, Toupcam.eOPTION iOption, out int iValue);

	// Token: 0x06000082 RID: 130
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Linear(Toupcam.SafeCamHandle h, byte[] v8, ushort[] v16);

	// Token: 0x06000083 RID: 131
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_Curve(Toupcam.SafeCamHandle h, byte[] v8, ushort[] v16);

	// Token: 0x06000084 RID: 132
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_ColorMatrix(Toupcam.SafeCamHandle h, double[] v);

	// Token: 0x06000085 RID: 133
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_put_InitWBGain(Toupcam.SafeCamHandle h, ushort[] v);

	// Token: 0x06000086 RID: 134
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_FrameRate(Toupcam.SafeCamHandle h, out uint nFrame, out uint nTime, out uint nTotalFrame);

	// Token: 0x06000087 RID: 135
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_FfcOnce(Toupcam.SafeCamHandle h);

	// Token: 0x06000088 RID: 136
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_DfcOnce(Toupcam.SafeCamHandle h);

	// Token: 0x06000089 RID: 137
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_FfcExport(Toupcam.SafeCamHandle h, [MarshalAs(UnmanagedType.LPWStr)] string filepath);

	// Token: 0x0600008A RID: 138
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_FfcImport(Toupcam.SafeCamHandle h, [MarshalAs(UnmanagedType.LPWStr)] string filepath);

	// Token: 0x0600008B RID: 139
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_DfcExport(Toupcam.SafeCamHandle h, [MarshalAs(UnmanagedType.LPWStr)] string filepath);

	// Token: 0x0600008C RID: 140
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_DfcImport(Toupcam.SafeCamHandle h, [MarshalAs(UnmanagedType.LPWStr)] string filepath);

	// Token: 0x0600008D RID: 141
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_IoControl(Toupcam.SafeCamHandle h, uint ioLineNumber, Toupcam.eIoControType eType, int outVal, out int inVal);

	// Token: 0x0600008E RID: 142
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_get_AfParam(Toupcam.SafeCamHandle h, out Toupcam.AfParam pAfParam);

	// Token: 0x0600008F RID: 143
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern double Toupcam_calc_ClarityFactor(IntPtr pImageData, int bits, uint nImgWidth, uint nImgHeight);

	// Token: 0x06000090 RID: 144
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern void Toupcam_deBayerV2(uint nBayer, int nW, int nH, IntPtr input, IntPtr output, byte nBitDepth, byte nBitCount);

	// Token: 0x06000091 RID: 145
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Replug([MarshalAs(UnmanagedType.LPWStr)] string id);

	// Token: 0x06000092 RID: 146
	[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
	private static extern int Toupcam_Update([MarshalAs(UnmanagedType.LPWStr)] string camId, [MarshalAs(UnmanagedType.LPWStr)] string filePath, Toupcam.PROGRESS_CALLBACK fnProgressProc, IntPtr pProgressCtx);

	// Token: 0x06000093 RID: 147 RVA: 0x00002070 File Offset: 0x00000270
	public static uint MAKEFOURCC(uint a, uint b, uint c, uint d)
	{
		return (uint)((int)((byte)a) | (int)((byte)b) << 8 | (int)((byte)c) << 16 | (int)((byte)d) << 24);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00002085 File Offset: 0x00000285
	private void EventCallback(Toupcam.eEVENT nEvent)
	{
		if (this._dEventCallback != null)
		{
			this._dEventCallback(nEvent);
		}
	}

	// Token: 0x06000095 RID: 149 RVA: 0x0000209C File Offset: 0x0000029C
	private void DataCallbackV3(IntPtr pData, IntPtr pInfo, bool bSnap)
	{
		if (pData == IntPtr.Zero || pInfo == IntPtr.Zero)
		{
			if (this._dDataCallbackV3 != null)
			{
				Toupcam.FrameInfoV2 info = default(Toupcam.FrameInfoV2);
				this._dDataCallbackV3(IntPtr.Zero, ref info, bSnap);
				return;
			}
		}
		else
		{
			Toupcam.FrameInfoV2 info2 = (Toupcam.FrameInfoV2)Marshal.PtrToStructure(pInfo, typeof(Toupcam.FrameInfoV2));
			if (this._dDataCallbackV3 != null)
			{
				this._dDataCallbackV3(pData, ref info2, bSnap);
			}
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00002114 File Offset: 0x00000314
	private void HistogramCallback(float[] aHistY, float[] aHistR, float[] aHistG, float[] aHistB)
	{
		if (this._dHistogramCallback != null)
		{
			this._dHistogramCallback(aHistY, aHistR, aHistG, aHistB);
			this._dHistogramCallback = null;
		}
		this._pHistogramCallback = null;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0000213C File Offset: 0x0000033C
	private static void DataCallbackV3(IntPtr pData, IntPtr pInfo, bool bSnap, IntPtr pCallbackCtx)
	{
		object obj = null;
		if (Toupcam._map.TryGetValue(pCallbackCtx.ToInt32(), out obj) && obj != null)
		{
			Toupcam pthis = obj as Toupcam;
			if (pthis != null)
			{
				pthis.DataCallbackV3(pData, pInfo, bSnap);
			}
		}
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00002178 File Offset: 0x00000378
	private static void EventCallback(Toupcam.eEVENT nEvent, IntPtr pCallbackCtx)
	{
		object obj = null;
		if (Toupcam._map.TryGetValue(pCallbackCtx.ToInt32(), out obj) && obj != null)
		{
			Toupcam pthis = obj as Toupcam;
			if (pthis != null)
			{
				pthis.EventCallback(nEvent);
			}
		}
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000021B0 File Offset: 0x000003B0
	private static void HistogramCallback(IntPtr aHistY, IntPtr aHistR, IntPtr aHistG, IntPtr aHistB, IntPtr pCallbackCtx)
	{
		object obj = null;
		if (Toupcam._map.TryGetValue(pCallbackCtx.ToInt32(), out obj) && obj != null)
		{
			Toupcam pthis = obj as Toupcam;
			if (pthis != null)
			{
				float[] arrHistY = new float[256];
				float[] arrHistR = new float[256];
				float[] arrHistG = new float[256];
				float[] arrHistB = new float[256];
				Marshal.Copy(aHistY, arrHistY, 0, 256);
				Marshal.Copy(aHistR, arrHistR, 0, 256);
				Marshal.Copy(aHistG, arrHistG, 0, 256);
				Marshal.Copy(aHistB, arrHistB, 0, 256);
				pthis.HistogramCallback(arrHistY, arrHistR, arrHistG, arrHistB);
			}
		}
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00002251 File Offset: 0x00000451
	private Toupcam(Toupcam.SafeCamHandle h)
	{
		this._handle = h;
		this._id = new IntPtr(Interlocked.Increment(ref Toupcam._sid));
		Toupcam._map.Add(this._id.ToInt32(), this);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000228B File Offset: 0x0000048B
	private bool CheckHResult(int r)
	{
		this._hResult = r;
		return this._hResult >= 0;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000022A0 File Offset: 0x000004A0
	~Toupcam()
	{
		this.Dispose(false);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x000022D0 File Offset: 0x000004D0
	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	protected virtual void Dispose(bool disposing)
	{
		if (this._handle != null && !this._handle.IsInvalid)
		{
			this._handle.Dispose();
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000022F2 File Offset: 0x000004F2
	public void Dispose()
	{
		this.Dispose(true);
		Toupcam._map.Remove(this._id.ToInt32());
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00002317 File Offset: 0x00000517
	public void Close()
	{
		this.Dispose();
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x0000231F File Offset: 0x0000051F
	public static string Version()
	{
		return Toupcam.Toupcam_Version();
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00002326 File Offset: 0x00000526
	public static bool put_GlobalOption(Toupcam.eOPTION iOption, int iValue)
	{
		return Toupcam.Toupcam_put_Option(null, iOption, iValue) >= 0;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00002336 File Offset: 0x00000536
	public static bool get_GlobalOption(Toupcam.eOPTION iOption, out int iValue)
	{
		return Toupcam.Toupcam_get_Option(null, iOption, out iValue) >= 0;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00002348 File Offset: 0x00000548
	public static Toupcam.DeviceV2[] EnumV2()
	{
		IntPtr p = Marshal.AllocHGlobal(65536);
		IntPtr ti = p;
		uint cnt = Toupcam.Toupcam_EnumV2(p);
		Toupcam.DeviceV2[] arr = new Toupcam.DeviceV2[cnt];
		if (cnt > 0U)
		{
			float[] tmp = new float[1];
			for (uint i = 0U; i < cnt; i += 1U)
			{
				if (Toupcam.IsUnicode())
				{
					arr[(int)i].displayname = Marshal.PtrToStringUni(p);
					p = Toupcam.IncIntPtr(p, 128);
					arr[(int)i].id = Marshal.PtrToStringUni(p);
					p = Toupcam.IncIntPtr(p, 128);
				}
				else
				{
					arr[(int)i].displayname = Marshal.PtrToStringAnsi(p);
					p = Toupcam.IncIntPtr(p, 64);
					arr[(int)i].id = Marshal.PtrToStringAnsi(p);
					p = Toupcam.IncIntPtr(p, 64);
				}
				IntPtr q = Marshal.ReadIntPtr(p);
				p = Toupcam.IncIntPtr(p, IntPtr.Size);
				arr[(int)i].model.name = Marshal.PtrToStringUni(Marshal.ReadIntPtr(q));
				q = Toupcam.IncIntPtr(q, IntPtr.Size);
				if (4 == IntPtr.Size && Toupcam.IsUnicode())
				{
					q = Toupcam.IncIntPtr(q, 4);
				}
				arr[(int)i].model.flag = (ulong)Marshal.ReadInt64(q);
				q = Toupcam.IncIntPtr(q, 8);
				arr[(int)i].model.maxspeed = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.preview = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.still = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.maxfanspeed = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.ioctrol = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				Marshal.Copy(q, tmp, 0, 1);
				arr[(int)i].model.xpixsz = tmp[0];
				q = Toupcam.IncIntPtr(q, 4);
				Marshal.Copy(q, tmp, 0, 1);
				arr[(int)i].model.ypixsz = tmp[0];
				q = Toupcam.IncIntPtr(q, 4);
				uint resn = Math.Max(arr[(int)i].model.preview, arr[(int)i].model.still);
				arr[(int)i].model.res = new Toupcam.Resolution[resn];
				for (uint j = 0U; j < resn; j += 1U)
				{
					arr[(int)i].model.res[(int)j].width = (uint)Marshal.ReadInt32(q);
					q = Toupcam.IncIntPtr(q, 4);
					arr[(int)i].model.res[(int)j].height = (uint)Marshal.ReadInt32(q);
					q = Toupcam.IncIntPtr(q, 4);
				}
			}
		}
		Marshal.FreeHGlobal(ti);
		return arr;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00002650 File Offset: 0x00000850
	[Obsolete("Use EnumV2")]
	public static Toupcam.Device[] Enum()
	{
		IntPtr p = Marshal.AllocHGlobal(65536);
		IntPtr ti = p;
		uint cnt = Toupcam.Toupcam_Enum(p);
		Toupcam.Device[] arr = new Toupcam.Device[cnt];
		if (cnt > 0U)
		{
			for (uint i = 0U; i < cnt; i += 1U)
			{
				if (Toupcam.IsUnicode())
				{
					arr[(int)i].displayname = Marshal.PtrToStringUni(p);
					p = Toupcam.IncIntPtr(p, 128);
					arr[(int)i].id = Marshal.PtrToStringUni(p);
					p = Toupcam.IncIntPtr(p, 128);
				}
				else
				{
					arr[(int)i].displayname = Marshal.PtrToStringAnsi(p);
					p = Toupcam.IncIntPtr(p, 64);
					arr[(int)i].id = Marshal.PtrToStringAnsi(p);
					p = Toupcam.IncIntPtr(p, 64);
				}
				IntPtr q = Marshal.ReadIntPtr(p);
				p = Toupcam.IncIntPtr(p, IntPtr.Size);
				arr[(int)i].model.name = Marshal.PtrToStringUni(Marshal.ReadIntPtr(q));
				q = Toupcam.IncIntPtr(q, IntPtr.Size);
				arr[(int)i].model.flag = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.maxspeed = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.preview = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				arr[(int)i].model.still = (uint)Marshal.ReadInt32(q);
				q = Toupcam.IncIntPtr(q, 4);
				uint resn = Math.Max(arr[(int)i].model.preview, arr[(int)i].model.still);
				arr[(int)i].model.res = new Toupcam.Resolution[resn];
				for (uint j = 0U; j < resn; j += 1U)
				{
					arr[(int)i].model.res[(int)j].width = (uint)Marshal.ReadInt32(q);
					q = Toupcam.IncIntPtr(q, 4);
					arr[(int)i].model.res[(int)j].height = (uint)Marshal.ReadInt32(q);
					q = Toupcam.IncIntPtr(q, 4);
				}
			}
		}
		Marshal.FreeHGlobal(ti);
		return arr;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0000289C File Offset: 0x00000A9C
	public static Toupcam Open(string id)
	{
		Toupcam.SafeCamHandle tmphandle = Toupcam.Toupcam_Open(id);
		if (tmphandle == null || tmphandle.IsInvalid || tmphandle.IsClosed)
		{
			return null;
		}
		return new Toupcam(tmphandle);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000028CC File Offset: 0x00000ACC
	public static Toupcam OpenByIndex(uint index)
	{
		Toupcam.SafeCamHandle tmphandle = Toupcam.Toupcam_OpenByIndex(index);
		if (tmphandle == null || tmphandle.IsInvalid || tmphandle.IsClosed)
		{
			return null;
		}
		return new Toupcam(tmphandle);
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x060000A7 RID: 167 RVA: 0x000028FB File Offset: 0x00000AFB
	public Toupcam.SafeCamHandle Handle
	{
		get
		{
			return this._handle;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x060000A8 RID: 168 RVA: 0x00002903 File Offset: 0x00000B03
	public int HResult
	{
		get
		{
			return this._hResult;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000290B File Offset: 0x00000B0B
	public uint ResolutionNumber
	{
		get
		{
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return 0U;
			}
			return Toupcam.Toupcam_get_ResolutionNumber(this._handle);
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x060000AA RID: 170 RVA: 0x0000293C File Offset: 0x00000B3C
	public uint StillResolutionNumber
	{
		get
		{
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return 0U;
			}
			return Toupcam.Toupcam_get_StillResolutionNumber(this._handle);
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x060000AB RID: 171 RVA: 0x0000296D File Offset: 0x00000B6D
	public bool MonoMode
	{
		get
		{
			return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && Toupcam.Toupcam_get_MonoMode(this._handle) == 0;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x060000AC RID: 172 RVA: 0x000029A1 File Offset: 0x00000BA1
	public uint MaxSpeed
	{
		get
		{
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return 0U;
			}
			return Toupcam.Toupcam_get_MaxSpeed(this._handle);
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x060000AD RID: 173 RVA: 0x000029D2 File Offset: 0x00000BD2
	public uint MaxBitDepth
	{
		get
		{
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return 0U;
			}
			return Toupcam.Toupcam_get_MaxBitDepth(this._handle);
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x060000AE RID: 174 RVA: 0x00002A03 File Offset: 0x00000C03
	public uint FanMaxSpeed
	{
		get
		{
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return 0U;
			}
			return Toupcam.Toupcam_get_FanMaxSpeed(this._handle);
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060000AF RID: 175 RVA: 0x00002A34 File Offset: 0x00000C34
	public ushort Revision
	{
		get
		{
			ushort rev = 0;
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return rev;
			}
			Toupcam.Toupcam_get_Revision(this._handle, out rev);
			return rev;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002A78 File Offset: 0x00000C78
	public string SerialNumber
	{
		get
		{
			string str = "";
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return str;
			}
			IntPtr ptr = Marshal.AllocHGlobal(64);
			if (Toupcam.Toupcam_get_SerialNumber(this._handle, ptr) >= 0)
			{
				str = Marshal.PtrToStringAnsi(ptr);
			}
			Marshal.FreeHGlobal(ptr);
			return str;
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002AD4 File Offset: 0x00000CD4
	public string FwVersion
	{
		get
		{
			string str = "";
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return str;
			}
			IntPtr ptr = Marshal.AllocHGlobal(32);
			if (Toupcam.Toupcam_get_FwVersion(this._handle, ptr) >= 0)
			{
				str = Marshal.PtrToStringAnsi(ptr);
			}
			Marshal.FreeHGlobal(ptr);
			return str;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002B30 File Offset: 0x00000D30
	public string HwVersion
	{
		get
		{
			string str = "";
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return str;
			}
			IntPtr ptr = Marshal.AllocHGlobal(32);
			if (Toupcam.Toupcam_get_HwVersion(this._handle, ptr) >= 0)
			{
				str = Marshal.PtrToStringAnsi(ptr);
			}
			Marshal.FreeHGlobal(ptr);
			return str;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060000B3 RID: 179 RVA: 0x00002B8C File Offset: 0x00000D8C
	public string ProductionDate
	{
		get
		{
			string str = "";
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return str;
			}
			IntPtr ptr = Marshal.AllocHGlobal(32);
			if (Toupcam.Toupcam_get_ProductionDate(this._handle, ptr) >= 0)
			{
				str = Marshal.PtrToStringAnsi(ptr);
			}
			Marshal.FreeHGlobal(ptr);
			return str;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002BE8 File Offset: 0x00000DE8
	public string FpgaVersion
	{
		get
		{
			string str = "";
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return str;
			}
			IntPtr ptr = Marshal.AllocHGlobal(32);
			if (Toupcam.Toupcam_get_FpgaVersion(this._handle, ptr) >= 0)
			{
				str = Marshal.PtrToStringAnsi(ptr);
			}
			Marshal.FreeHGlobal(ptr);
			return str;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002C44 File Offset: 0x00000E44
	public uint Field
	{
		get
		{
			if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
			{
				return 0U;
			}
			return Toupcam.Toupcam_get_Field(this._handle);
		}
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00002C75 File Offset: 0x00000E75
	public bool StartPullModeWithWndMsg(IntPtr hWnd, uint nMsg)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_StartPullModeWithWndMsg(this._handle, hWnd, nMsg));
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00002CB0 File Offset: 0x00000EB0
	public bool StartPullModeWithCallback(Toupcam.DelegateEventCallback edelegate)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		this._dEventCallback = edelegate;
		if (edelegate != null)
		{
			this._pEventCallback = new Toupcam.EVENT_CALLBACK(Toupcam.EventCallback);
			return this.CheckHResult(Toupcam.Toupcam_StartPullModeWithCallback(this._handle, this._pEventCallback, this._id));
		}
		return this.CheckHResult(Toupcam.Toupcam_StartPullModeWithCallback(this._handle, null, IntPtr.Zero));
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00002D34 File Offset: 0x00000F34
	public bool PullImage(IntPtr pImageData, int bits, out uint pnWidth, out uint pnHeight)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pnWidth = (pnHeight = 0U);
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullImage(this._handle, pImageData, bits, out pnWidth, out pnHeight));
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00002D84 File Offset: 0x00000F84
	public bool PullImageV2(IntPtr pImageData, int bits, out Toupcam.FrameInfoV2 pInfo)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pInfo.width = (pInfo.height = (pInfo.flag = (pInfo.seq = 0U)));
			pInfo.timestamp = 0UL;
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullImageV2(this._handle, pImageData, bits, out pInfo));
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00002DF4 File Offset: 0x00000FF4
	public bool PullStillImage(IntPtr pImageData, int bits, out uint pnWidth, out uint pnHeight)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pnWidth = (pnHeight = 0U);
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullStillImage(this._handle, pImageData, bits, out pnWidth, out pnHeight));
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00002E44 File Offset: 0x00001044
	public bool PullStillImageV2(IntPtr pImageData, int bits, out Toupcam.FrameInfoV2 pInfo)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pInfo.width = (pInfo.height = (pInfo.flag = (pInfo.seq = 0U)));
			pInfo.timestamp = 0UL;
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullStillImageV2(this._handle, pImageData, bits, out pInfo));
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00002EB4 File Offset: 0x000010B4
	public bool PullImageWithRowPitch(IntPtr pImageData, int bits, int rowPitch, out uint pnWidth, out uint pnHeight)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pnWidth = (pnHeight = 0U);
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullImageWithRowPitch(this._handle, pImageData, bits, rowPitch, out pnWidth, out pnHeight));
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00002F08 File Offset: 0x00001108
	public bool PullImageWithRowPitchV2(IntPtr pImageData, int bits, int rowPitch, out Toupcam.FrameInfoV2 pInfo)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pInfo.width = (pInfo.height = (pInfo.flag = (pInfo.seq = 0U)));
			pInfo.timestamp = 0UL;
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullImageWithRowPitchV2(this._handle, pImageData, bits, rowPitch, out pInfo));
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00002F80 File Offset: 0x00001180
	public bool PullStillImageWithRowPitch(IntPtr pImageData, int bits, int rowPitch, out uint pnWidth, out uint pnHeight)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pnWidth = (pnHeight = 0U);
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullStillImageWithRowPitch(this._handle, pImageData, bits, rowPitch, out pnWidth, out pnHeight));
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00002FD4 File Offset: 0x000011D4
	public bool PullStillImageWithRowPitchV2(IntPtr pImageData, int bits, int rowPitch, out Toupcam.FrameInfoV2 pInfo)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			pInfo.width = (pInfo.height = (pInfo.flag = (pInfo.seq = 0U)));
			pInfo.timestamp = 0UL;
			return false;
		}
		return this.CheckHResult(Toupcam.Toupcam_PullStillImageWithRowPitchV2(this._handle, pImageData, bits, rowPitch, out pInfo));
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x0000304C File Offset: 0x0000124C
	public bool StartPushModeV3(Toupcam.DelegateDataCallbackV3 ddelegate, Toupcam.DelegateEventCallback edelegate)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		this._dDataCallbackV3 = ddelegate;
		this._dEventCallback = edelegate;
		this._pDataCallbackV3 = new Toupcam.DATA_CALLBACK_V3(Toupcam.DataCallbackV3);
		this._pEventCallback = new Toupcam.EVENT_CALLBACK(Toupcam.EventCallback);
		return this.CheckHResult(Toupcam.Toupcam_StartPushModeV3(this._handle, this._pDataCallbackV3, this._id, this._pEventCallback, this._id));
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x000030D8 File Offset: 0x000012D8
	public bool Stop()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_Stop(this._handle));
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0000310F File Offset: 0x0000130F
	public bool Pause(bool bPause)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_Pause(this._handle, bPause ? 1 : 0));
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x0000314D File Offset: 0x0000134D
	public bool Snap(uint nResolutionIndex)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_Snap(this._handle, nResolutionIndex));
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00003185 File Offset: 0x00001385
	public bool SnapN(uint nResolutionIndex, uint nNumber)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_SnapN(this._handle, nResolutionIndex, nNumber));
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x000031BE File Offset: 0x000013BE
	public bool Trigger(ushort nNumber)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_Trigger(this._handle, nNumber));
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x000031F6 File Offset: 0x000013F6
	public bool put_Size(int nWidth, int nHeight)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Size(this._handle, nWidth, nHeight));
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00003230 File Offset: 0x00001430
	public bool get_Size(out int nWidth, out int nHeight)
	{
		nWidth = (nHeight = 0);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Size(this._handle, out nWidth, out nHeight));
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000327C File Offset: 0x0000147C
	public bool put_eSize(uint nResolutionIndex)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_eSize(this._handle, nResolutionIndex));
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x000032B4 File Offset: 0x000014B4
	public bool get_eSize(out uint nResolutionIndex)
	{
		nResolutionIndex = 0U;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_eSize(this._handle, out nResolutionIndex));
	}

	// Token: 0x060000CA RID: 202 RVA: 0x000032F0 File Offset: 0x000014F0
	public bool get_FinalSize(out int nWidth, out int nHeight)
	{
		nWidth = (nHeight = 0);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_FinalSize(this._handle, out nWidth, out nHeight));
	}

	// Token: 0x060000CB RID: 203 RVA: 0x0000333C File Offset: 0x0000153C
	public bool get_Resolution(uint nResolutionIndex, out int pWidth, out int pHeight)
	{
		pWidth = (pHeight = 0);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Resolution(this._handle, nResolutionIndex, out pWidth, out pHeight));
	}

	// Token: 0x060000CC RID: 204 RVA: 0x0000338C File Offset: 0x0000158C
	public bool get_PixelSize(uint nResolutionIndex, out float x, out float y)
	{
		x = (y = 0f);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_PixelSize(this._handle, nResolutionIndex, out x, out y));
	}

	// Token: 0x060000CD RID: 205 RVA: 0x000033E0 File Offset: 0x000015E0
	public bool get_ResolutionRatio(uint nResolutionIndex, out int pNumerator, out int pDenominator)
	{
		pNumerator = (pDenominator = 1);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_ResolutionRatio(this._handle, nResolutionIndex, out pNumerator, out pDenominator));
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00003430 File Offset: 0x00001630
	public bool get_RawFormat(out uint nFourCC, out uint bitdepth)
	{
		nFourCC = (bitdepth = 0U);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_RawFormat(this._handle, out nFourCC, out bitdepth));
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0000347C File Offset: 0x0000167C
	public bool put_RealTime(int val)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_RealTime(this._handle, val));
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x000034B4 File Offset: 0x000016B4
	public bool get_RealTime(out int val)
	{
		val = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_RealTime(this._handle, out val));
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x000034EF File Offset: 0x000016EF
	public bool Flush()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_Flush(this._handle));
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00003528 File Offset: 0x00001728
	public bool get_AutoExpoEnable(out bool bAutoExposure)
	{
		bAutoExposure = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iEnable = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_AutoExpoEnable(this._handle, out iEnable)))
		{
			return false;
		}
		bAutoExposure = (iEnable != 0);
		return true;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0000357C File Offset: 0x0000177C
	public bool put_AutoExpoEnable(bool bAutoExposure)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_AutoExpoEnable(this._handle, bAutoExposure ? 1 : 0));
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000035BA File Offset: 0x000017BA
	public bool get_AutoExpoTarget(out ushort Target)
	{
		Target = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_AutoExpoTarget(this._handle, out Target));
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000035F5 File Offset: 0x000017F5
	public bool put_AutoExpoTarget(ushort Target)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_AutoExpoTarget(this._handle, Target));
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0000362D File Offset: 0x0000182D
	public bool put_MaxAutoExpoTimeAGain(uint maxTime, ushort maxAGain)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_MaxAutoExpoTimeAGain(this._handle, maxTime, maxAGain));
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00003666 File Offset: 0x00001866
	public bool get_MaxAutoExpoTimeAGain(out uint maxTime, out ushort maxAGain)
	{
		maxTime = 0U;
		maxAGain = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_MaxAutoExpoTimeAGain(this._handle, out maxTime, out maxAGain));
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000036A5 File Offset: 0x000018A5
	public bool put_MinAutoExpoTimeAGain(uint minTime, ushort minAGain)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_MinAutoExpoTimeAGain(this._handle, minTime, minAGain));
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x000036DE File Offset: 0x000018DE
	public bool get_MinAutoExpoTimeAGain(out uint minTime, out ushort minAGain)
	{
		minTime = 0U;
		minAGain = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_MinAutoExpoTimeAGain(this._handle, out minTime, out minAGain));
	}

	// Token: 0x060000DA RID: 218 RVA: 0x0000371D File Offset: 0x0000191D
	public bool get_ExpoTime(out uint Time)
	{
		Time = 0U;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_ExpoTime(this._handle, out Time));
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00003758 File Offset: 0x00001958
	public bool put_ExpoTime(uint Time)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_ExpoTime(this._handle, Time));
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00003790 File Offset: 0x00001990
	public bool get_ExpTimeRange(out uint nMin, out uint nMax, out uint nDef)
	{
		nMin = (nMax = (nDef = 0U));
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_ExpTimeRange(this._handle, out nMin, out nMax, out nDef));
	}

	// Token: 0x060000DD RID: 221 RVA: 0x000037E2 File Offset: 0x000019E2
	public bool get_ExpoAGain(out ushort AGain)
	{
		AGain = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_ExpoAGain(this._handle, out AGain));
	}

	// Token: 0x060000DE RID: 222 RVA: 0x0000381D File Offset: 0x00001A1D
	public bool put_ExpoAGain(ushort AGain)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_ExpoAGain(this._handle, AGain));
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00003858 File Offset: 0x00001A58
	public bool get_ExpoAGainRange(out ushort nMin, out ushort nMax, out ushort nDef)
	{
		nMin = (nMax = (nDef = 0));
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_ExpoAGainRange(this._handle, out nMin, out nMax, out nDef));
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000038AC File Offset: 0x00001AAC
	public bool put_LevelRange(ushort[] aLow, ushort[] aHigh)
	{
		return aLow.Length == 4 && aHigh.Length == 4 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_LevelRange(this._handle, aLow, aHigh));
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00003900 File Offset: 0x00001B00
	public bool get_LevelRange(ushort[] aLow, ushort[] aHigh)
	{
		return aLow.Length == 4 && aHigh.Length == 4 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_LevelRange(this._handle, aLow, aHigh));
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00003954 File Offset: 0x00001B54
	public bool put_LevelRangeV2(ushort mode, int roiX, int roiY, int roiWidth, int roiHeight, ushort[] aLow, ushort[] aHigh)
	{
		if (aLow.Length != 4 || aHigh.Length != 4)
		{
			return false;
		}
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		rc.left = roiX;
		rc.right = roiX + roiWidth;
		rc.top = roiY;
		rc.bottom = roiY + roiHeight;
		return this.CheckHResult(Toupcam.Toupcam_put_LevelRangeV2(this._handle, mode, ref rc, aLow, aHigh));
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000039DC File Offset: 0x00001BDC
	public bool get_LevelRangeV2(out ushort mode, out int roiX, out int roiY, out int roiWidth, out int roiHeight, ushort[] aLow, ushort[] aHigh)
	{
		mode = 0;
		roiX = (roiY = (roiWidth = (roiHeight = 0)));
		if (aLow.Length != 4 || aHigh.Length != 4)
		{
			return false;
		}
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		if (!this.CheckHResult(Toupcam.Toupcam_get_LevelRangeV2(this._handle, out mode, out rc, aLow, aHigh)))
		{
			return false;
		}
		roiX = rc.left;
		roiY = rc.top;
		roiWidth = rc.right - rc.left;
		roiHeight = rc.bottom - rc.top;
		return true;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00003A89 File Offset: 0x00001C89
	public bool put_Hue(int Hue)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Hue(this._handle, Hue));
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00003AC1 File Offset: 0x00001CC1
	public bool get_Hue(out int Hue)
	{
		Hue = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Hue(this._handle, out Hue));
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00003AFC File Offset: 0x00001CFC
	public bool put_Saturation(int Saturation)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Saturation(this._handle, Saturation));
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00003B34 File Offset: 0x00001D34
	public bool get_Saturation(out int Saturation)
	{
		Saturation = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Saturation(this._handle, out Saturation));
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00003B6F File Offset: 0x00001D6F
	public bool put_Brightness(int Brightness)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Brightness(this._handle, Brightness));
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00003BA7 File Offset: 0x00001DA7
	public bool get_Brightness(out int Brightness)
	{
		Brightness = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Brightness(this._handle, out Brightness));
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00003BE2 File Offset: 0x00001DE2
	public bool get_Contrast(out int Contrast)
	{
		Contrast = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Contrast(this._handle, out Contrast));
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00003C1D File Offset: 0x00001E1D
	public bool put_Contrast(int Contrast)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Contrast(this._handle, Contrast));
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00003C55 File Offset: 0x00001E55
	public bool get_Gamma(out int Gamma)
	{
		Gamma = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Gamma(this._handle, out Gamma));
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00003C90 File Offset: 0x00001E90
	public bool put_Gamma(int Gamma)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Gamma(this._handle, Gamma));
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00003CC8 File Offset: 0x00001EC8
	public bool get_Chrome(out bool bChrome)
	{
		bChrome = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iEnable = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_Chrome(this._handle, out iEnable)))
		{
			return false;
		}
		bChrome = (iEnable != 0);
		return true;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00003D1C File Offset: 0x00001F1C
	public bool put_Chrome(bool bChrome)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Chrome(this._handle, bChrome ? 1 : 0));
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00003D5C File Offset: 0x00001F5C
	public bool get_VFlip(out bool bVFlip)
	{
		bVFlip = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iVFlip = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_VFlip(this._handle, out iVFlip)))
		{
			return false;
		}
		bVFlip = (iVFlip != 0);
		return true;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00003DB0 File Offset: 0x00001FB0
	public bool put_VFlip(bool bVFlip)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_VFlip(this._handle, bVFlip ? 1 : 0));
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00003DF0 File Offset: 0x00001FF0
	public bool get_HFlip(out bool bHFlip)
	{
		bHFlip = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iHFlip = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_HFlip(this._handle, out iHFlip)))
		{
			return false;
		}
		bHFlip = (iHFlip != 0);
		return true;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00003E44 File Offset: 0x00002044
	public bool put_HFlip(bool bHFlip)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_HFlip(this._handle, bHFlip ? 1 : 0));
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00003E84 File Offset: 0x00002084
	public bool get_Negative(out bool bNegative)
	{
		bNegative = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iNegative = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_Negative(this._handle, out iNegative)))
		{
			return false;
		}
		bNegative = (iNegative != 0);
		return true;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00003ED8 File Offset: 0x000020D8
	public bool put_Negative(bool bNegative)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Negative(this._handle, bNegative ? 1 : 0));
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00003F16 File Offset: 0x00002116
	public bool put_Speed(ushort nSpeed)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Speed(this._handle, nSpeed));
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00003F4E File Offset: 0x0000214E
	public bool get_Speed(out ushort pSpeed)
	{
		pSpeed = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Speed(this._handle, out pSpeed));
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00003F89 File Offset: 0x00002189
	public bool put_HZ(int nHZ)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_HZ(this._handle, nHZ));
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00003FC1 File Offset: 0x000021C1
	public bool get_HZ(out int nHZ)
	{
		nHZ = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_HZ(this._handle, out nHZ));
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00003FFC File Offset: 0x000021FC
	public bool put_Mode(bool bSkip)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Mode(this._handle, bSkip ? 1 : 0));
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000403C File Offset: 0x0000223C
	public bool get_Mode(out bool bSkip)
	{
		bSkip = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iSkip = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_Mode(this._handle, out iSkip)))
		{
			return false;
		}
		bSkip = (iSkip != 0);
		return true;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00004090 File Offset: 0x00002290
	public bool put_TempTint(int nTemp, int nTint)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_TempTint(this._handle, nTemp, nTint));
	}

	// Token: 0x060000FD RID: 253 RVA: 0x000040CC File Offset: 0x000022CC
	public bool get_TempTint(out int nTemp, out int nTint)
	{
		nTemp = (nTint = 0);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_TempTint(this._handle, out nTemp, out nTint));
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00004118 File Offset: 0x00002318
	public bool put_WhiteBalanceGain(int[] aGain)
	{
		return aGain.Length == 3 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_WhiteBalanceGain(this._handle, aGain));
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00004158 File Offset: 0x00002358
	public bool get_WhiteBalanceGain(int[] aGain)
	{
		return aGain.Length == 3 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_WhiteBalanceGain(this._handle, aGain));
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00004198 File Offset: 0x00002398
	public bool put_AWBAuxRect(int X, int Y, int Width, int Height)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		rc.left = X;
		rc.right = X + Width;
		rc.top = Y;
		rc.bottom = Y + Height;
		return this.CheckHResult(Toupcam.Toupcam_put_AWBAuxRect(this._handle, ref rc));
	}

	// Token: 0x06000101 RID: 257 RVA: 0x0000420C File Offset: 0x0000240C
	public bool get_AWBAuxRect(out int X, out int Y, out int Width, out int Height)
	{
		X = (Y = (Width = (Height = 0)));
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		if (!this.CheckHResult(Toupcam.Toupcam_get_AWBAuxRect(this._handle, out rc)))
		{
			return false;
		}
		X = rc.left;
		Y = rc.top;
		Width = rc.right - rc.left;
		Height = rc.bottom - rc.top;
		return true;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000042A0 File Offset: 0x000024A0
	public bool put_AEAuxRect(int X, int Y, int Width, int Height)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		rc.left = X;
		rc.right = X + Width;
		rc.top = Y;
		rc.bottom = Y + Height;
		return this.CheckHResult(Toupcam.Toupcam_put_AEAuxRect(this._handle, ref rc));
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00004314 File Offset: 0x00002514
	public bool get_AEAuxRect(out int X, out int Y, out int Width, out int Height)
	{
		X = (Y = (Width = (Height = 0)));
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		if (!this.CheckHResult(Toupcam.Toupcam_get_AEAuxRect(this._handle, out rc)))
		{
			return false;
		}
		X = rc.left;
		Y = rc.top;
		Width = rc.right - rc.left;
		Height = rc.bottom - rc.top;
		return true;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000043A7 File Offset: 0x000025A7
	public bool put_BlackBalance(ushort[] aSub)
	{
		return aSub.Length == 3 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_BlackBalance(this._handle, aSub));
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000043E7 File Offset: 0x000025E7
	public bool get_BlackBalance(ushort[] aSub)
	{
		return aSub.Length == 3 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_BlackBalance(this._handle, aSub));
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00004428 File Offset: 0x00002628
	public bool put_ABBAuxRect(int X, int Y, int Width, int Height)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		rc.left = X;
		rc.right = X + Width;
		rc.top = Y;
		rc.bottom = Y + Height;
		return this.CheckHResult(Toupcam.Toupcam_put_ABBAuxRect(this._handle, ref rc));
	}

	// Token: 0x06000107 RID: 263 RVA: 0x0000449C File Offset: 0x0000269C
	public bool get_ABBAuxRect(out int X, out int Y, out int Width, out int Height)
	{
		X = (Y = (Width = (Height = 0)));
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		Toupcam.RECT rc = default(Toupcam.RECT);
		if (!this.CheckHResult(Toupcam.Toupcam_get_ABBAuxRect(this._handle, out rc)))
		{
			return false;
		}
		X = rc.left;
		Y = rc.top;
		Width = rc.right - rc.left;
		Height = rc.bottom - rc.top;
		return true;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00004530 File Offset: 0x00002730
	public bool get_StillResolution(uint nResolutionIndex, out int pWidth, out int pHeight)
	{
		pWidth = (pHeight = 0);
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_StillResolution(this._handle, nResolutionIndex, out pWidth, out pHeight));
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0000457D File Offset: 0x0000277D
	public bool put_VignetEnable(bool bEnable)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_VignetEnable(this._handle, bEnable ? 1 : 0));
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000045BC File Offset: 0x000027BC
	public bool get_VignetEnable(out bool bEnable)
	{
		bEnable = false;
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		int iEanble = 0;
		if (!this.CheckHResult(Toupcam.Toupcam_get_VignetEnable(this._handle, out iEanble)))
		{
			return false;
		}
		bEnable = (iEanble != 0);
		return true;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00004610 File Offset: 0x00002810
	public bool put_VignetAmountInt(int nAmount)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_VignetAmountInt(this._handle, nAmount));
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00004648 File Offset: 0x00002848
	public bool get_VignetAmountInt(out int nAmount)
	{
		nAmount = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_VignetAmountInt(this._handle, out nAmount));
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00004683 File Offset: 0x00002883
	public bool put_VignetMidPointInt(int nMidPoint)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_VignetMidPointInt(this._handle, nMidPoint));
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000046BB File Offset: 0x000028BB
	public bool get_VignetMidPointInt(out int nMidPoint)
	{
		nMidPoint = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_VignetMidPointInt(this._handle, out nMidPoint));
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000046F6 File Offset: 0x000028F6
	public bool put_LEDState(ushort iLed, ushort iState, ushort iPeriod)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_LEDState(this._handle, iLed, iState, iPeriod));
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00004730 File Offset: 0x00002930
	public int write_EEPROM(uint addr, IntPtr pBuffer, uint nBufferLen)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_write_EEPROM(this._handle, addr, pBuffer, nBufferLen);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00004764 File Offset: 0x00002964
	public int read_EEPROM(uint addr, IntPtr pBuffer, uint nBufferLen)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_read_EEPROM(this._handle, addr, pBuffer, nBufferLen);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00004798 File Offset: 0x00002998
	public int write_Pipe(uint pipeNum, IntPtr pBuffer, uint nBufferLen)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_write_Pipe(this._handle, pipeNum, pBuffer, nBufferLen);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x000047CC File Offset: 0x000029CC
	public int read_Pipe(uint pipeNum, IntPtr pBuffer, uint nBufferLen)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_read_Pipe(this._handle, pipeNum, pBuffer, nBufferLen);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00004800 File Offset: 0x00002A00
	public int feed_Pipe(uint pipeNum)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_feed_Pipe(this._handle, pipeNum);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00004832 File Offset: 0x00002A32
	public int write_UART(IntPtr pBuffer, uint nBufferLen)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_write_UART(this._handle, pBuffer, nBufferLen);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00004865 File Offset: 0x00002A65
	public int read_UART(IntPtr pBuffer, uint nBufferLen)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return 0;
		}
		return Toupcam.Toupcam_read_UART(this._handle, pBuffer, nBufferLen);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00004898 File Offset: 0x00002A98
	public bool put_Option(Toupcam.eOPTION iOption, int iValue)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Option(this._handle, iOption, iValue));
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000048D1 File Offset: 0x00002AD1
	public bool get_Option(Toupcam.eOPTION iOption, out int iValue)
	{
		iValue = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Option(this._handle, iOption, out iValue));
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000490D File Offset: 0x00002B0D
	public bool put_Linear(byte[] v8, ushort[] v16)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Linear(this._handle, v8, v16));
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00004946 File Offset: 0x00002B46
	public bool put_Curve(byte[] v8, ushort[] v16)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Curve(this._handle, v8, v16));
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00004980 File Offset: 0x00002B80
	public bool put_ColorMatrix(double[] v)
	{
		return v.Length == 9 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_ColorMatrix(this._handle, v));
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000049CC File Offset: 0x00002BCC
	public bool put_InitWBGain(ushort[] v)
	{
		return v.Length == 3 && this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_InitWBGain(this._handle, v));
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00004A0C File Offset: 0x00002C0C
	public bool get_Temperature(out short pTemperature)
	{
		pTemperature = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Temperature(this._handle, out pTemperature));
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00004A47 File Offset: 0x00002C47
	public bool put_Temperature(short nTemperature)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Temperature(this._handle, nTemperature));
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00004A7F File Offset: 0x00002C7F
	public bool put_Roi(uint xOffset, uint yOffset, uint xWidth, uint yHeight)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_put_Roi(this._handle, xOffset, yOffset, xWidth, yHeight));
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00004ABC File Offset: 0x00002CBC
	public bool get_Roi(out uint pxOffset, out uint pyOffset, out uint pxWidth, out uint pyHeight)
	{
		pxOffset = (pyOffset = (pxWidth = (pyHeight = 0U)));
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_Roi(this._handle, out pxOffset, out pyOffset, out pxWidth, out pyHeight));
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00004B18 File Offset: 0x00002D18
	public bool get_FrameRate(out uint nFrame, out uint nTime, out uint nTotalFrame)
	{
		nFrame = (nTime = (nTotalFrame = 0U));
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_FrameRate(this._handle, out nFrame, out nTime, out nTotalFrame));
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00004B6A File Offset: 0x00002D6A
	public bool LevelRangeAuto()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_LevelRangeAuto(this._handle));
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00004BA4 File Offset: 0x00002DA4
	public bool AwbOnce()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_AwbOnce(this._handle, IntPtr.Zero, IntPtr.Zero));
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00004BF0 File Offset: 0x00002DF0
	[Obsolete("Use AwbOnce")]
	public bool AwbOnePush()
	{
		return this.AwbOnce();
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00004BF8 File Offset: 0x00002DF8
	public bool AwbInit()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_AwbOnce(this._handle, IntPtr.Zero, IntPtr.Zero));
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00004C44 File Offset: 0x00002E44
	public bool AbbOnce()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_AbbOnce(this._handle, IntPtr.Zero, IntPtr.Zero));
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00004C90 File Offset: 0x00002E90
	[Obsolete("Use AbbOnce")]
	public bool AbbOnePush()
	{
		return this.AbbOnce();
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00004C98 File Offset: 0x00002E98
	public bool FfcOnce()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_FfcOnce(this._handle));
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00004CCF File Offset: 0x00002ECF
	[Obsolete("Use FfcOnce")]
	public bool FfcOnePush()
	{
		return this.FfcOnce();
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00004CD7 File Offset: 0x00002ED7
	public bool DfcOnce()
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_DfcOnce(this._handle));
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00004D0E File Offset: 0x00002F0E
	[Obsolete("Use DfcOnce")]
	public bool DfcOnePush()
	{
		return this.DfcOnce();
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00004D16 File Offset: 0x00002F16
	public bool FfcExport(string filepath)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_FfcExport(this._handle, filepath));
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00004D4E File Offset: 0x00002F4E
	public bool FfcImport(string filepath)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_FfcImport(this._handle, filepath));
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00004D86 File Offset: 0x00002F86
	public bool DfcExport(string filepath)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_DfcExport(this._handle, filepath));
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00004DBE File Offset: 0x00002FBE
	public bool DfcImport(string filepath)
	{
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_DfcImport(this._handle, filepath));
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00004DF6 File Offset: 0x00002FF6
	public bool IoControl(uint ioLineNumber, Toupcam.eIoControType eType, int outVal, out int inVal)
	{
		inVal = 0;
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_IoControl(this._handle, ioLineNumber, eType, outVal, out inVal));
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00004E38 File Offset: 0x00003038
	public bool get_AfParam(out Toupcam.AfParam pAfParam)
	{
		pAfParam.idef = (pAfParam.imax = (pAfParam.imin = (pAfParam.imaxabs = (pAfParam.iminabs = (pAfParam.zoneh = (pAfParam.zonev = 0))))));
		return this._handle != null && !this._handle.IsInvalid && !this._handle.IsClosed && this.CheckHResult(Toupcam.Toupcam_get_AfParam(this._handle, out pAfParam));
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00004EB8 File Offset: 0x000030B8
	public bool GetHistogram(Toupcam.DelegateHistogramCallback fnHistogramProc)
	{
		if (this._handle == null || this._handle.IsInvalid || this._handle.IsClosed)
		{
			return false;
		}
		this._dHistogramCallback = fnHistogramProc;
		this._pHistogramCallback = new Toupcam.HISTOGRAM_CALLBACK(Toupcam.HistogramCallback);
		return this.CheckHResult(Toupcam.Toupcam_GetHistogram(this._handle, this._pHistogramCallback, this._id));
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00004F1F File Offset: 0x0000311F
	public static double calcClarityFactor(IntPtr pImageData, int bits, uint nImgWidth, uint nImgHeight)
	{
		return Toupcam.Toupcam_calc_ClarityFactor(pImageData, bits, nImgWidth, nImgHeight);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00004F2A File Offset: 0x0000312A
	public static void deBayerV2(uint nBayer, int nW, int nH, IntPtr input, IntPtr output, byte nBitDepth, byte nBitCount)
	{
		Toupcam.Toupcam_deBayerV2(nBayer, nW, nH, input, output, nBitDepth, nBitCount);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00004F3B File Offset: 0x0000313B
	public static int Replug(string id)
	{
		return Toupcam.Toupcam_Replug(id);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00004F44 File Offset: 0x00003144
	private static void ProgressCallback(int percent, IntPtr pCallbackCtx)
	{
		object obj = null;
		if (Toupcam._map.TryGetValue(pCallbackCtx.ToInt32(), out obj) && obj != null)
		{
			Toupcam.DelegateProgress pdelegate = obj as Toupcam.DelegateProgress;
			if (pdelegate != null)
			{
				pdelegate(percent);
			}
		}
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00004F7C File Offset: 0x0000317C
	public static int Update(string camId, string filePath, Toupcam.DelegateProgress pdelegate)
	{
		Toupcam.PROGRESS_CALLBACK pProgressCallback = new Toupcam.PROGRESS_CALLBACK(Toupcam.ProgressCallback);
		IntPtr id = new IntPtr(Interlocked.Increment(ref Toupcam._sid));
		Toupcam._map.Add(id.ToInt32(), pdelegate);
		int result = Toupcam.Toupcam_Update(camId, filePath, pProgressCallback, id);
		Toupcam._map.Remove(id.ToInt32());
		return result;
	}

	// Token: 0x04000001 RID: 1
	public const int TEMP_DEF = 6503;

	// Token: 0x04000002 RID: 2
	public const int TEMP_MIN = 2000;

	// Token: 0x04000003 RID: 3
	public const int TEMP_MAX = 15000;

	// Token: 0x04000004 RID: 4
	public const int TINT_DEF = 1000;

	// Token: 0x04000005 RID: 5
	public const int TINT_MIN = 200;

	// Token: 0x04000006 RID: 6
	public const int TINT_MAX = 2500;

	// Token: 0x04000007 RID: 7
	public const int HUE_DEF = 0;

	// Token: 0x04000008 RID: 8
	public const int HUE_MIN = -180;

	// Token: 0x04000009 RID: 9
	public const int HUE_MAX = 180;

	// Token: 0x0400000A RID: 10
	public const int SATURATION_DEF = 128;

	// Token: 0x0400000B RID: 11
	public const int SATURATION_MIN = 0;

	// Token: 0x0400000C RID: 12
	public const int SATURATION_MAX = 255;

	// Token: 0x0400000D RID: 13
	public const int BRIGHTNESS_DEF = 0;

	// Token: 0x0400000E RID: 14
	public const int BRIGHTNESS_MIN = -64;

	// Token: 0x0400000F RID: 15
	public const int BRIGHTNESS_MAX = 64;

	// Token: 0x04000010 RID: 16
	public const int CONTRAST_DEF = 0;

	// Token: 0x04000011 RID: 17
	public const int CONTRAST_MIN = -100;

	// Token: 0x04000012 RID: 18
	public const int CONTRAST_MAX = 100;

	// Token: 0x04000013 RID: 19
	public const int GAMMA_DEF = 100;

	// Token: 0x04000014 RID: 20
	public const int GAMMA_MIN = 20;

	// Token: 0x04000015 RID: 21
	public const int GAMMA_MAX = 180;

	// Token: 0x04000016 RID: 22
	public const int AETARGET_DEF = 120;

	// Token: 0x04000017 RID: 23
	public const int AETARGET_MIN = 16;

	// Token: 0x04000018 RID: 24
	public const int AETARGET_MAX = 220;

	// Token: 0x04000019 RID: 25
	public const int WBGAIN_DEF = 0;

	// Token: 0x0400001A RID: 26
	public const int WBGAIN_MIN = -127;

	// Token: 0x0400001B RID: 27
	public const int WBGAIN_MAX = 127;

	// Token: 0x0400001C RID: 28
	public const int BLACKLEVEL_MIN = 0;

	// Token: 0x0400001D RID: 29
	public const int BLACKLEVEL8_MAX = 31;

	// Token: 0x0400001E RID: 30
	public const int BLACKLEVEL10_MAX = 124;

	// Token: 0x0400001F RID: 31
	public const int BLACKLEVEL12_MAX = 496;

	// Token: 0x04000020 RID: 32
	public const int BLACKLEVEL14_MAX = 1984;

	// Token: 0x04000021 RID: 33
	public const int BLACKLEVEL16_MAX = 7936;

	// Token: 0x04000022 RID: 34
	public const int SHARPENING_STRENGTH_DEF = 0;

	// Token: 0x04000023 RID: 35
	public const int SHARPENING_STRENGTH_MIN = 0;

	// Token: 0x04000024 RID: 36
	public const int SHARPENING_STRENGTH_MAX = 500;

	// Token: 0x04000025 RID: 37
	public const int SHARPENING_RADIUS_DEF = 2;

	// Token: 0x04000026 RID: 38
	public const int SHARPENING_RADIUS_MIN = 1;

	// Token: 0x04000027 RID: 39
	public const int SHARPENING_RADIUS_MAX = 10;

	// Token: 0x04000028 RID: 40
	public const int SHARPENING_THRESHOLD_DEF = 0;

	// Token: 0x04000029 RID: 41
	public const int SHARPENING_THRESHOLD_MIN = 0;

	// Token: 0x0400002A RID: 42
	public const int SHARPENING_THRESHOLD_MAX = 255;

	// Token: 0x0400002B RID: 43
	public const int AUTOEXPO_THRESHOLD_DEF = 5;

	// Token: 0x0400002C RID: 44
	public const int AUTOEXPO_THRESHOLD_MIN = 2;

	// Token: 0x0400002D RID: 45
	public const int AUTOEXPO_THRESHOLD_MAX = 15;

	// Token: 0x0400002E RID: 46
	public const int BANDWIDTH_DEF = 90;

	// Token: 0x0400002F RID: 47
	public const int BANDWIDTH_MIN = 1;

	// Token: 0x04000030 RID: 48
	public const int BANDWIDTH_MAX = 100;

	// Token: 0x04000031 RID: 49
	public const int DENOISE_DEF = 0;

	// Token: 0x04000032 RID: 50
	public const int DENOISE_MIN = 0;

	// Token: 0x04000033 RID: 51
	public const int DENOISE_MAX = 100;

	// Token: 0x04000034 RID: 52
	public const int TEC_TARGET_MIN = -300;

	// Token: 0x04000035 RID: 53
	public const int TEC_TARGET_DEF = 0;

	// Token: 0x04000036 RID: 54
	public const int TEC_TARGET_MAX = 300;

	// Token: 0x04000037 RID: 55
	private const string dll = "toupcam.dll";

	// Token: 0x04000038 RID: 56
	private const CallingConvention cc = CallingConvention.StdCall;

	// Token: 0x04000039 RID: 57
	private const UnmanagedType ut = UnmanagedType.LPWStr;

	// Token: 0x0400003A RID: 58
	private static int _sid = 0;

	// Token: 0x0400003B RID: 59
	private static Dictionary<int, object> _map = new Dictionary<int, object>();

	// Token: 0x0400003C RID: 60
	private Toupcam.SafeCamHandle _handle;

	// Token: 0x0400003D RID: 61
	private IntPtr _id;

	// Token: 0x0400003E RID: 62
	private Toupcam.DelegateDataCallbackV3 _dDataCallbackV3;

	// Token: 0x0400003F RID: 63
	private Toupcam.DelegateEventCallback _dEventCallback;

	// Token: 0x04000040 RID: 64
	private Toupcam.DelegateHistogramCallback _dHistogramCallback;

	// Token: 0x04000041 RID: 65
	private Toupcam.DATA_CALLBACK_V3 _pDataCallbackV3;

	// Token: 0x04000042 RID: 66
	private Toupcam.EVENT_CALLBACK _pEventCallback;

	// Token: 0x04000043 RID: 67
	private Toupcam.HISTOGRAM_CALLBACK _pHistogramCallback;

	// Token: 0x04000044 RID: 68
	private int _hResult;

	// Token: 0x0200001B RID: 27
	[Flags]
	public enum eFLAG : ulong
	{
		// Token: 0x04000611 RID: 1553
		FLAG_CMOS = 1UL,
		// Token: 0x04000612 RID: 1554
		FLAG_CCD_PROGRESSIVE = 2UL,
		// Token: 0x04000613 RID: 1555
		FLAG_CCD_INTERLACED = 4UL,
		// Token: 0x04000614 RID: 1556
		FLAG_ROI_HARDWARE = 8UL,
		// Token: 0x04000615 RID: 1557
		FLAG_MONO = 16UL,
		// Token: 0x04000616 RID: 1558
		FLAG_BINSKIP_SUPPORTED = 32UL,
		// Token: 0x04000617 RID: 1559
		FLAG_USB30 = 64UL,
		// Token: 0x04000618 RID: 1560
		FLAG_TEC = 128UL,
		// Token: 0x04000619 RID: 1561
		FLAG_USB30_OVER_USB20 = 256UL,
		// Token: 0x0400061A RID: 1562
		FLAG_ST4 = 512UL,
		// Token: 0x0400061B RID: 1563
		FLAG_GETTEMPERATURE = 1024UL,
		// Token: 0x0400061C RID: 1564
		FLAG_RAW10 = 4096UL,
		// Token: 0x0400061D RID: 1565
		FLAG_RAW12 = 8192UL,
		// Token: 0x0400061E RID: 1566
		FLAG_RAW14 = 16384UL,
		// Token: 0x0400061F RID: 1567
		FLAG_RAW16 = 32768UL,
		// Token: 0x04000620 RID: 1568
		FLAG_FAN = 65536UL,
		// Token: 0x04000621 RID: 1569
		FLAG_TEC_ONOFF = 131072UL,
		// Token: 0x04000622 RID: 1570
		FLAG_ISP = 262144UL,
		// Token: 0x04000623 RID: 1571
		FLAG_TRIGGER_SOFTWARE = 524288UL,
		// Token: 0x04000624 RID: 1572
		FLAG_TRIGGER_EXTERNAL = 1048576UL,
		// Token: 0x04000625 RID: 1573
		FLAG_TRIGGER_SINGLE = 2097152UL,
		// Token: 0x04000626 RID: 1574
		FLAG_BLACKLEVEL = 4194304UL,
		// Token: 0x04000627 RID: 1575
		FLAG_AUTO_FOCUS = 8388608UL,
		// Token: 0x04000628 RID: 1576
		FLAG_BUFFER = 16777216UL,
		// Token: 0x04000629 RID: 1577
		FLAG_DDR = 33554432UL,
		// Token: 0x0400062A RID: 1578
		FLAG_CG = 67108864UL,
		// Token: 0x0400062B RID: 1579
		FLAG_YUV411 = 134217728UL,
		// Token: 0x0400062C RID: 1580
		FLAG_VUYY = 268435456UL,
		// Token: 0x0400062D RID: 1581
		FLAG_YUV444 = 536870912UL,
		// Token: 0x0400062E RID: 1582
		FLAG_RGB888 = 1073741824UL,
		// Token: 0x0400062F RID: 1583
		[Obsolete("Use FLAG_RAW10")]
		FLAG_BITDEPTH10 = 4096UL,
		// Token: 0x04000630 RID: 1584
		[Obsolete("Use FLAG_RAW12")]
		FLAG_BITDEPTH12 = 8192UL,
		// Token: 0x04000631 RID: 1585
		[Obsolete("Use FLAG_RAW14")]
		FLAG_BITDEPTH14 = 16384UL,
		// Token: 0x04000632 RID: 1586
		[Obsolete("Use FLAG_RAW16")]
		FLAG_BITDEPTH16 = 32768UL,
		// Token: 0x04000633 RID: 1587
		FLAG_RAW8 = 2147483648UL,
		// Token: 0x04000634 RID: 1588
		FLAG_GMCY8 = 4294967296UL,
		// Token: 0x04000635 RID: 1589
		FLAG_GMCY12 = 8589934592UL,
		// Token: 0x04000636 RID: 1590
		FLAG_UYVY = 17179869184UL,
		// Token: 0x04000637 RID: 1591
		FLAG_CGHDR = 34359738368UL,
		// Token: 0x04000638 RID: 1592
		FLAG_GLOBALSHUTTER = 68719476736UL,
		// Token: 0x04000639 RID: 1593
		FLAG_FOCUSMOTOR = 137438953472UL,
		// Token: 0x0400063A RID: 1594
		FLAG_PRECISE_FRAMERATE = 274877906944UL,
		// Token: 0x0400063B RID: 1595
		FLAG_HEAT = 549755813888UL,
		// Token: 0x0400063C RID: 1596
		FLAG_LOW_NOISE = 1099511627776UL,
		// Token: 0x0400063D RID: 1597
		FLAG_LEVELRANGE_HARDWARE = 2199023255552UL,
		// Token: 0x0400063E RID: 1598
		FLAG_EVENT_HARDWARE = 4398046511104UL
	}

	// Token: 0x0200001C RID: 28
	public enum eEVENT : uint
	{
		// Token: 0x04000640 RID: 1600
		EVENT_EXPOSURE = 1U,
		// Token: 0x04000641 RID: 1601
		EVENT_TEMPTINT,
		// Token: 0x04000642 RID: 1602
		EVENT_CHROME,
		// Token: 0x04000643 RID: 1603
		EVENT_IMAGE,
		// Token: 0x04000644 RID: 1604
		EVENT_STILLIMAGE,
		// Token: 0x04000645 RID: 1605
		EVENT_WBGAIN,
		// Token: 0x04000646 RID: 1606
		EVENT_TRIGGERFAIL,
		// Token: 0x04000647 RID: 1607
		EVENT_BLACK,
		// Token: 0x04000648 RID: 1608
		EVENT_FFC,
		// Token: 0x04000649 RID: 1609
		EVENT_DFC,
		// Token: 0x0400064A RID: 1610
		EVENT_ROI,
		// Token: 0x0400064B RID: 1611
		EVENT_LEVELRANGE,
		// Token: 0x0400064C RID: 1612
		EVENT_ERROR = 128U,
		// Token: 0x0400064D RID: 1613
		EVENT_DISCONNECTED,
		// Token: 0x0400064E RID: 1614
		EVENT_NOFRAMETIMEOUT,
		// Token: 0x0400064F RID: 1615
		EVENT_AFFEEDBACK,
		// Token: 0x04000650 RID: 1616
		EVENT_AFPOSITION,
		// Token: 0x04000651 RID: 1617
		EVENT_NOPACKETTIMEOUT,
		// Token: 0x04000652 RID: 1618
		EVENT_EXPO_START = 16384U,
		// Token: 0x04000653 RID: 1619
		EVENT_EXPO_STOP,
		// Token: 0x04000654 RID: 1620
		EVENT_TRIGGER_ALLOW,
		// Token: 0x04000655 RID: 1621
		EVENT_FACTORY = 32769U
	}

	// Token: 0x0200001D RID: 29
	public enum eOPTION : uint
	{
		// Token: 0x04000657 RID: 1623
		OPTION_NOFRAME_TIMEOUT = 1U,
		// Token: 0x04000658 RID: 1624
		OPTION_THREAD_PRIORITY,
		// Token: 0x04000659 RID: 1625
		OPTION_RAW = 4U,
		// Token: 0x0400065A RID: 1626
		OPTION_HISTOGRAM,
		// Token: 0x0400065B RID: 1627
		OPTION_BITDEPTH,
		// Token: 0x0400065C RID: 1628
		OPTION_FAN,
		// Token: 0x0400065D RID: 1629
		OPTION_TEC,
		// Token: 0x0400065E RID: 1630
		OPTION_LINEAR,
		// Token: 0x0400065F RID: 1631
		OPTION_CURVE,
		// Token: 0x04000660 RID: 1632
		OPTION_TRIGGER,
		// Token: 0x04000661 RID: 1633
		OPTION_RGB,
		// Token: 0x04000662 RID: 1634
		OPTION_COLORMATIX,
		// Token: 0x04000663 RID: 1635
		OPTION_WBGAIN,
		// Token: 0x04000664 RID: 1636
		OPTION_TECTARGET,
		// Token: 0x04000665 RID: 1637
		OPTION_AUTOEXP_POLICY,
		// Token: 0x04000666 RID: 1638
		OPTION_FRAMERATE,
		// Token: 0x04000667 RID: 1639
		OPTION_DEMOSAIC,
		// Token: 0x04000668 RID: 1640
		OPTION_DEMOSAIC_VIDEO,
		// Token: 0x04000669 RID: 1641
		OPTION_DEMOSAIC_STILL,
		// Token: 0x0400066A RID: 1642
		OPTION_BLACKLEVEL,
		// Token: 0x0400066B RID: 1643
		OPTION_MULTITHREAD,
		// Token: 0x0400066C RID: 1644
		OPTION_BINNING,
		// Token: 0x0400066D RID: 1645
		OPTION_ROTATE,
		// Token: 0x0400066E RID: 1646
		OPTION_CG,
		// Token: 0x0400066F RID: 1647
		OPTION_PIXEL_FORMAT,
		// Token: 0x04000670 RID: 1648
		OPTION_FFC,
		// Token: 0x04000671 RID: 1649
		OPTION_DDR_DEPTH,
		// Token: 0x04000672 RID: 1650
		OPTION_DFC,
		// Token: 0x04000673 RID: 1651
		OPTION_SHARPENING,
		// Token: 0x04000674 RID: 1652
		OPTION_FACTORY,
		// Token: 0x04000675 RID: 1653
		OPTION_TEC_VOLTAGE,
		// Token: 0x04000676 RID: 1654
		OPTION_TEC_VOLTAGE_MAX,
		// Token: 0x04000677 RID: 1655
		OPTION_DEVICE_RESET,
		// Token: 0x04000678 RID: 1656
		OPTION_UPSIDE_DOWN,
		// Token: 0x04000679 RID: 1657
		OPTION_AFPOSITION,
		// Token: 0x0400067A RID: 1658
		OPTION_AFMODE,
		// Token: 0x0400067B RID: 1659
		OPTION_AFZONE,
		// Token: 0x0400067C RID: 1660
		OPTION_AFFEEDBACK,
		// Token: 0x0400067D RID: 1661
		OPTION_TESTPATTERN,
		// Token: 0x0400067E RID: 1662
		OPTION_AUTOEXP_THRESHOLD,
		// Token: 0x0400067F RID: 1663
		OPTION_BYTEORDER,
		// Token: 0x04000680 RID: 1664
		OPTION_NOPACKET_TIMEOUT,
		// Token: 0x04000681 RID: 1665
		OPTION_MAX_PRECISE_FRAMERATE,
		// Token: 0x04000682 RID: 1666
		OPTION_PRECISE_FRAMERATE,
		// Token: 0x04000683 RID: 1667
		OPTION_BANDWIDTH,
		// Token: 0x04000684 RID: 1668
		OPTION_RELOAD,
		// Token: 0x04000685 RID: 1669
		OPTION_CALLBACK_THREAD,
		// Token: 0x04000686 RID: 1670
		OPTION_FRONTEND_DEQUE_LENGTH,
		// Token: 0x04000687 RID: 1671
		OPTION_FRAME_DEQUE_LENGTH = 49U,
		// Token: 0x04000688 RID: 1672
		OPTION_MIN_PRECISE_FRAMERATE,
		// Token: 0x04000689 RID: 1673
		OPTION_SEQUENCER_ONOFF,
		// Token: 0x0400068A RID: 1674
		OPTION_SEQUENCER_NUMBER,
		// Token: 0x0400068B RID: 1675
		OPTION_SEQUENCER_EXPOTIME = 16777216U,
		// Token: 0x0400068C RID: 1676
		OPTION_SEQUENCER_EXPOGAIN = 33554432U,
		// Token: 0x0400068D RID: 1677
		OPTION_DENOISE = 53U,
		// Token: 0x0400068E RID: 1678
		OPTION_HEAT_MAX,
		// Token: 0x0400068F RID: 1679
		OPTION_HEAT,
		// Token: 0x04000690 RID: 1680
		OPTION_LOW_NOISE,
		// Token: 0x04000691 RID: 1681
		OPTION_POWER,
		// Token: 0x04000692 RID: 1682
		OPTION_GLOBAL_RESET_MODE,
		// Token: 0x04000693 RID: 1683
		OPTION_OPEN_USB_ERRORCODE,
		// Token: 0x04000694 RID: 1684
		OPTION_LINUX_USB_ZEROCOPY,
		// Token: 0x04000695 RID: 1685
		OPTION_FLUSH,
		// Token: 0x04000696 RID: 1686
		OPTION_NUMBER_DROP_FRAME,
		// Token: 0x04000697 RID: 1687
		OPTION_DUMP_CFG,
		// Token: 0x04000698 RID: 1688
		OPTION_DEFECT_PIXEL,
		// Token: 0x04000699 RID: 1689
		OPTION_BACKEND_DEQUE_LENGTH
	}

	// Token: 0x0200001E RID: 30
	public enum ePIXELFORMAT : uint
	{
		// Token: 0x0400069B RID: 1691
		PIXELFORMAT_RAW8,
		// Token: 0x0400069C RID: 1692
		PIXELFORMAT_RAW10,
		// Token: 0x0400069D RID: 1693
		PIXELFORMAT_RAW12,
		// Token: 0x0400069E RID: 1694
		PIXELFORMAT_RAW14,
		// Token: 0x0400069F RID: 1695
		PIXELFORMAT_RAW16,
		// Token: 0x040006A0 RID: 1696
		PIXELFORMAT_YUV411,
		// Token: 0x040006A1 RID: 1697
		PIXELFORMAT_VUYY,
		// Token: 0x040006A2 RID: 1698
		PIXELFORMAT_YUV444,
		// Token: 0x040006A3 RID: 1699
		PIXELFORMAT_RGB888,
		// Token: 0x040006A4 RID: 1700
		PIXELFORMAT_GMCY8,
		// Token: 0x040006A5 RID: 1701
		PIXELFORMAT_GMCY12,
		// Token: 0x040006A6 RID: 1702
		PIXELFORMAT_UYVY
	}

	// Token: 0x0200001F RID: 31
	public enum eFRAMEINFO_FLAG : uint
	{
		// Token: 0x040006A8 RID: 1704
		FRAMEINFO_FLAG_SEQ = 1U,
		// Token: 0x040006A9 RID: 1705
		FRAMEINFO_FLAG_TIMESTAMP
	}

	// Token: 0x02000020 RID: 32
	public enum eIoControType : uint
	{
		// Token: 0x040006AB RID: 1707
		IOCONTROLTYPE_GET_SUPPORTEDMODE = 1U,
		// Token: 0x040006AC RID: 1708
		IOCONTROLTYPE_GET_GPIODIR = 3U,
		// Token: 0x040006AD RID: 1709
		IOCONTROLTYPE_SET_GPIODIR,
		// Token: 0x040006AE RID: 1710
		IOCONTROLTYPE_GET_FORMAT,
		// Token: 0x040006AF RID: 1711
		IOCONTROLTYPE_SET_FORMAT,
		// Token: 0x040006B0 RID: 1712
		IOCONTROLTYPE_GET_OUTPUTINVERTER,
		// Token: 0x040006B1 RID: 1713
		IOCONTROLTYPE_SET_OUTPUTINVERTER,
		// Token: 0x040006B2 RID: 1714
		IOCONTROLTYPE_GET_INPUTACTIVATION,
		// Token: 0x040006B3 RID: 1715
		IOCONTROLTYPE_SET_INPUTACTIVATION,
		// Token: 0x040006B4 RID: 1716
		IOCONTROLTYPE_GET_DEBOUNCERTIME,
		// Token: 0x040006B5 RID: 1717
		IOCONTROLTYPE_SET_DEBOUNCERTIME,
		// Token: 0x040006B6 RID: 1718
		IOCONTROLTYPE_GET_TRIGGERSOURCE,
		// Token: 0x040006B7 RID: 1719
		IOCONTROLTYPE_SET_TRIGGERSOURCE,
		// Token: 0x040006B8 RID: 1720
		IOCONTROLTYPE_GET_TRIGGERDELAY,
		// Token: 0x040006B9 RID: 1721
		IOCONTROLTYPE_SET_TRIGGERDELAY,
		// Token: 0x040006BA RID: 1722
		IOCONTROLTYPE_GET_BURSTCOUNTER,
		// Token: 0x040006BB RID: 1723
		IOCONTROLTYPE_SET_BURSTCOUNTER,
		// Token: 0x040006BC RID: 1724
		IOCONTROLTYPE_GET_COUNTERSOURCE,
		// Token: 0x040006BD RID: 1725
		IOCONTROLTYPE_SET_COUNTERSOURCE,
		// Token: 0x040006BE RID: 1726
		IOCONTROLTYPE_GET_COUNTERVALUE,
		// Token: 0x040006BF RID: 1727
		IOCONTROLTYPE_SET_COUNTERVALUE,
		// Token: 0x040006C0 RID: 1728
		IOCONTROLTYPE_SET_RESETCOUNTER = 24U,
		// Token: 0x040006C1 RID: 1729
		IOCONTROLTYPE_GET_PWM_FREQ,
		// Token: 0x040006C2 RID: 1730
		IOCONTROLTYPE_SET_PWM_FREQ,
		// Token: 0x040006C3 RID: 1731
		IOCONTROLTYPE_GET_PWM_DUTYRATIO,
		// Token: 0x040006C4 RID: 1732
		IOCONTROLTYPE_SET_PWM_DUTYRATIO,
		// Token: 0x040006C5 RID: 1733
		IOCONTROLTYPE_GET_PWMSOURCE,
		// Token: 0x040006C6 RID: 1734
		IOCONTROLTYPE_SET_PWMSOURCE,
		// Token: 0x040006C7 RID: 1735
		IOCONTROLTYPE_GET_OUTPUTMODE,
		// Token: 0x040006C8 RID: 1736
		IOCONTROLTYPE_SET_OUTPUTMODE,
		// Token: 0x040006C9 RID: 1737
		IOCONTROLTYPE_GET_STROBEDELAYMODE,
		// Token: 0x040006CA RID: 1738
		IOCONTROLTYPE_SET_STROBEDELAYMODE,
		// Token: 0x040006CB RID: 1739
		IOCONTROLTYPE_GET_STROBEDELAYTIME,
		// Token: 0x040006CC RID: 1740
		IOCONTROLTYPE_SET_STROBEDELAYTIME,
		// Token: 0x040006CD RID: 1741
		IOCONTROLTYPE_GET_STROBEDURATION,
		// Token: 0x040006CE RID: 1742
		IOCONTROLTYPE_SET_STROBEDURATION,
		// Token: 0x040006CF RID: 1743
		IOCONTROLTYPE_GET_USERVALUE,
		// Token: 0x040006D0 RID: 1744
		IOCONTROLTYPE_SET_USERVALUE,
		// Token: 0x040006D1 RID: 1745
		IOCONTROLTYPE_GET_UART_ENABLE,
		// Token: 0x040006D2 RID: 1746
		IOCONTROLTYPE_SET_UART_ENABLE,
		// Token: 0x040006D3 RID: 1747
		IOCONTROLTYPE_GET_UART_BAUDRATE,
		// Token: 0x040006D4 RID: 1748
		IOCONTROLTYPE_SET_UART_BAUDRATE,
		// Token: 0x040006D5 RID: 1749
		IOCONTROLTYPE_GET_UART_LINEMODE,
		// Token: 0x040006D6 RID: 1750
		IOCONTROLTYPE_SET_UART_LINEMODE
	}

	// Token: 0x02000021 RID: 33
	public enum eLevelRange : ushort
	{
		// Token: 0x040006D8 RID: 1752
		LEVELRANGE_MANUAL,
		// Token: 0x040006D9 RID: 1753
		LEVELRANGE_ONCE,
		// Token: 0x040006DA RID: 1754
		LEVELRANGE_CONTINUE,
		// Token: 0x040006DB RID: 1755
		LEVELRANGE_ROI = 65535
	}

	// Token: 0x02000022 RID: 34
	public struct Resolution
	{
		// Token: 0x040006DC RID: 1756
		public uint width;

		// Token: 0x040006DD RID: 1757
		public uint height;
	}

	// Token: 0x02000023 RID: 35
	public struct ModelV2
	{
		// Token: 0x040006DE RID: 1758
		public string name;

		// Token: 0x040006DF RID: 1759
		public ulong flag;

		// Token: 0x040006E0 RID: 1760
		public uint maxspeed;

		// Token: 0x040006E1 RID: 1761
		public uint preview;

		// Token: 0x040006E2 RID: 1762
		public uint still;

		// Token: 0x040006E3 RID: 1763
		public uint maxfanspeed;

		// Token: 0x040006E4 RID: 1764
		public uint ioctrol;

		// Token: 0x040006E5 RID: 1765
		public float xpixsz;

		// Token: 0x040006E6 RID: 1766
		public float ypixsz;

		// Token: 0x040006E7 RID: 1767
		public Toupcam.Resolution[] res;
	}

	// Token: 0x02000024 RID: 36
	public struct DeviceV2
	{
		// Token: 0x040006E8 RID: 1768
		public string displayname;

		// Token: 0x040006E9 RID: 1769
		public string id;

		// Token: 0x040006EA RID: 1770
		public Toupcam.ModelV2 model;
	}

	// Token: 0x02000025 RID: 37
	public struct FrameInfoV2
	{
		// Token: 0x040006EB RID: 1771
		public uint width;

		// Token: 0x040006EC RID: 1772
		public uint height;

		// Token: 0x040006ED RID: 1773
		public uint flag;

		// Token: 0x040006EE RID: 1774
		public uint seq;

		// Token: 0x040006EF RID: 1775
		public ulong timestamp;
	}

	// Token: 0x02000026 RID: 38
	public struct AfParam
	{
		// Token: 0x040006F0 RID: 1776
		public int imax;

		// Token: 0x040006F1 RID: 1777
		public int imin;

		// Token: 0x040006F2 RID: 1778
		public int idef;

		// Token: 0x040006F3 RID: 1779
		public int imaxabs;

		// Token: 0x040006F4 RID: 1780
		public int iminabs;

		// Token: 0x040006F5 RID: 1781
		public int zoneh;

		// Token: 0x040006F6 RID: 1782
		public int zonev;
	}

	// Token: 0x02000027 RID: 39
	[Obsolete("Use ModelV2")]
	public struct Model
	{
		// Token: 0x040006F7 RID: 1783
		public string name;

		// Token: 0x040006F8 RID: 1784
		public uint flag;

		// Token: 0x040006F9 RID: 1785
		public uint maxspeed;

		// Token: 0x040006FA RID: 1786
		public uint preview;

		// Token: 0x040006FB RID: 1787
		public uint still;

		// Token: 0x040006FC RID: 1788
		public Toupcam.Resolution[] res;
	}

	// Token: 0x02000028 RID: 40
	[Obsolete("Use DeviceV2")]
	public struct Device
	{
		// Token: 0x040006FD RID: 1789
		public string displayname;

		// Token: 0x040006FE RID: 1790
		public string id;

		// Token: 0x040006FF RID: 1791
		public Toupcam.Model model;
	}

	// Token: 0x02000029 RID: 41
	// (Invoke) Token: 0x060004BC RID: 1212
	public delegate void DelegateEventCallback(Toupcam.eEVENT nEvent);

	// Token: 0x0200002A RID: 42
	// (Invoke) Token: 0x060004C0 RID: 1216
	public delegate void DelegateDataCallbackV3(IntPtr pData, ref Toupcam.FrameInfoV2 info, bool bSnap);

	// Token: 0x0200002B RID: 43
	// (Invoke) Token: 0x060004C4 RID: 1220
	public delegate void DelegateHistogramCallback(float[] aHistY, float[] aHistR, float[] aHistG, float[] aHistB);

	// Token: 0x0200002C RID: 44
	// (Invoke) Token: 0x060004C8 RID: 1224
	public delegate void DelegateProgress(int percent);

	// Token: 0x0200002D RID: 45
	// (Invoke) Token: 0x060004CC RID: 1228
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void EVENT_CALLBACK(Toupcam.eEVENT nEvent, IntPtr pCtx);

	// Token: 0x0200002E RID: 46
	// (Invoke) Token: 0x060004D0 RID: 1232
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void DATA_CALLBACK_V3(IntPtr pData, IntPtr pInfo, bool bSnap, IntPtr pCallbackCtx);

	// Token: 0x0200002F RID: 47
	// (Invoke) Token: 0x060004D4 RID: 1236
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void HISTOGRAM_CALLBACK(IntPtr aHistY, IntPtr aHistR, IntPtr aHistG, IntPtr aHistB, IntPtr pCtx);

	// Token: 0x02000030 RID: 48
	// (Invoke) Token: 0x060004D8 RID: 1240
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void PROGRESS_CALLBACK(int percent, IntPtr pCtx);

	// Token: 0x02000031 RID: 49
	public class SafeCamHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060004DB RID: 1243
		[DllImport("toupcam.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
		private static extern void Toupcam_Close(IntPtr h);

		// Token: 0x060004DC RID: 1244 RVA: 0x0008E6E6 File Offset: 0x0008C8E6
		public SafeCamHandle() : base(true)
		{
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0008E6EF File Offset: 0x0008C8EF
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			Toupcam.SafeCamHandle.Toupcam_Close(this.handle);
			return true;
		}
	}

	// Token: 0x02000032 RID: 50
	private struct RECT
	{
		// Token: 0x04000700 RID: 1792
		public int left;

		// Token: 0x04000701 RID: 1793
		public int top;

		// Token: 0x04000702 RID: 1794
		public int right;

		// Token: 0x04000703 RID: 1795
		public int bottom;
	}
}
