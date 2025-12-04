using System;
using System.Collections.Generic;
using System.Windows;

namespace MS.Internal.Ink
{
	// Token: 0x02000332 RID: 818
	internal struct Quad
	{
		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x000F62D7 File Offset: 0x000F48D7
		internal static Quad Empty
		{
			get
			{
				return Quad.s_empty;
			}
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000F62DE File Offset: 0x000F48DE
		internal Quad(Point a, Point b, Point c, Point d)
		{
			this._A = a;
			this._B = b;
			this._C = c;
			this._D = d;
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x000F62FD File Offset: 0x000F48FD
		// (set) Token: 0x06002284 RID: 8836 RVA: 0x000F6305 File Offset: 0x000F4905
		internal Point A
		{
			get
			{
				return this._A;
			}
			set
			{
				this._A = value;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x000F630E File Offset: 0x000F490E
		// (set) Token: 0x06002286 RID: 8838 RVA: 0x000F6316 File Offset: 0x000F4916
		internal Point B
		{
			get
			{
				return this._B;
			}
			set
			{
				this._B = value;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x000F631F File Offset: 0x000F491F
		// (set) Token: 0x06002288 RID: 8840 RVA: 0x000F6327 File Offset: 0x000F4927
		internal Point C
		{
			get
			{
				return this._C;
			}
			set
			{
				this._C = value;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002289 RID: 8841 RVA: 0x000F6330 File Offset: 0x000F4930
		// (set) Token: 0x0600228A RID: 8842 RVA: 0x000F6338 File Offset: 0x000F4938
		internal Point D
		{
			get
			{
				return this._D;
			}
			set
			{
				this._D = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		internal Point this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return this._A;
				case 1:
					return this._B;
				case 2:
					return this._C;
				case 3:
					return this._D;
				default:
					throw new IndexOutOfRangeException("index");
				}
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x000F6381 File Offset: 0x000F4981
		internal bool IsEmpty
		{
			get
			{
				return this._A == this._B && this._C == this._D;
			}
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x000F63A9 File Offset: 0x000F49A9
		internal void GetPoints(List<Point> pointBuffer)
		{
			pointBuffer.Add(this._A);
			pointBuffer.Add(this._B);
			pointBuffer.Add(this._C);
			pointBuffer.Add(this._D);
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x000F63DB File Offset: 0x000F49DB
		internal Rect Bounds
		{
			get
			{
				if (!this.IsEmpty)
				{
					return Rect.Union(new Rect(this._A, this._B), new Rect(this._C, this._D));
				}
				return Rect.Empty;
			}
		}

		// Token: 0x04001649 RID: 5705
		private static Quad s_empty = new Quad(new Point(0.0, 0.0), new Point(0.0, 0.0), new Point(0.0, 0.0), new Point(0.0, 0.0));

		// Token: 0x0400164A RID: 5706
		private Point _A;

		// Token: 0x0400164B RID: 5707
		private Point _B;

		// Token: 0x0400164C RID: 5708
		private Point _C;

		// Token: 0x0400164D RID: 5709
		private Point _D;
	}
}
