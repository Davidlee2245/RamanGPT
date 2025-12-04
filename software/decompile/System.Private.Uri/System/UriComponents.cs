using System;

namespace System
{
	// Token: 0x02000019 RID: 25
	[Flags]
	public enum UriComponents
	{
		// Token: 0x04000093 RID: 147
		Scheme = 1,
		// Token: 0x04000094 RID: 148
		UserInfo = 2,
		// Token: 0x04000095 RID: 149
		Host = 4,
		// Token: 0x04000096 RID: 150
		Port = 8,
		// Token: 0x04000097 RID: 151
		Path = 16,
		// Token: 0x04000098 RID: 152
		Query = 32,
		// Token: 0x04000099 RID: 153
		Fragment = 64,
		// Token: 0x0400009A RID: 154
		StrongPort = 128,
		// Token: 0x0400009B RID: 155
		NormalizedHost = 256,
		// Token: 0x0400009C RID: 156
		KeepDelimiter = 1073741824,
		// Token: 0x0400009D RID: 157
		SerializationInfoString = -2147483648,
		// Token: 0x0400009E RID: 158
		AbsoluteUri = 127,
		// Token: 0x0400009F RID: 159
		HostAndPort = 132,
		// Token: 0x040000A0 RID: 160
		StrongAuthority = 134,
		// Token: 0x040000A1 RID: 161
		SchemeAndServer = 13,
		// Token: 0x040000A2 RID: 162
		HttpRequestUrl = 61,
		// Token: 0x040000A3 RID: 163
		PathAndQuery = 48
	}
}
