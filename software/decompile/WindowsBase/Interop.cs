using System;
using System.IO.Compression;
using System.Runtime.InteropServices;

// Token: 0x02000002 RID: 2
internal static class Interop
{
	// Token: 0x020001BB RID: 443
	internal static class zlib
	{
		// Token: 0x0600113B RID: 4411
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_DeflateInit2_")]
		internal static extern ZLibNative.ErrorCode DeflateInit2_(ref ZLibNative.ZStream stream, ZLibNative.CompressionLevel level, ZLibNative.CompressionMethod method, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy);

		// Token: 0x0600113C RID: 4412
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_Deflate")]
		internal static extern ZLibNative.ErrorCode Deflate(ref ZLibNative.ZStream stream, ZLibNative.FlushCode flush);

		// Token: 0x0600113D RID: 4413
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_DeflateEnd")]
		internal static extern ZLibNative.ErrorCode DeflateEnd(ref ZLibNative.ZStream stream);

		// Token: 0x0600113E RID: 4414
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_InflateInit2_")]
		internal static extern ZLibNative.ErrorCode InflateInit2_(ref ZLibNative.ZStream stream, int windowBits);

		// Token: 0x0600113F RID: 4415
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_Inflate")]
		internal static extern ZLibNative.ErrorCode Inflate(ref ZLibNative.ZStream stream, ZLibNative.FlushCode flush);

		// Token: 0x06001140 RID: 4416
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_InflateEnd")]
		internal static extern ZLibNative.ErrorCode InflateEnd(ref ZLibNative.ZStream stream);

		// Token: 0x06001141 RID: 4417
		[DllImport("clrcompression.dll", EntryPoint = "CompressionNative_Crc32")]
		internal unsafe static extern uint crc32(uint crc, byte* buffer, int len);

		// Token: 0x040013D9 RID: 5081
		internal static readonly byte[] ZLibVersion = new byte[]
		{
			49,
			46,
			50,
			46,
			51,
			0
		};
	}

	// Token: 0x020001BC RID: 444
	internal static class Libraries
	{
		// Token: 0x040013DA RID: 5082
		internal const string Advapi32 = "advapi32.dll";

		// Token: 0x040013DB RID: 5083
		internal const string BCrypt = "BCrypt.dll";

		// Token: 0x040013DC RID: 5084
		internal const string CoreComm_L1_1_1 = "api-ms-win-core-comm-l1-1-1.dll";

		// Token: 0x040013DD RID: 5085
		internal const string Crypt32 = "crypt32.dll";

		// Token: 0x040013DE RID: 5086
		internal const string Error_L1 = "api-ms-win-core-winrt-error-l1-1-0.dll";

		// Token: 0x040013DF RID: 5087
		internal const string HttpApi = "httpapi.dll";

		// Token: 0x040013E0 RID: 5088
		internal const string IpHlpApi = "iphlpapi.dll";

		// Token: 0x040013E1 RID: 5089
		internal const string Kernel32 = "kernel32.dll";

		// Token: 0x040013E2 RID: 5090
		internal const string Memory_L1_3 = "api-ms-win-core-memory-l1-1-3.dll";

		// Token: 0x040013E3 RID: 5091
		internal const string Mswsock = "mswsock.dll";

		// Token: 0x040013E4 RID: 5092
		internal const string NCrypt = "ncrypt.dll";

		// Token: 0x040013E5 RID: 5093
		internal const string NtDll = "ntdll.dll";

		// Token: 0x040013E6 RID: 5094
		internal const string Odbc32 = "odbc32.dll";

		// Token: 0x040013E7 RID: 5095
		internal const string OleAut32 = "oleaut32.dll";

		// Token: 0x040013E8 RID: 5096
		internal const string PerfCounter = "perfcounter.dll";

		// Token: 0x040013E9 RID: 5097
		internal const string RoBuffer = "api-ms-win-core-winrt-robuffer-l1-1-0.dll";

		// Token: 0x040013EA RID: 5098
		internal const string Secur32 = "secur32.dll";

		// Token: 0x040013EB RID: 5099
		internal const string Shell32 = "shell32.dll";

		// Token: 0x040013EC RID: 5100
		internal const string SspiCli = "sspicli.dll";

		// Token: 0x040013ED RID: 5101
		internal const string User32 = "user32.dll";

		// Token: 0x040013EE RID: 5102
		internal const string Version = "version.dll";

		// Token: 0x040013EF RID: 5103
		internal const string WebSocket = "websocket.dll";

		// Token: 0x040013F0 RID: 5104
		internal const string WinHttp = "winhttp.dll";

		// Token: 0x040013F1 RID: 5105
		internal const string WinMM = "winmm.dll";

		// Token: 0x040013F2 RID: 5106
		internal const string Ws2_32 = "ws2_32.dll";

		// Token: 0x040013F3 RID: 5107
		internal const string Wtsapi32 = "wtsapi32.dll";

		// Token: 0x040013F4 RID: 5108
		internal const string CompressionNative = "clrcompression.dll";
	}
}
