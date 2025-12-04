using System;

namespace System.Xaml
{
	// Token: 0x02000014 RID: 20
	public enum XamlNodeType : byte
	{
		// Token: 0x0400016E RID: 366
		None,
		// Token: 0x0400016F RID: 367
		StartObject,
		// Token: 0x04000170 RID: 368
		GetObject,
		// Token: 0x04000171 RID: 369
		EndObject,
		// Token: 0x04000172 RID: 370
		StartMember,
		// Token: 0x04000173 RID: 371
		EndMember,
		// Token: 0x04000174 RID: 372
		Value,
		// Token: 0x04000175 RID: 373
		NamespaceDeclaration
	}
}
