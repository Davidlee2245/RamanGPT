using System;
using System.Collections;

namespace System.Windows.Media
{
	// Token: 0x0200062F RID: 1583
	internal class HitTestWithGeometryDrawingContextWalker : HitTestDrawingContextWalker
	{
		// Token: 0x06003F2E RID: 16174 RVA: 0x0015E312 File Offset: 0x0015C912
		internal HitTestWithGeometryDrawingContextWalker(PathGeometry geometry)
		{
			this._geometry = geometry;
			this._currentTransform = null;
			this._currentClip = null;
			this._intersectionDetail = IntersectionDetail.NotCalculated;
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06003F2F RID: 16175 RVA: 0x0015E336 File Offset: 0x0015C936
		internal override bool IsHit
		{
			get
			{
				return this._intersectionDetail != IntersectionDetail.Empty && this._intersectionDetail > IntersectionDetail.NotCalculated;
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06003F30 RID: 16176 RVA: 0x0015E34C File Offset: 0x0015C94C
		internal override IntersectionDetail IntersectionDetail
		{
			get
			{
				if (this._intersectionDetail == IntersectionDetail.NotCalculated)
				{
					return IntersectionDetail.Empty;
				}
				return this._intersectionDetail;
			}
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x0015E360 File Offset: 0x0015C960
		public override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
			if (geometry == null || geometry.IsEmpty())
			{
				return;
			}
			Geometry geometry2;
			if (this._currentTransform != null && !this._currentTransform.IsIdentity)
			{
				geometry2 = geometry.GetTransformedCopy(this._currentTransform);
			}
			else
			{
				geometry2 = geometry;
			}
			if (this._currentClip != null)
			{
				geometry2 = Geometry.Combine(geometry2, this._currentClip, GeometryCombineMode.Intersect, null);
			}
			if (brush != null)
			{
				this.AccumulateIntersectionDetail(geometry2.FillContainsWithDetail(this._geometry));
			}
			if (pen != null && !this._contains)
			{
				this.AccumulateIntersectionDetail(geometry2.StrokeContainsWithDetail(pen, this._geometry));
			}
			if (this._contains)
			{
				base.StopWalking();
			}
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x0015E3F8 File Offset: 0x0015C9F8
		public override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
			if (glyphRun != null)
			{
				Rect rect = glyphRun.ComputeInkBoundingBox();
				if (!rect.IsEmpty)
				{
					rect.Offset((Vector)glyphRun.BaselineOrigin);
					this.DrawGeometry(Brushes.Black, null, new RectangleGeometry(rect));
				}
			}
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x0015E43C File Offset: 0x0015CA3C
		public override void PushClip(Geometry clipGeometry)
		{
			if (clipGeometry == null || (this._currentClip != null && this._currentClip.IsEmpty()))
			{
				clipGeometry = this._currentClip;
			}
			else
			{
				if (this._currentTransform != null && !this._currentTransform.IsIdentity)
				{
					clipGeometry = clipGeometry.GetTransformedCopy(this._currentTransform);
				}
				if (this._currentClip != null)
				{
					clipGeometry = Geometry.Combine(this._currentClip, clipGeometry, GeometryCombineMode.Intersect, null);
				}
			}
			this.PushModifierStack(new HitTestWithGeometryDrawingContextWalker.ClipModifierNode(this._currentClip));
			this._currentClip = clipGeometry;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x0015E4BE File Offset: 0x0015CABE
		public override void PushOpacityMask(Brush brush)
		{
			this.PushModifierStack(null);
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x0015E4BE File Offset: 0x0015CABE
		public override void PushOpacity(double opacity)
		{
			this.PushModifierStack(null);
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x0015E4C8 File Offset: 0x0015CAC8
		public override void PushTransform(Transform transform)
		{
			if (transform == null || transform.IsIdentity)
			{
				transform = this._currentTransform;
			}
			else if (this._currentTransform != null && !this._currentTransform.IsIdentity)
			{
				transform = new MatrixTransform(transform.Value * this._currentTransform.Value);
			}
			this.PushModifierStack(new HitTestWithGeometryDrawingContextWalker.TransformModifierNode(this._currentTransform));
			this._currentTransform = transform;
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x0015E4BE File Offset: 0x0015CABE
		public override void PushGuidelineSet(GuidelineSet guidelines)
		{
			this.PushModifierStack(null);
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x0015E4BE File Offset: 0x0015CABE
		internal override void PushGuidelineY1(double coordinate)
		{
			this.PushModifierStack(null);
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x0015E4BE File Offset: 0x0015CABE
		internal override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			this.PushModifierStack(null);
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x0015E534 File Offset: 0x0015CB34
		public override void Pop()
		{
			object obj = this._modifierStack.Pop();
			if (obj is HitTestWithGeometryDrawingContextWalker.TransformModifierNode)
			{
				this._currentTransform = ((HitTestWithGeometryDrawingContextWalker.TransformModifierNode)obj)._transform;
				return;
			}
			if (obj is HitTestWithGeometryDrawingContextWalker.ClipModifierNode)
			{
				this._currentClip = ((HitTestWithGeometryDrawingContextWalker.ClipModifierNode)obj)._clip;
			}
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x0015E580 File Offset: 0x0015CB80
		private void AccumulateIntersectionDetail(IntersectionDetail intersectionDetail)
		{
			if (this._intersectionDetail == IntersectionDetail.NotCalculated)
			{
				this._intersectionDetail = intersectionDetail;
			}
			else if (intersectionDetail == IntersectionDetail.FullyInside && this._intersectionDetail != IntersectionDetail.FullyInside)
			{
				this._intersectionDetail = IntersectionDetail.Intersects;
			}
			else if (intersectionDetail == IntersectionDetail.Empty && this._intersectionDetail != IntersectionDetail.Empty)
			{
				this._intersectionDetail = IntersectionDetail.Intersects;
			}
			else
			{
				this._intersectionDetail = intersectionDetail;
			}
			if (this._intersectionDetail == IntersectionDetail.FullyContains)
			{
				this._contains = true;
			}
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x0015E5E1 File Offset: 0x0015CBE1
		private void PushModifierStack(HitTestWithGeometryDrawingContextWalker.ModifierNode modifier)
		{
			if (this._modifierStack == null)
			{
				this._modifierStack = new Stack();
			}
			this._modifierStack.Push(modifier);
		}

		// Token: 0x04002888 RID: 10376
		private PathGeometry _geometry;

		// Token: 0x04002889 RID: 10377
		private Stack _modifierStack;

		// Token: 0x0400288A RID: 10378
		private Transform _currentTransform;

		// Token: 0x0400288B RID: 10379
		private Geometry _currentClip;

		// Token: 0x0400288C RID: 10380
		private IntersectionDetail _intersectionDetail;

		// Token: 0x02000665 RID: 1637
		private class ModifierNode
		{
		}

		// Token: 0x02000666 RID: 1638
		private class TransformModifierNode : HitTestWithGeometryDrawingContextWalker.ModifierNode
		{
			// Token: 0x060040F3 RID: 16627 RVA: 0x0016377C File Offset: 0x00161D7C
			public TransformModifierNode(Transform transform)
			{
				this._transform = transform;
			}

			// Token: 0x04002948 RID: 10568
			public Transform _transform;
		}

		// Token: 0x02000667 RID: 1639
		private class ClipModifierNode : HitTestWithGeometryDrawingContextWalker.ModifierNode
		{
			// Token: 0x060040F4 RID: 16628 RVA: 0x0016378B File Offset: 0x00161D8B
			public ClipModifierNode(Geometry clip)
			{
				this._clip = clip;
			}

			// Token: 0x04002949 RID: 10569
			public Geometry _clip;
		}
	}
}
