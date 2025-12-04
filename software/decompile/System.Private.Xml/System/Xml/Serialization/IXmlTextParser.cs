using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005A7 RID: 1447
	public interface IXmlTextParser
	{
		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06003BCF RID: 15311
		// (set) Token: 0x06003BD0 RID: 15312
		bool Normalized { get; set; }

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06003BD1 RID: 15313
		// (set) Token: 0x06003BD2 RID: 15314
		WhitespaceHandling WhitespaceHandling { get; set; }
	}
}
