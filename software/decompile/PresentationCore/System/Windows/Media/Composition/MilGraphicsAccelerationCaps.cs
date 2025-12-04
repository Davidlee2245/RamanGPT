using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005FB RID: 1531
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MilGraphicsAccelerationCaps
	{
		// Token: 0x040027A6 RID: 10150
		internal int TierValue;

		// Token: 0x040027A7 RID: 10151
		internal int HasWDDMSupport;

		// Token: 0x040027A8 RID: 10152
		internal uint PixelShaderVersion;

		// Token: 0x040027A9 RID: 10153
		internal uint VertexShaderVersion;

		// Token: 0x040027AA RID: 10154
		internal uint MaxTextureWidth;

		// Token: 0x040027AB RID: 10155
		internal uint MaxTextureHeight;

		// Token: 0x040027AC RID: 10156
		internal int WindowCompatibleMode;

		// Token: 0x040027AD RID: 10157
		internal uint BitsPerPixel;

		// Token: 0x040027AE RID: 10158
		internal uint HasSSE2Support;

		// Token: 0x040027AF RID: 10159
		internal uint MaxPixelShader30InstructionSlots;
	}
}
