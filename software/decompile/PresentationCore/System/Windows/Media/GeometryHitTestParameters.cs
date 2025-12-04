using System;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200040A RID: 1034
	public class GeometryHitTestParameters : HitTestParameters
	{
		// Token: 0x06002BB0 RID: 11184 RVA: 0x0011C260 File Offset: 0x0011A860
		public GeometryHitTestParameters(Geometry geometry)
		{
			if (geometry == null)
			{
				throw new ArgumentNullException("geometry");
			}
			this._hitGeometryInternal = geometry.GetAsPathGeometry();
			if (this._hitGeometryInternal == geometry)
			{
				this._hitGeometryInternal = this._hitGeometryInternal.Clone();
			}
			Transform transform = this._hitGeometryInternal.Transform;
			MatrixTransform matrixTransform = new MatrixTransform();
			this._hitGeometryInternal.Transform = matrixTransform;
			this._origBounds = this._hitGeometryInternal.Bounds;
			if (transform != null && !transform.IsIdentity)
			{
				matrixTransform.Matrix = transform.Value;
			}
			this._bounds = this._hitGeometryInternal.Bounds;
			this._matrixStack = new MatrixStack();
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06002BB1 RID: 11185 RVA: 0x0011C309 File Offset: 0x0011A909
		public Geometry HitGeometry
		{
			get
			{
				if (this._hitGeometryCache == null)
				{
					this._hitGeometryCache = (Geometry)this._hitGeometryInternal.GetAsFrozen();
				}
				return this._hitGeometryCache;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x0011C32F File Offset: 0x0011A92F
		internal PathGeometry InternalHitGeometry
		{
			get
			{
				return this._hitGeometryInternal;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06002BB3 RID: 11187 RVA: 0x0011C337 File Offset: 0x0011A937
		internal Rect Bounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x0011C340 File Offset: 0x0011A940
		internal void PushMatrix(ref Matrix newMatrix)
		{
			MatrixTransform matrixTransform = (MatrixTransform)this._hitGeometryInternal.Transform;
			Matrix value = matrixTransform.Value;
			this._matrixStack.Push(ref value, false);
			MatrixUtil.MultiplyMatrix(ref value, ref newMatrix);
			matrixTransform.Matrix = value;
			this._bounds = Rect.Transform(this._origBounds, value);
			this.ClearHitGeometryCache();
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x0011C398 File Offset: 0x0011A998
		internal void PopMatrix()
		{
			Matrix matrix = this._matrixStack.Peek();
			((MatrixTransform)this._hitGeometryInternal.Transform).Matrix = matrix;
			this._bounds = Rect.Transform(this._origBounds, matrix);
			this._matrixStack.Pop();
			this.ClearHitGeometryCache();
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x0011C3EC File Offset: 0x0011A9EC
		internal void EmergencyRestoreOriginalTransform()
		{
			Matrix matrix = ((MatrixTransform)this._hitGeometryInternal.Transform).Matrix;
			while (!this._matrixStack.IsEmpty)
			{
				matrix = this._matrixStack.Peek();
				this._matrixStack.Pop();
			}
			((MatrixTransform)this._hitGeometryInternal.Transform).Matrix = matrix;
			this.ClearHitGeometryCache();
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x0011C451 File Offset: 0x0011AA51
		private void ClearHitGeometryCache()
		{
			this._hitGeometryCache = null;
		}

		// Token: 0x04001DED RID: 7661
		private PathGeometry _hitGeometryInternal;

		// Token: 0x04001DEE RID: 7662
		private Geometry _hitGeometryCache;

		// Token: 0x04001DEF RID: 7663
		private Rect _origBounds;

		// Token: 0x04001DF0 RID: 7664
		private Rect _bounds;

		// Token: 0x04001DF1 RID: 7665
		private MatrixStack _matrixStack;
	}
}
