using System;
using System.IO;
using System.IO.Packaging;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B1 RID: 177
	[FriendAccessAllowed]
	internal static class PackagePartExtensions
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x00037EBE File Offset: 0x000364BE
		internal static Stream GetSeekableStream(this PackagePart packPart)
		{
			return packPart.GetSeekableStream(FileMode.OpenOrCreate, packPart.Package.FileOpenAccess);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00037ED2 File Offset: 0x000364D2
		internal static Stream GetSeekableStream(this PackagePart packPart, FileMode mode)
		{
			return packPart.GetSeekableStream(mode, packPart.Package.FileOpenAccess);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00037EE8 File Offset: 0x000364E8
		internal static Stream GetSeekableStream(this PackagePart packPart, FileMode mode, FileAccess access)
		{
			Stream stream = packPart.GetStream(mode, access);
			if (stream.CanSeek)
			{
				return stream;
			}
			Stream result;
			using (stream)
			{
				MemoryStream memoryStream = new MemoryStream((int)stream.Length);
				stream.CopyTo(memoryStream);
				memoryStream.Position = 0L;
				result = memoryStream;
			}
			return result;
		}
	}
}
