using System;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001CF RID: 463
	public abstract class HitTestParameters3D
	{
		// Token: 0x060016DF RID: 5855 RVA: 0x000C8149 File Offset: 0x000C6749
		internal HitTestParameters3D()
		{
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x000C8167 File Offset: 0x000C6767
		internal void PushVisualTransform(Transform3D transform)
		{
			if (transform != null && transform != Transform3D.Identity)
			{
				this._visualTransformStack.Push(transform.Value);
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x000C8185 File Offset: 0x000C6785
		internal void PushModelTransform(Transform3D transform)
		{
			if (transform != null && transform != Transform3D.Identity)
			{
				this._modelTransformStack.Push(transform.Value);
			}
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000C81A3 File Offset: 0x000C67A3
		internal void PopTransform(Transform3D transform)
		{
			if (transform != null && transform != Transform3D.Identity)
			{
				if (this._modelTransformStack.Count > 0)
				{
					this._modelTransformStack.Pop();
					return;
				}
				this._visualTransformStack.Pop();
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x000C81D7 File Offset: 0x000C67D7
		internal bool HasWorldTransformMatrix
		{
			get
			{
				return this._visualTransformStack.Count > 0 || this._modelTransformStack.Count > 0;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060016E4 RID: 5860 RVA: 0x000C81F8 File Offset: 0x000C67F8
		internal Matrix3D WorldTransformMatrix
		{
			get
			{
				if (this._modelTransformStack.IsEmpty)
				{
					return this._visualTransformStack.Top;
				}
				if (this._visualTransformStack.IsEmpty)
				{
					return this._modelTransformStack.Top;
				}
				return this._modelTransformStack.Top * this._visualTransformStack.Top;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x000C8252 File Offset: 0x000C6852
		internal bool HasModelTransformMatrix
		{
			get
			{
				return this._modelTransformStack.Count > 0;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x000C8262 File Offset: 0x000C6862
		internal Matrix3D ModelTransformMatrix
		{
			get
			{
				return this._modelTransformStack.Top;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x000C826F File Offset: 0x000C686F
		internal bool HasHitTestProjectionMatrix
		{
			get
			{
				return this._hitTestProjectionMatrix != null;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x000C827C File Offset: 0x000C687C
		// (set) Token: 0x060016E9 RID: 5865 RVA: 0x000C8289 File Offset: 0x000C6889
		internal Matrix3D HitTestProjectionMatrix
		{
			get
			{
				return this._hitTestProjectionMatrix.Value;
			}
			set
			{
				this._hitTestProjectionMatrix = new Matrix3D?(value);
			}
		}

		// Token: 0x04000E48 RID: 3656
		internal Visual3D CurrentVisual;

		// Token: 0x04000E49 RID: 3657
		internal Model3D CurrentModel;

		// Token: 0x04000E4A RID: 3658
		internal GeometryModel3D CurrentGeometry;

		// Token: 0x04000E4B RID: 3659
		private Matrix3D? _hitTestProjectionMatrix;

		// Token: 0x04000E4C RID: 3660
		private Matrix3DStack _visualTransformStack = new Matrix3DStack();

		// Token: 0x04000E4D RID: 3661
		private Matrix3DStack _modelTransformStack = new Matrix3DStack();
	}
}
