using System;
using System.IO;

namespace dnSpy.Documents
{
	// Token: 0x02000509 RID: 1289
	internal static class FileUtils
	{
		// Token: 0x060029B3 RID: 10675 RVA: 0x000AD0C4 File Offset: 0x000AB2C4
		public static bool IsFileInDir(string dir, string file)
		{
			if (dir.Length >= file.Length)
			{
				return false;
			}
			char c = file[dir.Length];
			return (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar) && file.StartsWith(dir, StringComparison.OrdinalIgnoreCase) && file.IndexOfAny(FileUtils.dirSeps, dir.Length + 1) < 0;
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x000AD122 File Offset: 0x000AB322
		// Note: this type is marked as 'beforefieldinit'.
		static FileUtils()
		{
			char[] array2;
			if (Path.DirectorySeparatorChar != Path.AltDirectorySeparatorChar)
			{
				char[] array = new char[2];
				array[0] = Path.DirectorySeparatorChar;
				array2 = array;
				array[1] = Path.AltDirectorySeparatorChar;
			}
			else
			{
				(array2 = new char[1])[0] = Path.DirectorySeparatorChar;
			}
			FileUtils.dirSeps = array2;
		}

		// Token: 0x04001013 RID: 4115
		private static readonly char[] dirSeps;
	}
}
