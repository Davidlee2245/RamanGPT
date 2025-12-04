using System;
using System.Runtime.InteropServices;

namespace MS.Win32
{
	// Token: 0x0200000B RID: 11
	internal static class LoadLibraryHelper
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00084784 File Offset: 0x00082D84
		private static bool IsKnowledgeBase2533623OrGreater()
		{
			bool result = false;
			IntPtr zero = IntPtr.Zero;
			if (UnsafeNativeMethods.GetModuleHandleEx(UnsafeNativeMethods.GetModuleHandleFlags.None, "kernel32.dll", out zero) && zero != IntPtr.Zero)
			{
				try
				{
					result = (UnsafeNativeMethods.GetProcAddressNoThrow(new HandleRef(null, zero), "AddDllDirectoryName") != IntPtr.Zero);
				}
				finally
				{
					UnsafeNativeMethods.FreeLibrary(zero);
				}
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000847EC File Offset: 0x00082DEC
		internal static IntPtr SecureLoadLibraryEx(string lpFileName, IntPtr hFile, UnsafeNativeMethods.LoadLibraryFlags dwFlags)
		{
			if (!LoadLibraryHelper.IsKnowledgeBase2533623OrGreater() && (dwFlags & UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_APPLICATION_DIR & UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DEFAULT_DIRS & UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR & UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_SYSTEM32 & UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_USER_DIRS) != UnsafeNativeMethods.LoadLibraryFlags.None)
			{
				dwFlags &= ~(UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_APPLICATION_DIR | UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DEFAULT_DIRS | UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_SYSTEM32 | UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_USER_DIRS);
			}
			return UnsafeNativeMethods.LoadLibraryEx(lpFileName, hFile, dwFlags);
		}
	}
}
