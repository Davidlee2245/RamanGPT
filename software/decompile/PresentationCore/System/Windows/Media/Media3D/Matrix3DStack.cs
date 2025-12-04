using System;
using System.Collections.Generic;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200070D RID: 1805
	internal class Matrix3DStack
	{
		// Token: 0x060045D3 RID: 17875 RVA: 0x00171032 File Offset: 0x0016F632
		public void Clear()
		{
			this._stack.Clear();
		}

		// Token: 0x060045D4 RID: 17876 RVA: 0x0017103F File Offset: 0x0016F63F
		public Matrix3D Pop()
		{
			Matrix3D top = this.Top;
			this._stack.RemoveAt(this._stack.Count - 1);
			return top;
		}

		// Token: 0x060045D5 RID: 17877 RVA: 0x0017105F File Offset: 0x0016F65F
		public void Push(Matrix3D matrix)
		{
			if (this._stack.Count > 0)
			{
				matrix.Append(this.Top);
			}
			this._stack.Add(matrix);
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060045D6 RID: 17878 RVA: 0x00171088 File Offset: 0x0016F688
		public int Count
		{
			get
			{
				return this._stack.Count;
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060045D7 RID: 17879 RVA: 0x00171095 File Offset: 0x0016F695
		public bool IsEmpty
		{
			get
			{
				return this._stack.Count == 0;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060045D8 RID: 17880 RVA: 0x001710A5 File Offset: 0x0016F6A5
		public Matrix3D Top
		{
			get
			{
				return this._stack[this._stack.Count - 1];
			}
		}

		// Token: 0x04002C05 RID: 11269
		private readonly List<Matrix3D> _stack = new List<Matrix3D>();
	}
}
