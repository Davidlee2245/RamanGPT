using System;

namespace System.Xml
{
	// Token: 0x02000117 RID: 279
	internal interface IDtdEntityInfo
	{
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000CC3 RID: 3267
		string Name { get; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000CC4 RID: 3268
		bool IsExternal { get; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000CC5 RID: 3269
		bool IsDeclaredInExternal { get; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000CC6 RID: 3270
		bool IsUnparsedEntity { get; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000CC7 RID: 3271
		bool IsParameterEntity { get; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000CC8 RID: 3272
		string BaseUriString { get; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000CC9 RID: 3273
		string DeclaredUriString { get; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000CCA RID: 3274
		string SystemId { get; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000CCB RID: 3275
		string PublicId { get; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000CCC RID: 3276
		string Text { get; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000CCD RID: 3277
		int LineNumber { get; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000CCE RID: 3278
		int LinePosition { get; }
	}
}
