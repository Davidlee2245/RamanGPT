using System;

namespace System.Xml
{
	// Token: 0x02000077 RID: 119
	internal enum BinXmlToken
	{
		// Token: 0x040001D8 RID: 472
		Error,
		// Token: 0x040001D9 RID: 473
		NotImpl = -2,
		// Token: 0x040001DA RID: 474
		EOF,
		// Token: 0x040001DB RID: 475
		XmlDecl = 254,
		// Token: 0x040001DC RID: 476
		Encoding = 253,
		// Token: 0x040001DD RID: 477
		DocType = 252,
		// Token: 0x040001DE RID: 478
		System = 251,
		// Token: 0x040001DF RID: 479
		Public = 250,
		// Token: 0x040001E0 RID: 480
		Subset = 249,
		// Token: 0x040001E1 RID: 481
		Element = 248,
		// Token: 0x040001E2 RID: 482
		EndElem = 247,
		// Token: 0x040001E3 RID: 483
		Attr = 246,
		// Token: 0x040001E4 RID: 484
		EndAttrs = 245,
		// Token: 0x040001E5 RID: 485
		PI = 244,
		// Token: 0x040001E6 RID: 486
		Comment = 243,
		// Token: 0x040001E7 RID: 487
		CData = 242,
		// Token: 0x040001E8 RID: 488
		EndCData = 241,
		// Token: 0x040001E9 RID: 489
		Name = 240,
		// Token: 0x040001EA RID: 490
		QName = 239,
		// Token: 0x040001EB RID: 491
		XmlText = 237,
		// Token: 0x040001EC RID: 492
		Nest = 236,
		// Token: 0x040001ED RID: 493
		EndNest = 235,
		// Token: 0x040001EE RID: 494
		Extn = 234,
		// Token: 0x040001EF RID: 495
		NmFlush = 233,
		// Token: 0x040001F0 RID: 496
		SQL_BIT = 6,
		// Token: 0x040001F1 RID: 497
		SQL_TINYINT,
		// Token: 0x040001F2 RID: 498
		SQL_SMALLINT = 1,
		// Token: 0x040001F3 RID: 499
		SQL_INT,
		// Token: 0x040001F4 RID: 500
		SQL_BIGINT = 8,
		// Token: 0x040001F5 RID: 501
		SQL_REAL = 3,
		// Token: 0x040001F6 RID: 502
		SQL_FLOAT,
		// Token: 0x040001F7 RID: 503
		SQL_MONEY,
		// Token: 0x040001F8 RID: 504
		SQL_SMALLMONEY = 20,
		// Token: 0x040001F9 RID: 505
		SQL_DATETIME = 18,
		// Token: 0x040001FA RID: 506
		SQL_SMALLDATETIME,
		// Token: 0x040001FB RID: 507
		SQL_DECIMAL = 10,
		// Token: 0x040001FC RID: 508
		SQL_NUMERIC,
		// Token: 0x040001FD RID: 509
		SQL_UUID = 9,
		// Token: 0x040001FE RID: 510
		SQL_VARBINARY = 15,
		// Token: 0x040001FF RID: 511
		SQL_BINARY = 12,
		// Token: 0x04000200 RID: 512
		SQL_IMAGE = 23,
		// Token: 0x04000201 RID: 513
		SQL_CHAR = 13,
		// Token: 0x04000202 RID: 514
		SQL_VARCHAR = 16,
		// Token: 0x04000203 RID: 515
		SQL_TEXT = 22,
		// Token: 0x04000204 RID: 516
		SQL_NVARCHAR = 17,
		// Token: 0x04000205 RID: 517
		SQL_NCHAR = 14,
		// Token: 0x04000206 RID: 518
		SQL_NTEXT = 24,
		// Token: 0x04000207 RID: 519
		SQL_UDT = 27,
		// Token: 0x04000208 RID: 520
		XSD_KATMAI_DATE = 127,
		// Token: 0x04000209 RID: 521
		XSD_KATMAI_DATETIME = 126,
		// Token: 0x0400020A RID: 522
		XSD_KATMAI_TIME = 125,
		// Token: 0x0400020B RID: 523
		XSD_KATMAI_DATEOFFSET = 124,
		// Token: 0x0400020C RID: 524
		XSD_KATMAI_DATETIMEOFFSET = 123,
		// Token: 0x0400020D RID: 525
		XSD_KATMAI_TIMEOFFSET = 122,
		// Token: 0x0400020E RID: 526
		XSD_BOOLEAN = 134,
		// Token: 0x0400020F RID: 527
		XSD_TIME = 129,
		// Token: 0x04000210 RID: 528
		XSD_DATETIME,
		// Token: 0x04000211 RID: 529
		XSD_DATE,
		// Token: 0x04000212 RID: 530
		XSD_BINHEX,
		// Token: 0x04000213 RID: 531
		XSD_BASE64,
		// Token: 0x04000214 RID: 532
		XSD_DECIMAL = 135,
		// Token: 0x04000215 RID: 533
		XSD_BYTE,
		// Token: 0x04000216 RID: 534
		XSD_UNSIGNEDSHORT,
		// Token: 0x04000217 RID: 535
		XSD_UNSIGNEDINT,
		// Token: 0x04000218 RID: 536
		XSD_UNSIGNEDLONG,
		// Token: 0x04000219 RID: 537
		XSD_QNAME
	}
}
