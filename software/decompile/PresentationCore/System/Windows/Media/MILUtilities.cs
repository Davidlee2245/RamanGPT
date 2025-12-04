using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000684 RID: 1668
	internal static class MILUtilities
	{
		// Token: 0x060042CF RID: 17103 RVA: 0x00169970 File Offset: 0x00167F70
		internal unsafe static void ConvertToD3DMATRIX(Matrix* matrix, D3DMATRIX* d3dMatrix)
		{
			*d3dMatrix = MILUtilities.D3DMATRIXIdentity;
			*(float*)d3dMatrix = (float)(*(double*)matrix);
			*(float*)(d3dMatrix + 4 / sizeof(D3DMATRIX)) = (float)(*(double*)(matrix + 8 / sizeof(Matrix)));
			*(float*)(d3dMatrix + (IntPtr)4 * 4 / (IntPtr)sizeof(D3DMATRIX)) = (float)(*(double*)(matrix + (IntPtr)2 * 8 / (IntPtr)sizeof(Matrix)));
			*(float*)(d3dMatrix + (IntPtr)5 * 4 / (IntPtr)sizeof(D3DMATRIX)) = (float)(*(double*)(matrix + (IntPtr)3 * 8 / (IntPtr)sizeof(Matrix)));
			*(float*)(d3dMatrix + (IntPtr)12 * 4 / (IntPtr)sizeof(D3DMATRIX)) = (float)(*(double*)(matrix + (IntPtr)4 * 8 / (IntPtr)sizeof(Matrix)));
			*(float*)(d3dMatrix + (IntPtr)13 * 4 / (IntPtr)sizeof(D3DMATRIX)) = (float)(*(double*)(matrix + (IntPtr)5 * 8 / (IntPtr)sizeof(Matrix)));
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x001699D8 File Offset: 0x00167FD8
		internal unsafe static void ConvertFromD3DMATRIX(D3DMATRIX* d3dMatrix, Matrix* matrix)
		{
			*(double*)matrix = (double)(*(float*)d3dMatrix);
			*(double*)(matrix + 8 / sizeof(Matrix)) = (double)(*(float*)(d3dMatrix + 4 / sizeof(D3DMATRIX)));
			*(double*)(matrix + (IntPtr)2 * 8 / (IntPtr)sizeof(Matrix)) = (double)(*(float*)(d3dMatrix + (IntPtr)4 * 4 / (IntPtr)sizeof(D3DMATRIX)));
			*(double*)(matrix + (IntPtr)3 * 8 / (IntPtr)sizeof(Matrix)) = (double)(*(float*)(d3dMatrix + (IntPtr)5 * 4 / (IntPtr)sizeof(D3DMATRIX)));
			*(double*)(matrix + (IntPtr)4 * 8 / (IntPtr)sizeof(Matrix)) = (double)(*(float*)(d3dMatrix + (IntPtr)12 * 4 / (IntPtr)sizeof(D3DMATRIX)));
			*(double*)(matrix + (IntPtr)5 * 8 / (IntPtr)sizeof(Matrix)) = (double)(*(float*)(d3dMatrix + (IntPtr)13 * 4 / (IntPtr)sizeof(D3DMATRIX)));
			*(int*)(matrix + (IntPtr)6 * 8 / (IntPtr)sizeof(Matrix)) = 4;
		}

		// Token: 0x060042D1 RID: 17105
		[DllImport("wpfgfx_cor3.dll")]
		private static extern int MIL3DCalcProjected2DBounds(ref D3DMATRIX pFullTransform3D, ref MILUtilities.MILRect3D pboxBounds, out MILUtilities.MilRectF prcDestRect);

		// Token: 0x060042D2 RID: 17106
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilUtility_CopyPixelBuffer", PreserveSig = false)]
		internal unsafe static extern void MILCopyPixelBuffer(byte* pOutputBuffer, uint outputBufferSize, uint outputBufferStride, uint outputBufferOffsetInBits, byte* pInputBuffer, uint inputBufferSize, uint inputBufferStride, uint inputBufferOffsetInBits, uint height, uint copyWidthInBits);

		// Token: 0x060042D3 RID: 17107 RVA: 0x00169A40 File Offset: 0x00168040
		internal static Rect ProjectBounds(ref Matrix3D viewProjMatrix, ref Rect3D originalBox)
		{
			D3DMATRIX d3DMATRIX = CompositionResourceManager.Matrix3DToD3DMATRIX(viewProjMatrix);
			MILUtilities.MILRect3D milrect3D = new MILUtilities.MILRect3D(ref originalBox);
			MILUtilities.MilRectF milRectF = default(MILUtilities.MilRectF);
			HRESULT.Check(MILUtilities.MIL3DCalcProjected2DBounds(ref d3DMATRIX, ref milrect3D, out milRectF));
			if (milRectF.Left == milRectF.Right || milRectF.Top == milRectF.Bottom)
			{
				return Rect.Empty;
			}
			return new Rect((double)milRectF.Left, (double)milRectF.Top, (double)(milRectF.Right - milRectF.Left), (double)(milRectF.Bottom - milRectF.Top));
		}

		// Token: 0x04002A06 RID: 10758
		internal static readonly D3DMATRIX D3DMATRIXIdentity = new D3DMATRIX(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);

		// Token: 0x02000685 RID: 1669
		internal struct MILRect3D
		{
			// Token: 0x060042D5 RID: 17109 RVA: 0x00169B34 File Offset: 0x00168134
			public MILRect3D(ref Rect3D rect)
			{
				this.X = (float)rect.X;
				this.Y = (float)rect.Y;
				this.Z = (float)rect.Z;
				this.LengthX = (float)rect.SizeX;
				this.LengthY = (float)rect.SizeY;
				this.LengthZ = (float)rect.SizeZ;
			}

			// Token: 0x04002A07 RID: 10759
			public float X;

			// Token: 0x04002A08 RID: 10760
			public float Y;

			// Token: 0x04002A09 RID: 10761
			public float Z;

			// Token: 0x04002A0A RID: 10762
			public float LengthX;

			// Token: 0x04002A0B RID: 10763
			public float LengthY;

			// Token: 0x04002A0C RID: 10764
			public float LengthZ;
		}

		// Token: 0x02000686 RID: 1670
		internal struct MilRectF
		{
			// Token: 0x04002A0D RID: 10765
			public float Left;

			// Token: 0x04002A0E RID: 10766
			public float Top;

			// Token: 0x04002A0F RID: 10767
			public float Right;

			// Token: 0x04002A10 RID: 10768
			public float Bottom;
		}
	}
}
