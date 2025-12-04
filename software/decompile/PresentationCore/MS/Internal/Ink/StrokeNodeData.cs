using System;
using System.Windows;

namespace MS.Internal.Ink
{
	// Token: 0x02000333 RID: 819
	internal struct StrokeNodeData
	{
		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002290 RID: 8848 RVA: 0x000F6487 File Offset: 0x000F4A87
		internal static StrokeNodeData Empty
		{
			get
			{
				return StrokeNodeData.s_empty;
			}
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x000F648E File Offset: 0x000F4A8E
		internal StrokeNodeData(Point position)
		{
			this._position = position;
			this._pressure = 1f;
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x000F64A2 File Offset: 0x000F4AA2
		internal StrokeNodeData(Point position, float pressure)
		{
			this._position = position;
			this._pressure = pressure;
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x000F64B2 File Offset: 0x000F4AB2
		internal bool IsEmpty
		{
			get
			{
				return DoubleUtil.AreClose((double)this._pressure, (double)StrokeNodeData.s_empty._pressure);
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000F64CB File Offset: 0x000F4ACB
		internal Point Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x000F64D3 File Offset: 0x000F4AD3
		internal float PressureFactor
		{
			get
			{
				return this._pressure;
			}
		}

		// Token: 0x0400164E RID: 5710
		private static StrokeNodeData s_empty;

		// Token: 0x0400164F RID: 5711
		private Point _position;

		// Token: 0x04001650 RID: 5712
		private float _pressure;
	}
}
