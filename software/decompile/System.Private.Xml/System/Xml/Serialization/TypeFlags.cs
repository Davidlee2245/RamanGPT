using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000608 RID: 1544
	internal enum TypeFlags
	{
		// Token: 0x0400220D RID: 8717
		None,
		// Token: 0x0400220E RID: 8718
		Abstract,
		// Token: 0x0400220F RID: 8719
		Reference,
		// Token: 0x04002210 RID: 8720
		Special = 4,
		// Token: 0x04002211 RID: 8721
		CanBeAttributeValue = 8,
		// Token: 0x04002212 RID: 8722
		CanBeTextValue = 16,
		// Token: 0x04002213 RID: 8723
		CanBeElementValue = 32,
		// Token: 0x04002214 RID: 8724
		HasCustomFormatter = 64,
		// Token: 0x04002215 RID: 8725
		AmbiguousDataType = 128,
		// Token: 0x04002216 RID: 8726
		IgnoreDefault = 512,
		// Token: 0x04002217 RID: 8727
		HasIsEmpty = 1024,
		// Token: 0x04002218 RID: 8728
		HasDefaultConstructor = 2048,
		// Token: 0x04002219 RID: 8729
		XmlEncodingNotRequired = 4096,
		// Token: 0x0400221A RID: 8730
		UseReflection = 16384,
		// Token: 0x0400221B RID: 8731
		CollapseWhitespace = 32768,
		// Token: 0x0400221C RID: 8732
		OptionalValue = 65536,
		// Token: 0x0400221D RID: 8733
		CtorInaccessible = 131072,
		// Token: 0x0400221E RID: 8734
		UsePrivateImplementation = 262144,
		// Token: 0x0400221F RID: 8735
		GenericInterface = 524288,
		// Token: 0x04002220 RID: 8736
		Unsupported = 1048576
	}
}
