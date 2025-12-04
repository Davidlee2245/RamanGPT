using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001B8 RID: 440
	public class GeneralTransform3DTo2D : Freezable
	{
		// Token: 0x0600148C RID: 5260 RVA: 0x000BDF46 File Offset: 0x000BC546
		internal GeneralTransform3DTo2D()
		{
			this._transformBetween2D = null;
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x000BDF55 File Offset: 0x000BC555
		internal GeneralTransform3DTo2D(Matrix3D projectionTransform, GeneralTransform transformBetween2D)
		{
			this._projectionTransform = projectionTransform;
			this._transformBetween2D = (GeneralTransform)transformBetween2D.GetAsFrozen();
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000BDF78 File Offset: 0x000BC578
		public bool TryTransform(Point3D inPoint, out Point result)
		{
			bool result2 = false;
			result = default(Point);
			Point3D point3D = this._projectionTransform.Transform(inPoint);
			if (this._transformBetween2D != null)
			{
				result = this._transformBetween2D.Transform(new Point(point3D.X, point3D.Y));
				result2 = true;
			}
			return result2;
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x000BDFCC File Offset: 0x000BC5CC
		public Point Transform(Point3D point)
		{
			Point result;
			if (!this.TryTransform(point, out result))
			{
				throw new InvalidOperationException(SR.Get("GeneralTransform_TransformFailed", null));
			}
			return result;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x000BDFF6 File Offset: 0x000BC5F6
		public Rect TransformBounds(Rect3D rect3D)
		{
			if (this._transformBetween2D != null)
			{
				return this._transformBetween2D.TransformBounds(MILUtilities.ProjectBounds(ref this._projectionTransform, ref rect3D));
			}
			return Rect.Empty;
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x000BE01E File Offset: 0x000BC61E
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransform3DTo2D();
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x000BE028 File Offset: 0x000BC628
		protected override void CloneCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2D transform = (GeneralTransform3DTo2D)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x000BE04C File Offset: 0x000BC64C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2D transform = (GeneralTransform3DTo2D)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x000BE070 File Offset: 0x000BC670
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2D transform = (GeneralTransform3DTo2D)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x000BE094 File Offset: 0x000BC694
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2D transform = (GeneralTransform3DTo2D)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000BE0B6 File Offset: 0x000BC6B6
		private void CopyCommon(GeneralTransform3DTo2D transform)
		{
			this._projectionTransform = transform._projectionTransform;
			this._transformBetween2D = transform._transformBetween2D;
		}

		// Token: 0x04000DD9 RID: 3545
		private Matrix3D _projectionTransform;

		// Token: 0x04000DDA RID: 3546
		private GeneralTransform _transformBetween2D;
	}
}
