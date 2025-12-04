using System;
using System.Windows;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace MS.Internal.Media3D
{
	// Token: 0x020001D6 RID: 470
	internal class GeneralTransform3DTo2DTo3D : GeneralTransform3D
	{
		// Token: 0x0600174B RID: 5963 RVA: 0x000C8297 File Offset: 0x000C6897
		internal GeneralTransform3DTo2DTo3D()
		{
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x000C8C06 File Offset: 0x000C7206
		internal GeneralTransform3DTo2DTo3D(GeneralTransform3DTo2D transform3DTo2D, GeneralTransform2DTo3D transform2DTo3D)
		{
			this._transform3DTo2D = (GeneralTransform3DTo2D)transform3DTo2D.GetAsFrozen();
			this._transform2DTo3D = (GeneralTransform2DTo3D)transform2DTo3D.GetAsFrozen();
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x000C8C30 File Offset: 0x000C7230
		public override bool TryTransform(Point3D inPoint, out Point3D result)
		{
			Point inPoint2 = default(Point);
			result = default(Point3D);
			return this._transform3DTo2D != null && this._transform3DTo2D.TryTransform(inPoint, out inPoint2) && this._transform2DTo3D != null && this._transform2DTo3D.TryTransform(inPoint2, out result);
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x000884F9 File Offset: 0x00086AF9
		public override GeneralTransform3D Inverse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal override Transform3D AffineTransform
		{
			[FriendAccessAllowed]
			get
			{
				return null;
			}
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x00088FFD File Offset: 0x000875FD
		public override Rect3D TransformBounds(Rect3D rect)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x000C8C80 File Offset: 0x000C7280
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransform3DTo2DTo3D();
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000C8C88 File Offset: 0x000C7288
		protected override void CloneCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2DTo3D transform = (GeneralTransform3DTo2DTo3D)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000C8CAC File Offset: 0x000C72AC
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2DTo3D transform = (GeneralTransform3DTo2DTo3D)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000C8CD0 File Offset: 0x000C72D0
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2DTo3D transform = (GeneralTransform3DTo2DTo3D)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000C8CF4 File Offset: 0x000C72F4
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			GeneralTransform3DTo2DTo3D transform = (GeneralTransform3DTo2DTo3D)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(transform);
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x000C8D16 File Offset: 0x000C7316
		private void CopyCommon(GeneralTransform3DTo2DTo3D transform)
		{
			this._transform3DTo2D = transform._transform3DTo2D;
			this._transform2DTo3D = transform._transform2DTo3D;
		}

		// Token: 0x04000E56 RID: 3670
		private GeneralTransform3DTo2D _transform3DTo2D;

		// Token: 0x04000E57 RID: 3671
		private GeneralTransform2DTo3D _transform2DTo3D;
	}
}
