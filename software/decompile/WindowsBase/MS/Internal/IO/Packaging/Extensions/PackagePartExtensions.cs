using System;
using System.IO.Packaging;

namespace MS.Internal.IO.Packaging.Extensions
{
	// Token: 0x020000F1 RID: 241
	internal static class PackagePartExtensions
	{
		// Token: 0x060007EE RID: 2030 RVA: 0x000412A7 File Offset: 0x0003F8A7
		public static ContentType ValidatedContentType(this PackagePart packagePart)
		{
			return new ContentType(packagePart.ContentType);
		}
	}
}
