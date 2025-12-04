using System;

namespace dnlib.DotNet
{
	// Token: 0x0200015C RID: 348
	public enum VariantType : uint
	{
		// Token: 0x04000583 RID: 1411
		Empty,
		// Token: 0x04000584 RID: 1412
		None = 0U,
		// Token: 0x04000585 RID: 1413
		Null,
		// Token: 0x04000586 RID: 1414
		I2,
		// Token: 0x04000587 RID: 1415
		I4,
		// Token: 0x04000588 RID: 1416
		R4,
		// Token: 0x04000589 RID: 1417
		R8,
		// Token: 0x0400058A RID: 1418
		CY,
		// Token: 0x0400058B RID: 1419
		Date,
		// Token: 0x0400058C RID: 1420
		BStr,
		// Token: 0x0400058D RID: 1421
		Dispatch,
		// Token: 0x0400058E RID: 1422
		Error,
		// Token: 0x0400058F RID: 1423
		Bool,
		// Token: 0x04000590 RID: 1424
		Variant,
		// Token: 0x04000591 RID: 1425
		Unknown,
		// Token: 0x04000592 RID: 1426
		Decimal,
		// Token: 0x04000593 RID: 1427
		I1 = 16U,
		// Token: 0x04000594 RID: 1428
		UI1,
		// Token: 0x04000595 RID: 1429
		UI2,
		// Token: 0x04000596 RID: 1430
		UI4,
		// Token: 0x04000597 RID: 1431
		I8,
		// Token: 0x04000598 RID: 1432
		UI8,
		// Token: 0x04000599 RID: 1433
		Int,
		// Token: 0x0400059A RID: 1434
		UInt,
		// Token: 0x0400059B RID: 1435
		Void,
		// Token: 0x0400059C RID: 1436
		HResult,
		// Token: 0x0400059D RID: 1437
		Ptr,
		// Token: 0x0400059E RID: 1438
		SafeArray,
		// Token: 0x0400059F RID: 1439
		CArray,
		// Token: 0x040005A0 RID: 1440
		UserDefined,
		// Token: 0x040005A1 RID: 1441
		LPStr,
		// Token: 0x040005A2 RID: 1442
		LPWStr,
		// Token: 0x040005A3 RID: 1443
		Record = 36U,
		// Token: 0x040005A4 RID: 1444
		IntPtr,
		// Token: 0x040005A5 RID: 1445
		UIntPtr,
		// Token: 0x040005A6 RID: 1446
		FileTime = 64U,
		// Token: 0x040005A7 RID: 1447
		Blob,
		// Token: 0x040005A8 RID: 1448
		Stream,
		// Token: 0x040005A9 RID: 1449
		Storage,
		// Token: 0x040005AA RID: 1450
		StreamedObject,
		// Token: 0x040005AB RID: 1451
		StoredObject,
		// Token: 0x040005AC RID: 1452
		BlobObject,
		// Token: 0x040005AD RID: 1453
		CF,
		// Token: 0x040005AE RID: 1454
		CLSID,
		// Token: 0x040005AF RID: 1455
		VersionedStream,
		// Token: 0x040005B0 RID: 1456
		BStrBlob = 4095U,
		// Token: 0x040005B1 RID: 1457
		Vector,
		// Token: 0x040005B2 RID: 1458
		Array = 8192U,
		// Token: 0x040005B3 RID: 1459
		ByRef = 16384U,
		// Token: 0x040005B4 RID: 1460
		Reserved = 32768U,
		// Token: 0x040005B5 RID: 1461
		Illegal = 65535U,
		// Token: 0x040005B6 RID: 1462
		IllegalMasked = 4095U,
		// Token: 0x040005B7 RID: 1463
		TypeMask = 4095U,
		// Token: 0x040005B8 RID: 1464
		NotInitialized = 4294967295U
	}
}
