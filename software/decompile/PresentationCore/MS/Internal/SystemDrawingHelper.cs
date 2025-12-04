using System;
using System.IO;

namespace MS.Internal
{
	// Token: 0x02000104 RID: 260
	internal static class SystemDrawingHelper
	{
		// Token: 0x06000CFB RID: 3323 RVA: 0x000A4140 File Offset: 0x000A2740
		internal static bool IsBitmap(object data)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(false);
			return systemDrawingExtensionMethods != null && systemDrawingExtensionMethods.IsBitmap(data);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000A4160 File Offset: 0x000A2760
		internal static bool IsImage(object data)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(false);
			return systemDrawingExtensionMethods != null && systemDrawingExtensionMethods.IsImage(data);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x000A4180 File Offset: 0x000A2780
		internal static bool IsMetafile(object data)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(false);
			return systemDrawingExtensionMethods != null && systemDrawingExtensionMethods.IsMetafile(data);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x000A41A0 File Offset: 0x000A27A0
		internal static IntPtr GetHandleFromMetafile(object data)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(false);
			if (systemDrawingExtensionMethods == null)
			{
				return IntPtr.Zero;
			}
			return systemDrawingExtensionMethods.GetHandleFromMetafile(data);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x000A41C4 File Offset: 0x000A27C4
		internal static object GetMetafileFromHemf(IntPtr hMetafile)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods == null)
			{
				return null;
			}
			return systemDrawingExtensionMethods.GetMetafileFromHemf(hMetafile);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000A41E4 File Offset: 0x000A27E4
		internal static object GetBitmap(object data)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods == null)
			{
				return null;
			}
			return systemDrawingExtensionMethods.GetBitmap(data);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x000A4204 File Offset: 0x000A2804
		internal static IntPtr GetHBitmap(object data, out int width, out int height)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods != null)
			{
				return systemDrawingExtensionMethods.GetHBitmap(data, out width, out height);
			}
			width = (height = 0);
			return IntPtr.Zero;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000A4234 File Offset: 0x000A2834
		internal static IntPtr GetHBitmapFromBitmap(object data)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(false);
			if (systemDrawingExtensionMethods == null)
			{
				return IntPtr.Zero;
			}
			return systemDrawingExtensionMethods.GetHBitmapFromBitmap(data);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x000A4258 File Offset: 0x000A2858
		internal static IntPtr ConvertMetafileToHBitmap(IntPtr handle)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods == null)
			{
				return IntPtr.Zero;
			}
			return systemDrawingExtensionMethods.ConvertMetafileToHBitmap(handle);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x000A427C File Offset: 0x000A287C
		internal static Stream GetCommentFromGifStream(Stream stream)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods == null)
			{
				return null;
			}
			return systemDrawingExtensionMethods.GetCommentFromGifStream(stream);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x000A429C File Offset: 0x000A289C
		internal static void SaveMetafileToImageStream(MemoryStream metafileStream, Stream imageStream)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods != null)
			{
				systemDrawingExtensionMethods.SaveMetafileToImageStream(metafileStream, imageStream);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x000A42BC File Offset: 0x000A28BC
		internal static object GetBitmapFromBitmapSource(object source)
		{
			SystemDrawingExtensionMethods systemDrawingExtensionMethods = AssemblyHelper.ExtensionsForSystemDrawing(true);
			if (systemDrawingExtensionMethods == null)
			{
				return null;
			}
			return systemDrawingExtensionMethods.GetBitmapFromBitmapSource(source);
		}
	}
}
