using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000613 RID: 1555
	internal enum XmlAttributeFlags
	{
		// Token: 0x04002250 RID: 8784
		Enum = 1,
		// Token: 0x04002251 RID: 8785
		Array,
		// Token: 0x04002252 RID: 8786
		Text = 4,
		// Token: 0x04002253 RID: 8787
		ArrayItems = 8,
		// Token: 0x04002254 RID: 8788
		Elements = 16,
		// Token: 0x04002255 RID: 8789
		Attribute = 32,
		// Token: 0x04002256 RID: 8790
		Root = 64,
		// Token: 0x04002257 RID: 8791
		Type = 128,
		// Token: 0x04002258 RID: 8792
		AnyElements = 256,
		// Token: 0x04002259 RID: 8793
		AnyAttribute = 512,
		// Token: 0x0400225A RID: 8794
		ChoiceIdentifier = 1024,
		// Token: 0x0400225B RID: 8795
		XmlnsDeclarations = 2048
	}
}
