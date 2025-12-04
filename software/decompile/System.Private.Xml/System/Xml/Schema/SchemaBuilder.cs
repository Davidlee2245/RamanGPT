using System;

namespace System.Xml.Schema
{
	// Token: 0x02000337 RID: 823
	internal abstract class SchemaBuilder
	{
		// Token: 0x060020E2 RID: 8418
		internal abstract bool ProcessElement(string prefix, string name, string ns);

		// Token: 0x060020E3 RID: 8419
		internal abstract void ProcessAttribute(string prefix, string name, string ns, string value);

		// Token: 0x060020E4 RID: 8420
		internal abstract bool IsContentParsed();

		// Token: 0x060020E5 RID: 8421
		internal abstract void ProcessMarkup(XmlNode[] markup);

		// Token: 0x060020E6 RID: 8422
		internal abstract void ProcessCData(string value);

		// Token: 0x060020E7 RID: 8423
		internal abstract void StartChildren();

		// Token: 0x060020E8 RID: 8424
		internal abstract void EndChildren();
	}
}
