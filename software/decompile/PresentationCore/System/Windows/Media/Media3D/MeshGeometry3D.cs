using System;
using System.Diagnostics;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.Media3D;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C2 RID: 450
	public sealed class MeshGeometry3D : Geometry3D
	{
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x000C049D File Offset: 0x000BEA9D
		public override Rect3D Bounds
		{
			get
			{
				base.ReadPreamble();
				if (this._cachedBounds.IsEmpty)
				{
					this.UpdateCachedBounds();
				}
				return this._cachedBounds;
			}
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x000C04BE File Offset: 0x000BEABE
		protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			if ((e.IsAValueChange || e.IsASubPropertyChange) && e.Property == MeshGeometry3D.PositionsProperty)
			{
				this.SetCachedBoundsDirty();
			}
			base.OnPropertyChanged(e);
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x000C04F0 File Offset: 0x000BEAF0
		internal Rect GetTextureCoordinateBounds()
		{
			PointCollection textureCoordinates = this.TextureCoordinates;
			int num = (textureCoordinates == null) ? 0 : textureCoordinates.Count;
			if (num > 0)
			{
				Point point = textureCoordinates[0];
				Point point2 = textureCoordinates[0];
				for (int i = 1; i < num; i++)
				{
					Point point3 = textureCoordinates.Internal_GetItem(i);
					double x = point3.X;
					if (point.X > x)
					{
						point.X = x;
					}
					else if (point2.X < x)
					{
						point2.X = x;
					}
					double y = point3.Y;
					if (point.Y > y)
					{
						point.Y = y;
					}
					else if (point2.Y < y)
					{
						point2.Y = y;
					}
				}
				return new Rect(point, point2);
			}
			return Rect.Empty;
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x000C05B8 File Offset: 0x000BEBB8
		internal override void RayHitTestCore(RayHitTestParameters rayParams, FaceType hitTestableFaces)
		{
			Point3DCollection positions = this.Positions;
			if (positions == null)
			{
				return;
			}
			Point3D point3D;
			Vector3D vector3D;
			rayParams.GetLocalLine(out point3D, out vector3D);
			Int32Collection triangleIndices = this.TriangleIndices;
			FaceType type;
			if (rayParams.IsRay)
			{
				type = hitTestableFaces;
			}
			else
			{
				type = (FaceType.Front | FaceType.Back);
			}
			if (triangleIndices == null || triangleIndices.Count == 0)
			{
				FrugalStructList<Point3D> collection = positions._collection;
				for (int i = collection.Count - collection.Count % 3 - 1; i >= 2; i -= 3)
				{
					int num = i - 2;
					int num2 = i - 1;
					int num3 = i;
					Point3D point3D2 = collection[num];
					Point3D point3D3 = collection[num2];
					Point3D point3D4 = collection[num3];
					Point point;
					double hitTime;
					if (LineUtil.ComputeLineTriangleIntersection(type, ref point3D, ref vector3D, ref point3D2, ref point3D3, ref point3D4, out point, out hitTime))
					{
						if (rayParams.IsRay)
						{
							this.ValidateRayHit(rayParams, ref point3D, ref vector3D, hitTime, num, num2, num3, ref point);
						}
						else
						{
							this.ValidateLineHit(rayParams, hitTestableFaces, num, num2, num3, ref point3D2, ref point3D3, ref point3D4, ref point);
						}
					}
				}
				return;
			}
			FrugalStructList<Point3D> collection2 = positions._collection;
			FrugalStructList<int> collection3 = triangleIndices._collection;
			int count = collection3.Count;
			int count2 = collection2.Count;
			for (int j = 2; j < count; j += 3)
			{
				int num4 = collection3[j - 2];
				int num5 = collection3[j - 1];
				int num6 = collection3[j];
				if (0 > num4 || num4 >= count2 || 0 > num5 || num5 >= count2 || 0 > num6 || num6 >= count2)
				{
					break;
				}
				Point3D point3D5 = collection2[num4];
				Point3D point3D6 = collection2[num5];
				Point3D point3D7 = collection2[num6];
				Point point2;
				double hitTime2;
				if (LineUtil.ComputeLineTriangleIntersection(type, ref point3D, ref vector3D, ref point3D5, ref point3D6, ref point3D7, out point2, out hitTime2))
				{
					if (rayParams.IsRay)
					{
						this.ValidateRayHit(rayParams, ref point3D, ref vector3D, hitTime2, num4, num5, num6, ref point2);
					}
					else
					{
						this.ValidateLineHit(rayParams, hitTestableFaces, num4, num5, num6, ref point3D5, ref point3D6, ref point3D7, ref point2);
					}
				}
			}
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x000C07A8 File Offset: 0x000BEDA8
		private void ValidateRayHit(RayHitTestParameters rayParams, ref Point3D origin, ref Vector3D direction, double hitTime, int i0, int i1, int i2, ref Point barycentric)
		{
			if (hitTime > 0.0)
			{
				Matrix3D matrix3D = rayParams.HasWorldTransformMatrix ? rayParams.WorldTransformMatrix : Matrix3D.Identity;
				Point3D point3D = origin + hitTime * direction;
				Point3D point = point3D;
				matrix3D.MultiplyPoint(ref point);
				if (rayParams.HasHitTestProjectionMatrix)
				{
					Matrix3D hitTestProjectionMatrix = rayParams.HitTestProjectionMatrix;
					double num = point.X * hitTestProjectionMatrix.M13 + point.Y * hitTestProjectionMatrix.M23 + point.Z * hitTestProjectionMatrix.M33 + hitTestProjectionMatrix.OffsetZ;
					double num2 = point.X * hitTestProjectionMatrix.M14 + point.Y * hitTestProjectionMatrix.M24 + point.Z * hitTestProjectionMatrix.M34 + hitTestProjectionMatrix.M44;
					if (num / num2 > 1.0)
					{
						return;
					}
				}
				double length = (point - rayParams.Origin).Length;
				if (rayParams.HasModelTransformMatrix)
				{
					rayParams.ModelTransformMatrix.MultiplyPoint(ref point3D);
				}
				rayParams.ReportResult(this, point3D, length, i0, i1, i2, barycentric);
			}
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x000C08D8 File Offset: 0x000BEED8
		private void ValidateLineHit(RayHitTestParameters rayParams, FaceType facesToHit, int i0, int i1, int i2, ref Point3D v0, ref Point3D v1, ref Point3D v2, ref Point barycentric)
		{
			Matrix3D matrix3D = rayParams.HasWorldTransformMatrix ? rayParams.WorldTransformMatrix : Matrix3D.Identity;
			Point3D point3D = M3DUtil.Interpolate(ref v0, ref v1, ref v2, ref barycentric);
			Point3D point = point3D;
			matrix3D.MultiplyPoint(ref point);
			Vector3D vector = point - rayParams.Origin;
			if (Vector3D.DotProduct(rayParams.Direction, vector) > 0.0)
			{
				if (rayParams.HasHitTestProjectionMatrix)
				{
					Matrix3D hitTestProjectionMatrix = rayParams.HitTestProjectionMatrix;
					double num = point.X * hitTestProjectionMatrix.M13 + point.Y * hitTestProjectionMatrix.M23 + point.Z * hitTestProjectionMatrix.M33 + hitTestProjectionMatrix.OffsetZ;
					double num2 = point.X * hitTestProjectionMatrix.M14 + point.Y * hitTestProjectionMatrix.M24 + point.Z * hitTestProjectionMatrix.M34 + hitTestProjectionMatrix.M44;
					if (num / num2 > 1.0)
					{
						return;
					}
				}
				Point3D point2 = v0;
				Point3D point3 = v1;
				Point3D point4 = v2;
				matrix3D.MultiplyPoint(ref point2);
				matrix3D.MultiplyPoint(ref point3);
				matrix3D.MultiplyPoint(ref point4);
				double num3 = -Vector3D.DotProduct(Vector3D.CrossProduct(point3 - point2, point4 - point2), vector);
				double determinant = matrix3D.Determinant;
				bool flag = num3 > 0.0 == determinant >= 0.0;
				if (((facesToHit & FaceType.Front) == FaceType.Front && flag) || ((facesToHit & FaceType.Back) == FaceType.Back && !flag))
				{
					double length = vector.Length;
					if (rayParams.HasModelTransformMatrix)
					{
						rayParams.ModelTransformMatrix.MultiplyPoint(ref point3D);
					}
					rayParams.ReportResult(this, point3D, length, i0, i1, i2, barycentric);
				}
			}
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x000C0A96 File Offset: 0x000BF096
		private void UpdateCachedBounds()
		{
			this._cachedBounds = M3DUtil.ComputeAxisAlignedBoundingBox(this.Positions);
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x000C0AA9 File Offset: 0x000BF0A9
		private void SetCachedBoundsDirty()
		{
			this._cachedBounds = Rect3D.Empty;
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000C0AB8 File Offset: 0x000BF0B8
		[Conditional("DEBUG")]
		private void Debug_VerifyCachedBounds()
		{
			Rect3D rect3D = M3DUtil.ComputeAxisAlignedBoundingBox(this.Positions);
			if (this._cachedBounds.X < rect3D.X || this._cachedBounds.X > rect3D.X || this._cachedBounds.Y < rect3D.Y || this._cachedBounds.Y > rect3D.Y || this._cachedBounds.Z < rect3D.Z || this._cachedBounds.Z > rect3D.Z || this._cachedBounds.SizeX < rect3D.SizeX || this._cachedBounds.SizeX > rect3D.SizeX || this._cachedBounds.SizeY < rect3D.SizeY || this._cachedBounds.SizeY > rect3D.SizeY || this._cachedBounds.SizeZ < rect3D.SizeZ || this._cachedBounds.SizeZ > rect3D.SizeZ)
			{
				this._cachedBounds == Rect3D.Empty;
			}
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x000C0BEF File Offset: 0x000BF1EF
		public new MeshGeometry3D Clone()
		{
			return (MeshGeometry3D)base.Clone();
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x000C0BFC File Offset: 0x000BF1FC
		public new MeshGeometry3D CloneCurrentValue()
		{
			return (MeshGeometry3D)base.CloneCurrentValue();
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x000C0C09 File Offset: 0x000BF209
		private static void PositionsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MeshGeometry3D)d).PropertyChanged(MeshGeometry3D.PositionsProperty);
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x000C0C1B File Offset: 0x000BF21B
		private static void NormalsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MeshGeometry3D)d).PropertyChanged(MeshGeometry3D.NormalsProperty);
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x000C0C2D File Offset: 0x000BF22D
		private static void TextureCoordinatesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MeshGeometry3D)d).PropertyChanged(MeshGeometry3D.TextureCoordinatesProperty);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000C0C3F File Offset: 0x000BF23F
		private static void TriangleIndicesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MeshGeometry3D)d).PropertyChanged(MeshGeometry3D.TriangleIndicesProperty);
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x000C0C51 File Offset: 0x000BF251
		// (set) Token: 0x060014FD RID: 5373 RVA: 0x000C0C63 File Offset: 0x000BF263
		public Point3DCollection Positions
		{
			get
			{
				return (Point3DCollection)base.GetValue(MeshGeometry3D.PositionsProperty);
			}
			set
			{
				base.SetValueInternal(MeshGeometry3D.PositionsProperty, value);
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x000C0C71 File Offset: 0x000BF271
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x000C0C83 File Offset: 0x000BF283
		public Vector3DCollection Normals
		{
			get
			{
				return (Vector3DCollection)base.GetValue(MeshGeometry3D.NormalsProperty);
			}
			set
			{
				base.SetValueInternal(MeshGeometry3D.NormalsProperty, value);
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x000C0C91 File Offset: 0x000BF291
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x000C0CA3 File Offset: 0x000BF2A3
		public PointCollection TextureCoordinates
		{
			get
			{
				return (PointCollection)base.GetValue(MeshGeometry3D.TextureCoordinatesProperty);
			}
			set
			{
				base.SetValueInternal(MeshGeometry3D.TextureCoordinatesProperty, value);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x000C0CB1 File Offset: 0x000BF2B1
		// (set) Token: 0x06001503 RID: 5379 RVA: 0x000C0CC3 File Offset: 0x000BF2C3
		public Int32Collection TriangleIndices
		{
			get
			{
				return (Int32Collection)base.GetValue(MeshGeometry3D.TriangleIndicesProperty);
			}
			set
			{
				base.SetValueInternal(MeshGeometry3D.TriangleIndicesProperty, value);
			}
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000C0CD1 File Offset: 0x000BF2D1
		protected override Freezable CreateInstanceCore()
		{
			return new MeshGeometry3D();
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x000C0CD8 File Offset: 0x000BF2D8
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Point3DCollection positions = this.Positions;
				Vector3DCollection normals = this.Normals;
				PointCollection textureCoordinates = this.TextureCoordinates;
				Int32Collection triangleIndices = this.TriangleIndices;
				int num = (positions == null) ? 0 : positions.Count;
				int num2 = (normals == null) ? 0 : normals.Count;
				int num3 = (textureCoordinates == null) ? 0 : textureCoordinates.Count;
				int num4 = (triangleIndices == null) ? 0 : triangleIndices.Count;
				DUCE.MILCMD_MESHGEOMETRY3D milcmd_MESHGEOMETRY3D;
				milcmd_MESHGEOMETRY3D.Type = MILCMD.MilCmdMeshGeometry3D;
				milcmd_MESHGEOMETRY3D.Handle = this._duceResource.GetHandle(channel);
				milcmd_MESHGEOMETRY3D.PositionsSize = (uint)(sizeof(MilPoint3F) * num);
				milcmd_MESHGEOMETRY3D.NormalsSize = (uint)(sizeof(MilPoint3F) * num2);
				milcmd_MESHGEOMETRY3D.TextureCoordinatesSize = (uint)(sizeof(Point) * num3);
				milcmd_MESHGEOMETRY3D.TriangleIndicesSize = (uint)(4 * num4);
				channel.BeginCommand((byte*)(&milcmd_MESHGEOMETRY3D), sizeof(DUCE.MILCMD_MESHGEOMETRY3D), (int)(milcmd_MESHGEOMETRY3D.PositionsSize + milcmd_MESHGEOMETRY3D.NormalsSize + milcmd_MESHGEOMETRY3D.TextureCoordinatesSize + milcmd_MESHGEOMETRY3D.TriangleIndicesSize));
				for (int i = 0; i < num; i++)
				{
					MilPoint3F milPoint3F = CompositionResourceManager.Point3DToMilPoint3F(positions.Internal_GetItem(i));
					channel.AppendCommandData((byte*)(&milPoint3F), sizeof(MilPoint3F));
				}
				for (int j = 0; j < num2; j++)
				{
					MilPoint3F milPoint3F2 = CompositionResourceManager.Vector3DToMilPoint3F(normals.Internal_GetItem(j));
					channel.AppendCommandData((byte*)(&milPoint3F2), sizeof(MilPoint3F));
				}
				for (int k = 0; k < num3; k++)
				{
					Point point = textureCoordinates.Internal_GetItem(k);
					channel.AppendCommandData((byte*)(&point), sizeof(Point));
				}
				for (int l = 0; l < num4; l++)
				{
					int num5 = triangleIndices.Internal_GetItem(l);
					channel.AppendCommandData((byte*)(&num5), 4);
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000C0E8D File Offset: 0x000BF48D
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MESHGEOMETRY3D))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000C0EBB File Offset: 0x000BF4BB
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x000C0ED2 File Offset: 0x000BF4D2
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x000C0EE0 File Offset: 0x000BF4E0
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x000C0EED File Offset: 0x000BF4ED
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x000C0EFB File Offset: 0x000BF4FB
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x000C0F00 File Offset: 0x000BF500
		static MeshGeometry3D()
		{
			Type typeFromHandle = typeof(MeshGeometry3D);
			MeshGeometry3D.PositionsProperty = Animatable.RegisterProperty("Positions", typeof(Point3DCollection), typeFromHandle, new FreezableDefaultValueFactory(Point3DCollection.Empty), new PropertyChangedCallback(MeshGeometry3D.PositionsPropertyChanged), null, false, null);
			MeshGeometry3D.NormalsProperty = Animatable.RegisterProperty("Normals", typeof(Vector3DCollection), typeFromHandle, new FreezableDefaultValueFactory(Vector3DCollection.Empty), new PropertyChangedCallback(MeshGeometry3D.NormalsPropertyChanged), null, false, null);
			MeshGeometry3D.TextureCoordinatesProperty = Animatable.RegisterProperty("TextureCoordinates", typeof(PointCollection), typeFromHandle, new FreezableDefaultValueFactory(PointCollection.Empty), new PropertyChangedCallback(MeshGeometry3D.TextureCoordinatesPropertyChanged), null, false, null);
			MeshGeometry3D.TriangleIndicesProperty = Animatable.RegisterProperty("TriangleIndices", typeof(Int32Collection), typeFromHandle, new FreezableDefaultValueFactory(Int32Collection.Empty), new PropertyChangedCallback(MeshGeometry3D.TriangleIndicesPropertyChanged), null, false, null);
		}

		// Token: 0x04000E06 RID: 3590
		private Rect3D _cachedBounds = Rect3D.Empty;

		// Token: 0x04000E07 RID: 3591
		public static readonly DependencyProperty PositionsProperty;

		// Token: 0x04000E08 RID: 3592
		public static readonly DependencyProperty NormalsProperty;

		// Token: 0x04000E09 RID: 3593
		public static readonly DependencyProperty TextureCoordinatesProperty;

		// Token: 0x04000E0A RID: 3594
		public static readonly DependencyProperty TriangleIndicesProperty;

		// Token: 0x04000E0B RID: 3595
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04000E0C RID: 3596
		internal static Point3DCollection s_Positions = Point3DCollection.Empty;

		// Token: 0x04000E0D RID: 3597
		internal static Vector3DCollection s_Normals = Vector3DCollection.Empty;

		// Token: 0x04000E0E RID: 3598
		internal static PointCollection s_TextureCoordinates = PointCollection.Empty;

		// Token: 0x04000E0F RID: 3599
		internal static Int32Collection s_TriangleIndices = Int32Collection.Empty;
	}
}
