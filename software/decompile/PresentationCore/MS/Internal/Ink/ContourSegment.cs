using System;
using System.Windows;

namespace MS.Internal.Ink
{
	// Token: 0x0200032D RID: 813
	internal struct ContourSegment
	{
		// Token: 0x06002241 RID: 8769 RVA: 0x000F3338 File Offset: 0x000F1938
		internal ContourSegment(Point begin, Point end)
		{
			this._begin = begin;
			this._vector = (DoubleUtil.AreClose(begin, end) ? new Vector(0.0, 0.0) : (end - begin));
			this._radius = new Vector(0.0, 0.0);
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000F3398 File Offset: 0x000F1998
		internal ContourSegment(Point begin, Point end, Point center)
		{
			this._begin = begin;
			this._vector = end - begin;
			this._radius = center - begin;
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x000F33BB File Offset: 0x000F19BB
		internal bool IsArc
		{
			get
			{
				return this._radius.X != 0.0 || this._radius.Y != 0.0;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002244 RID: 8772 RVA: 0x000F33EE File Offset: 0x000F19EE
		internal Point Begin
		{
			get
			{
				return this._begin;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x000F33F6 File Offset: 0x000F19F6
		internal Point End
		{
			get
			{
				return this._begin + this._vector;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x000F3409 File Offset: 0x000F1A09
		internal Vector Vector
		{
			get
			{
				return this._vector;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x000F3411 File Offset: 0x000F1A11
		internal Vector Radius
		{
			get
			{
				return this._radius;
			}
		}

		// Token: 0x04001633 RID: 5683
		private Point _begin;

		// Token: 0x04001634 RID: 5684
		private Vector _vector;

		// Token: 0x04001635 RID: 5685
		private Vector _radius;
	}
}
