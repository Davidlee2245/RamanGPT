using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001D8 RID: 472
	public class GeneralTransform2DTo3D : Freezable
	{
		// Token: 0x06001763 RID: 5987 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		internal GeneralTransform2DTo3D()
		{
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x000C8DAC File Offset: 0x000C73AC
		internal GeneralTransform2DTo3D(GeneralTransform transform2D, Viewport2DVisual3D containingVisual3D, GeneralTransform3D transform3D)
		{
			Visual visual = containingVisual3D.Visual;
			this._transform3D = (GeneralTransform3D)transform3D.GetCurrentValueAsFrozen();
			GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
			generalTransformGroup.Children.Add((GeneralTransform)transform2D.GetCurrentValueAsFrozen());
			generalTransformGroup.Children.Add((GeneralTransform)visual.TransformToOuterSpace().GetCurrentValueAsFrozen());
			generalTransformGroup.Freeze();
			this._transform2D = generalTransformGroup;
			this._positions = containingVisual3D.InternalPositionsCache;
			this._textureCoords = containingVisual3D.InternalTextureCoordinatesCache;
			this._triIndices = containingVisual3D.InternalTriangleIndicesCache;
			this._childBounds = visual.CalculateSubgraphRenderBoundsOuterSpace();
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x000C8E4C File Offset: 0x000C744C
		public bool TryTransform(Point inPoint, out Point3D result)
		{
			result = default(Point3D);
			Point pt;
			Point3D inPoint2;
			return this._transform2D.TryTransform(inPoint, out pt) && Viewport2DVisual3D.Get3DPointFor2DCoordinate(Viewport2DVisual3D.VisualCoordsToTextureCoords(pt, this._childBounds), out inPoint2, this._positions, this._textureCoords, this._triIndices) && this._transform3D.TryTransform(inPoint2, out result);
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x000C8EB0 File Offset: 0x000C74B0
		public Point3D Transform(Point point)
		{
			Point3D result;
			if (!this.TryTransform(point, out result))
			{
				throw new InvalidOperationException(SR.Get("GeneralTransform_TransformFailed", null));
			}
			return result;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000C8EDA File Offset: 0x000C74DA
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransform2DTo3D();
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000C8EE4 File Offset: 0x000C74E4
		protected override void CloneCore(Freezable sourceFreezable)
		{
			GeneralTransform2DTo3D transform = (GeneralTransform2DTo3D)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x000C8F08 File Offset: 0x000C7508
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			GeneralTransform2DTo3D transform = (GeneralTransform2DTo3D)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000C8F2C File Offset: 0x000C752C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			GeneralTransform2DTo3D transform = (GeneralTransform2DTo3D)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x000C8F50 File Offset: 0x000C7550
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			GeneralTransform2DTo3D transform = (GeneralTransform2DTo3D)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x000C8F74 File Offset: 0x000C7574
		private void CopyCommon(GeneralTransform2DTo3D transform)
		{
			this._transform2D = transform._transform2D;
			this._transform3D = transform._transform3D;
			this._positions = transform._positions;
			this._textureCoords = transform._textureCoords;
			this._triIndices = transform._triIndices;
			this._childBounds = transform._childBounds;
		}

		// Token: 0x04000E58 RID: 3672
		private GeneralTransform _transform2D;

		// Token: 0x04000E59 RID: 3673
		private GeneralTransform3D _transform3D;

		// Token: 0x04000E5A RID: 3674
		private Point3DCollection _positions;

		// Token: 0x04000E5B RID: 3675
		private PointCollection _textureCoords;

		// Token: 0x04000E5C RID: 3676
		private Int32Collection _triIndices;

		// Token: 0x04000E5D RID: 3677
		private Rect _childBounds;
	}
}
