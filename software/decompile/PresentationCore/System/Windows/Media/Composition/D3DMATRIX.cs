using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x02000010 RID: 16
	[StructLayout(LayoutKind.Explicit)]
	internal struct D3DMATRIX
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00084854 File Offset: 0x00082E54
		internal D3DMATRIX(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44)
		{
			this._11 = m11;
			this._12 = m12;
			this._13 = m13;
			this._14 = m14;
			this._21 = m21;
			this._22 = m22;
			this._23 = m23;
			this._24 = m24;
			this._31 = m31;
			this._32 = m32;
			this._33 = m33;
			this._34 = m34;
			this._41 = m41;
			this._42 = m42;
			this._43 = m43;
			this._44 = m44;
		}

		// Token: 0x04000016 RID: 22
		[FieldOffset(0)]
		internal float _11;

		// Token: 0x04000017 RID: 23
		[FieldOffset(4)]
		internal float _12;

		// Token: 0x04000018 RID: 24
		[FieldOffset(8)]
		internal float _13;

		// Token: 0x04000019 RID: 25
		[FieldOffset(12)]
		internal float _14;

		// Token: 0x0400001A RID: 26
		[FieldOffset(16)]
		internal float _21;

		// Token: 0x0400001B RID: 27
		[FieldOffset(20)]
		internal float _22;

		// Token: 0x0400001C RID: 28
		[FieldOffset(24)]
		internal float _23;

		// Token: 0x0400001D RID: 29
		[FieldOffset(28)]
		internal float _24;

		// Token: 0x0400001E RID: 30
		[FieldOffset(32)]
		internal float _31;

		// Token: 0x0400001F RID: 31
		[FieldOffset(36)]
		internal float _32;

		// Token: 0x04000020 RID: 32
		[FieldOffset(40)]
		internal float _33;

		// Token: 0x04000021 RID: 33
		[FieldOffset(44)]
		internal float _34;

		// Token: 0x04000022 RID: 34
		[FieldOffset(48)]
		internal float _41;

		// Token: 0x04000023 RID: 35
		[FieldOffset(52)]
		internal float _42;

		// Token: 0x04000024 RID: 36
		[FieldOffset(56)]
		internal float _43;

		// Token: 0x04000025 RID: 37
		[FieldOffset(60)]
		internal float _44;
	}
}
