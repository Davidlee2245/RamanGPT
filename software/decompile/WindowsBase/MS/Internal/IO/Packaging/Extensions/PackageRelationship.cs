using System;
using System.IO.Packaging;

namespace MS.Internal.IO.Packaging.Extensions
{
	// Token: 0x020000F2 RID: 242
	internal class PackageRelationship
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x000412B4 File Offset: 0x0003F8B4
		public static Uri ContainerRelationshipPartName
		{
			get
			{
				return PackUriHelper.CreatePartUri(new Uri("/_rels/.rels", UriKind.Relative));
			}
		}
	}
}
