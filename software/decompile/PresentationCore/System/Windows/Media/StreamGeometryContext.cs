using System;
using System.Collections.Generic;
using System.Windows.Threading;

namespace System.Windows.Media
{
	// Token: 0x02000123 RID: 291
	public abstract class StreamGeometryContext : DispatcherObject, IDisposable
	{
		// Token: 0x06000ED2 RID: 3794 RVA: 0x00088418 File Offset: 0x00086A18
		internal StreamGeometryContext()
		{
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x000ABB52 File Offset: 0x000AA152
		void IDisposable.Dispose()
		{
			base.VerifyAccess();
			this.DisposeCore();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000ABB66 File Offset: 0x000AA166
		public virtual void Close()
		{
			this.DisposeCore();
		}

		// Token: 0x06000ED5 RID: 3797
		public abstract void BeginFigure(Point startPoint, bool isFilled, bool isClosed);

		// Token: 0x06000ED6 RID: 3798
		public abstract void LineTo(Point point, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000ED7 RID: 3799
		public abstract void QuadraticBezierTo(Point point1, Point point2, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000ED8 RID: 3800
		public abstract void BezierTo(Point point1, Point point2, Point point3, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000ED9 RID: 3801
		public abstract void PolyLineTo(IList<Point> points, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000EDA RID: 3802
		public abstract void PolyQuadraticBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000EDB RID: 3803
		public abstract void PolyBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000EDC RID: 3804
		public abstract void ArcTo(Point point, Size size, double rotationAngle, bool isLargeArc, SweepDirection sweepDirection, bool isStroked, bool isSmoothJoin);

		// Token: 0x06000EDD RID: 3805 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void DisposeCore()
		{
		}

		// Token: 0x06000EDE RID: 3806
		internal abstract void SetClosedState(bool closed);
	}
}
