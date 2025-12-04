using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020005DE RID: 1502
	public sealed class LineGeometry : Geometry
	{
		// Token: 0x06003C3A RID: 15418 RVA: 0x000ABB6E File Offset: 0x000AA16E
		public LineGeometry()
		{
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x001555FA File Offset: 0x00153BFA
		public LineGeometry(Point startPoint, Point endPoint)
		{
			this.StartPoint = startPoint;
			this.EndPoint = endPoint;
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x00155610 File Offset: 0x00153C10
		public LineGeometry(Point startPoint, Point endPoint, Transform transform) : this(startPoint, endPoint)
		{
			base.Transform = transform;
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06003C3D RID: 15421 RVA: 0x00155624 File Offset: 0x00153C24
		public override Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				Rect result = new Rect(this.StartPoint, this.EndPoint);
				Transform transform = base.Transform;
				if (transform != null && !transform.IsIdentity)
				{
					transform.TransformRect(ref result);
				}
				return result;
			}
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x00155668 File Offset: 0x00153C68
		internal override Rect GetBoundsInternal(Pen pen, Matrix worldMatrix, double tolerance, ToleranceType type)
		{
			Matrix geometryMatrix;
			Transform.GetTransformValue(base.Transform, out geometryMatrix);
			return LineGeometry.GetBoundsHelper(pen, worldMatrix, this.StartPoint, this.EndPoint, geometryMatrix, tolerance, type);
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x0015569C File Offset: 0x00153C9C
		internal unsafe static Rect GetBoundsHelper(Pen pen, Matrix worldMatrix, Point pt1, Point pt2, Matrix geometryMatrix, double tolerance, ToleranceType type)
		{
			if (pen == null && worldMatrix.IsIdentity && geometryMatrix.IsIdentity)
			{
				return new Rect(pt1, pt2);
			}
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(Point))];
			*ptr = pt1;
			ptr[1] = pt2;
			byte[] array;
			byte* pTypes;
			if ((array = LineGeometry.s_lineTypes) == null || array.Length == 0)
			{
				pTypes = null;
			}
			else
			{
				pTypes = &array[0];
			}
			return Geometry.GetBoundsHelper(pen, &worldMatrix, ptr, pTypes, 2U, 1U, &geometryMatrix, tolerance, type, false);
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x00155718 File Offset: 0x00153D18
		internal unsafe override bool ContainsInternal(Pen pen, Point hitPoint, double tolerance, ToleranceType type)
		{
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(Point))];
			*ptr = this.StartPoint;
			ptr[1] = this.EndPoint;
			byte[] typeList;
			byte* pTypes;
			if ((typeList = this.GetTypeList()) == null || typeList.Length == 0)
			{
				pTypes = null;
			}
			else
			{
				pTypes = &typeList[0];
			}
			return base.ContainsInternal(pen, hitPoint, tolerance, type, ptr, this.GetPointCount(), pTypes, this.GetSegmentCount());
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool IsEmpty()
		{
			return false;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool MayHaveCurves()
		{
			return false;
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x000D95FB File Offset: 0x000D7BFB
		public override double GetArea(double tolerance, ToleranceType type)
		{
			return 0.0;
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x00155786 File Offset: 0x00153D86
		private byte[] GetTypeList()
		{
			return LineGeometry.s_lineTypes;
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x0015578D File Offset: 0x00153D8D
		private uint GetPointCount()
		{
			return 2U;
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x00087B3A File Offset: 0x0008613A
		private uint GetSegmentCount()
		{
			return 1U;
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x0012073C File Offset: 0x0011ED3C
		internal override PathGeometry GetAsPathGeometry()
		{
			PathStreamGeometryContext pathStreamGeometryContext = new PathStreamGeometryContext(FillRule.EvenOdd, base.Transform);
			PathGeometry.ParsePathGeometryData(this.GetPathGeometryData(), pathStreamGeometryContext);
			return pathStreamGeometryContext.GetPathGeometry();
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x00155790 File Offset: 0x00153D90
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			Point point = this.StartPoint;
			Point point2 = this.EndPoint;
			Transform transform2 = base.Transform;
			if (transform2 != null && !transform2.IsIdentity)
			{
				Matrix value = transform2.Value;
				point *= value;
				point2 *= value;
			}
			if (transform != null && !transform.IsIdentity)
			{
				Matrix value2 = transform.Value;
				point *= value2;
				point2 *= value2;
			}
			return new PathFigureCollection
			{
				new PathFigure(point, new PathSegment[]
				{
					new LineSegment(point2, true)
				}, false)
			};
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x00155820 File Offset: 0x00153E20
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			if (this.IsObviouslyEmpty())
			{
				return Geometry.GetEmptyPathGeometryData();
			}
			Geometry.PathGeometryData result = default(Geometry.PathGeometryData);
			result.FillRule = FillRule.EvenOdd;
			result.Matrix = CompositionResourceManager.TransformToMilMatrix3x2D(base.Transform);
			ByteStreamGeometryContext byteStreamGeometryContext = new ByteStreamGeometryContext();
			byteStreamGeometryContext.BeginFigure(this.StartPoint, true, false);
			byteStreamGeometryContext.LineTo(this.EndPoint, true, false);
			byteStreamGeometryContext.Close();
			result.SerializedData = byteStreamGeometryContext.GetData();
			return result;
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x00155893 File Offset: 0x00153E93
		public new LineGeometry Clone()
		{
			return (LineGeometry)base.Clone();
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x001558A0 File Offset: 0x00153EA0
		public new LineGeometry CloneCurrentValue()
		{
			return (LineGeometry)base.CloneCurrentValue();
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x001558AD File Offset: 0x00153EAD
		private static void StartPointPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((LineGeometry)d).PropertyChanged(LineGeometry.StartPointProperty);
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x001558BF File Offset: 0x00153EBF
		private static void EndPointPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((LineGeometry)d).PropertyChanged(LineGeometry.EndPointProperty);
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06003C4E RID: 15438 RVA: 0x001558D1 File Offset: 0x00153ED1
		// (set) Token: 0x06003C4F RID: 15439 RVA: 0x001558E3 File Offset: 0x00153EE3
		public Point StartPoint
		{
			get
			{
				return (Point)base.GetValue(LineGeometry.StartPointProperty);
			}
			set
			{
				base.SetValueInternal(LineGeometry.StartPointProperty, value);
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06003C50 RID: 15440 RVA: 0x001558F6 File Offset: 0x00153EF6
		// (set) Token: 0x06003C51 RID: 15441 RVA: 0x00155908 File Offset: 0x00153F08
		public Point EndPoint
		{
			get
			{
				return (Point)base.GetValue(LineGeometry.EndPointProperty);
			}
			set
			{
				base.SetValueInternal(LineGeometry.EndPointProperty, value);
			}
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x0015591B File Offset: 0x00153F1B
		protected override Freezable CreateInstanceCore()
		{
			return new LineGeometry();
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x00155924 File Offset: 0x00153F24
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(LineGeometry.StartPointProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(LineGeometry.EndPointProperty, channel);
				DUCE.MILCMD_LINEGEOMETRY milcmd_LINEGEOMETRY;
				milcmd_LINEGEOMETRY.Type = MILCMD.MilCmdLineGeometry;
				milcmd_LINEGEOMETRY.Handle = this._duceResource.GetHandle(channel);
				milcmd_LINEGEOMETRY.hTransform = hTransform;
				if (animationResourceHandle.IsNull)
				{
					milcmd_LINEGEOMETRY.StartPoint = this.StartPoint;
				}
				milcmd_LINEGEOMETRY.hStartPointAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_LINEGEOMETRY.EndPoint = this.EndPoint;
				}
				milcmd_LINEGEOMETRY.hEndPointAnimations = animationResourceHandle2;
				channel.SendCommand((byte*)(&milcmd_LINEGEOMETRY), sizeof(DUCE.MILCMD_LINEGEOMETRY));
			}
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x001559F8 File Offset: 0x00153FF8
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_LINEGEOMETRY))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x00155A44 File Offset: 0x00154044
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x00155A77 File Offset: 0x00154077
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x00155A85 File Offset: 0x00154085
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x00155A92 File Offset: 0x00154092
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x00155AA0 File Offset: 0x001540A0
		static LineGeometry()
		{
			Type typeFromHandle = typeof(LineGeometry);
			LineGeometry.StartPointProperty = Animatable.RegisterProperty("StartPoint", typeof(Point), typeFromHandle, default(Point), new PropertyChangedCallback(LineGeometry.StartPointPropertyChanged), null, true, null);
			LineGeometry.EndPointProperty = Animatable.RegisterProperty("EndPoint", typeof(Point), typeFromHandle, default(Point), new PropertyChangedCallback(LineGeometry.EndPointPropertyChanged), null, true, null);
		}

		// Token: 0x040026FC RID: 9980
		private static byte[] s_lineTypes = new byte[]
		{
			1
		};

		// Token: 0x040026FD RID: 9981
		private const uint c_segmentCount = 1U;

		// Token: 0x040026FE RID: 9982
		private const uint c_pointCount = 2U;

		// Token: 0x040026FF RID: 9983
		public static readonly DependencyProperty StartPointProperty;

		// Token: 0x04002700 RID: 9984
		public static readonly DependencyProperty EndPointProperty;

		// Token: 0x04002701 RID: 9985
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002702 RID: 9986
		internal static Point s_StartPoint = default(Point);

		// Token: 0x04002703 RID: 9987
		internal static Point s_EndPoint = default(Point);
	}
}
