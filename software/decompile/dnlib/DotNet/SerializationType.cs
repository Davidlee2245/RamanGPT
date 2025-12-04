using System;

namespace dnlib.DotNet
{
	// Token: 0x0200011A RID: 282
	internal enum SerializationType : byte
	{
		// Token: 0x04000487 RID: 1159
		Undefined,
		// Token: 0x04000488 RID: 1160
		Boolean = 2,
		// Token: 0x04000489 RID: 1161
		Char,
		// Token: 0x0400048A RID: 1162
		I1,
		// Token: 0x0400048B RID: 1163
		U1,
		// Token: 0x0400048C RID: 1164
		I2,
		// Token: 0x0400048D RID: 1165
		U2,
		// Token: 0x0400048E RID: 1166
		I4,
		// Token: 0x0400048F RID: 1167
		U4,
		// Token: 0x04000490 RID: 1168
		I8,
		// Token: 0x04000491 RID: 1169
		U8,
		// Token: 0x04000492 RID: 1170
		R4,
		// Token: 0x04000493 RID: 1171
		R8,
		// Token: 0x04000494 RID: 1172
		String,
		// Token: 0x04000495 RID: 1173
		SZArray = 29,
		// Token: 0x04000496 RID: 1174
		Type = 80,
		// Token: 0x04000497 RID: 1175
		TaggedObject,
		// Token: 0x04000498 RID: 1176
		Field = 83,
		// Token: 0x04000499 RID: 1177
		Property,
		// Token: 0x0400049A RID: 1178
		Enum
	}
}
