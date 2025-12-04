using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000127 RID: 295
	[TypeConverter(typeof(GeometryConverter))]
	[ValueSerializer(typeof(GeometryValueSerializer))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class Geometry : Animatable, DUCE.IResource, IFormattable
	{
		// Token: 0x06000F57 RID: 3927 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Geometry()
		{
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x000AD725 File Offset: 0x000ABD25
		public static Geometry Empty
		{
			get
			{
				return Geometry.s_empty;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x000AD72C File Offset: 0x000ABD2C
		public virtual Rect Bounds
		{
			get
			{
				return PathGeometry.GetPathBounds(this.GetPathGeometryData(), null, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute, false);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x000AD746 File Offset: 0x000ABD46
		public static double StandardFlatteningTolerance
		{
			get
			{
				return 0.25;
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000AD754 File Offset: 0x000ABD54
		public virtual Rect GetRenderBounds(Pen pen, double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			Matrix identity = Matrix.Identity;
			return this.GetBoundsInternal(pen, identity, tolerance, type);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x000AD778 File Offset: 0x000ABD78
		public Rect GetRenderBounds(Pen pen)
		{
			base.ReadPreamble();
			Matrix identity = Matrix.Identity;
			return this.GetBoundsInternal(pen, identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool AreClose(Geometry geometry)
		{
			return false;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x000AD79F File Offset: 0x000ABD9F
		internal virtual Rect GetBoundsInternal(Pen pen, Matrix matrix, double tolerance, ToleranceType type)
		{
			if (this.IsObviouslyEmpty())
			{
				return Rect.Empty;
			}
			return PathGeometry.GetPathBounds(this.GetPathGeometryData(), pen, matrix, tolerance, type, true);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x000AD7C0 File Offset: 0x000ABDC0
		internal Rect GetBoundsInternal(Pen pen, Matrix matrix)
		{
			return this.GetBoundsInternal(pen, matrix, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x000AD7D0 File Offset: 0x000ABDD0
		internal unsafe static Rect GetBoundsHelper(Pen pen, Matrix* pWorldMatrix, Point* pPoints, byte* pTypes, uint pointCount, uint segmentCount, Matrix* pGeometryMatrix, double tolerance, ToleranceType type, bool fSkipHollows)
		{
			double[] array = null;
			bool flag = Pen.ContributesToBounds(pen);
			MIL_PEN_DATA mil_PEN_DATA;
			if (flag)
			{
				pen.GetBasicPenData(&mil_PEN_DATA, out array);
			}
			MilMatrix3x2D milMatrix3x2D;
			if (pGeometryMatrix != null)
			{
				milMatrix3x2D = CompositionResourceManager.MatrixToMilMatrix3x2D(ref *pGeometryMatrix);
			}
			MilMatrix3x2D milMatrix3x2D2 = CompositionResourceManager.MatrixToMilMatrix3x2D(ref *pWorldMatrix);
			double[] array2;
			double* ptr;
			if ((array2 = array) == null || array2.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array2[0];
			}
			Rect empty;
			int num = MilCoreApi.MilUtility_PolygonBounds(&milMatrix3x2D2, flag ? (&mil_PEN_DATA) : null, (array == null) ? null : ptr, pPoints, pTypes, pointCount, segmentCount, (pGeometryMatrix == null) ? null : (&milMatrix3x2D), tolerance, type == ToleranceType.Relative, fSkipHollows, &empty);
			if (num == -2003304438)
			{
				empty = Rect.Empty;
			}
			else
			{
				HRESULT.Check(num);
			}
			array2 = null;
			return empty;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void TransformPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x000AD884 File Offset: 0x000ABE84
		internal Geometry GetTransformedCopy(Transform transform)
		{
			Geometry geometry = this.Clone();
			Transform transform2 = this.Transform;
			if (transform != null && !transform.IsIdentity)
			{
				if (transform2 == null || transform2.IsIdentity)
				{
					geometry.Transform = transform;
				}
				else
				{
					geometry.Transform = new MatrixTransform(transform2.Value * transform.Value);
				}
			}
			return geometry;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x000AD8DC File Offset: 0x000ABEDC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTransform()
		{
			Transform transform = this.Transform;
			return transform != null && !transform.IsIdentity;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x000AD900 File Offset: 0x000ABF00
		public unsafe virtual double GetArea(double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			if (this.IsObviouslyEmpty())
			{
				return 0.0;
			}
			Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
			if (pathGeometryData.IsEmpty())
			{
				return 0.0;
			}
			byte[] array;
			byte* pPathData;
			if ((array = pathGeometryData.SerializedData) == null || array.Length == 0)
			{
				pPathData = null;
			}
			else
			{
				pPathData = &array[0];
			}
			double result;
			int num = MilCoreApi.MilUtility_GeometryGetArea(pathGeometryData.FillRule, pPathData, pathGeometryData.Size, &pathGeometryData.Matrix, tolerance, type == ToleranceType.Relative, &result);
			if (num == -2003304438)
			{
				result = 0.0;
			}
			else
			{
				HRESULT.Check(num);
			}
			array = null;
			return result;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000AD9A0 File Offset: 0x000ABFA0
		public double GetArea()
		{
			return this.GetArea(Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F66 RID: 3942
		public abstract bool IsEmpty();

		// Token: 0x06000F67 RID: 3943
		public abstract bool MayHaveCurves();

		// Token: 0x06000F68 RID: 3944 RVA: 0x000AD9AE File Offset: 0x000ABFAE
		public bool FillContains(Point hitPoint, double tolerance, ToleranceType type)
		{
			return this.ContainsInternal(null, hitPoint, tolerance, type);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x000AD9BA File Offset: 0x000ABFBA
		public bool FillContains(Point hitPoint)
		{
			return this.ContainsInternal(null, hitPoint, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x000AD9CA File Offset: 0x000ABFCA
		public bool StrokeContains(Pen pen, Point hitPoint, double tolerance, ToleranceType type)
		{
			return pen != null && this.ContainsInternal(pen, hitPoint, tolerance, type);
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x000AD9DC File Offset: 0x000ABFDC
		internal unsafe virtual bool ContainsInternal(Pen pen, Point hitPoint, double tolerance, ToleranceType type)
		{
			if (this.IsObviouslyEmpty())
			{
				return false;
			}
			Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
			if (pathGeometryData.IsEmpty())
			{
				return false;
			}
			bool result = false;
			double[] array = null;
			MIL_PEN_DATA mil_PEN_DATA;
			if (pen != null)
			{
				pen.GetBasicPenData(&mil_PEN_DATA, out array);
			}
			byte[] array2;
			byte* pPathData;
			if ((array2 = pathGeometryData.SerializedData) == null || array2.Length == 0)
			{
				pPathData = null;
			}
			else
			{
				pPathData = &array2[0];
			}
			double[] array3;
			double* pDashArray;
			if ((array3 = array) == null || array3.Length == 0)
			{
				pDashArray = null;
			}
			else
			{
				pDashArray = &array3[0];
			}
			int num = MilCoreApi.MilUtility_PathGeometryHitTest(&pathGeometryData.Matrix, (pen == null) ? null : (&mil_PEN_DATA), pDashArray, pathGeometryData.FillRule, pPathData, pathGeometryData.Size, tolerance, type == ToleranceType.Relative, &hitPoint, out result);
			if (num == -2003304438)
			{
				result = false;
			}
			else
			{
				HRESULT.Check(num);
			}
			array3 = null;
			array2 = null;
			return result;
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000ADAA8 File Offset: 0x000AC0A8
		internal unsafe bool ContainsInternal(Pen pen, Point hitPoint, double tolerance, ToleranceType type, Point* pPoints, uint pointCount, byte* pTypes, uint typeCount)
		{
			bool result = false;
			MilMatrix3x2D milMatrix3x2D = CompositionResourceManager.TransformToMilMatrix3x2D(this.Transform);
			double[] array = null;
			MIL_PEN_DATA mil_PEN_DATA;
			if (pen != null)
			{
				pen.GetBasicPenData(&mil_PEN_DATA, out array);
			}
			double[] array2;
			double* pDashArray;
			if ((array2 = array) == null || array2.Length == 0)
			{
				pDashArray = null;
			}
			else
			{
				pDashArray = &array2[0];
			}
			int num = MilCoreApi.MilUtility_PolygonHitTest(&milMatrix3x2D, (pen == null) ? null : (&mil_PEN_DATA), pDashArray, pPoints, pTypes, pointCount, typeCount, tolerance, type == ToleranceType.Relative, &hitPoint, out result);
			if (num == -2003304438)
			{
				result = false;
			}
			else
			{
				HRESULT.Check(num);
			}
			array2 = null;
			return result;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x000ADB31 File Offset: 0x000AC131
		public bool StrokeContains(Pen pen, Point hitPoint)
		{
			return this.StrokeContains(pen, hitPoint, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x000ADB41 File Offset: 0x000AC141
		public bool FillContains(Geometry geometry, double tolerance, ToleranceType type)
		{
			return this.FillContainsWithDetail(geometry, tolerance, type) == IntersectionDetail.FullyContains;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x000ADB4F File Offset: 0x000AC14F
		public bool FillContains(Geometry geometry)
		{
			return this.FillContains(geometry, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x000ADB5E File Offset: 0x000AC15E
		public virtual IntersectionDetail FillContainsWithDetail(Geometry geometry, double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			if (this.IsObviouslyEmpty() || geometry == null || geometry.IsObviouslyEmpty())
			{
				return IntersectionDetail.Empty;
			}
			return PathGeometry.HitTestWithPathGeometry(this, geometry, tolerance, type);
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x000ADB84 File Offset: 0x000AC184
		public IntersectionDetail FillContainsWithDetail(Geometry geometry)
		{
			return this.FillContainsWithDetail(geometry, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x000ADB93 File Offset: 0x000AC193
		public IntersectionDetail StrokeContainsWithDetail(Pen pen, Geometry geometry, double tolerance, ToleranceType type)
		{
			if (this.IsObviouslyEmpty() || geometry == null || geometry.IsObviouslyEmpty() || pen == null)
			{
				return IntersectionDetail.Empty;
			}
			return PathGeometry.HitTestWithPathGeometry(this.GetWidenedPathGeometry(pen), geometry, tolerance, type);
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x000ADBBD File Offset: 0x000AC1BD
		public IntersectionDetail StrokeContainsWithDetail(Pen pen, Geometry geometry)
		{
			return this.StrokeContainsWithDetail(pen, geometry, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000ADBD0 File Offset: 0x000AC1D0
		public unsafe virtual PathGeometry GetFlattenedPathGeometry(double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			if (this.IsObviouslyEmpty())
			{
				return new PathGeometry();
			}
			Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
			if (pathGeometryData.IsEmpty())
			{
				return new PathGeometry();
			}
			byte[] array;
			byte* pPathData;
			if ((array = pathGeometryData.SerializedData) == null || array.Length == 0)
			{
				pPathData = null;
			}
			else
			{
				pPathData = &array[0];
			}
			FillRule fillRule = FillRule.Nonzero;
			PathGeometry.FigureList figureList = new PathGeometry.FigureList();
			int num = UnsafeNativeMethods.MilCoreApi.MilUtility_PathGeometryFlatten(&pathGeometryData.Matrix, pathGeometryData.FillRule, pPathData, pathGeometryData.Size, tolerance, type == ToleranceType.Relative, new PathGeometry.AddFigureToListDelegate(figureList.AddFigureToList), out fillRule);
			PathGeometry result;
			if (num == -2003304438)
			{
				result = new PathGeometry();
			}
			else
			{
				HRESULT.Check(num);
				result = new PathGeometry(figureList.Figures, fillRule, null);
			}
			array = null;
			return result;
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000ADC8C File Offset: 0x000AC28C
		public PathGeometry GetFlattenedPathGeometry()
		{
			return this.GetFlattenedPathGeometry(Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000ADC9C File Offset: 0x000AC29C
		public unsafe virtual PathGeometry GetWidenedPathGeometry(Pen pen, double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			if (pen == null)
			{
				throw new ArgumentNullException("pen");
			}
			if (this.IsObviouslyEmpty())
			{
				return new PathGeometry();
			}
			Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
			if (pathGeometryData.IsEmpty())
			{
				return new PathGeometry();
			}
			PathGeometry result = null;
			double[] array = null;
			MIL_PEN_DATA mil_PEN_DATA;
			pen.GetBasicPenData(&mil_PEN_DATA, out array);
			byte[] array2;
			byte* pPathData;
			if ((array2 = pathGeometryData.SerializedData) == null || array2.Length == 0)
			{
				pPathData = null;
			}
			else
			{
				pPathData = &array2[0];
			}
			FillRule fillRule = FillRule.Nonzero;
			PathGeometry.FigureList figureList = new PathGeometry.FigureList();
			GCHandle gchandle = default(GCHandle);
			if (array != null)
			{
				gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			}
			try
			{
				int num = UnsafeNativeMethods.MilCoreApi.MilUtility_PathGeometryWiden(&mil_PEN_DATA, (double*)((array == null) ? null : ((void*)gchandle.AddrOfPinnedObject())), &pathGeometryData.Matrix, pathGeometryData.FillRule, pPathData, pathGeometryData.Size, tolerance, type == ToleranceType.Relative, new PathGeometry.AddFigureToListDelegate(figureList.AddFigureToList), out fillRule);
				if (num == -2003304438)
				{
					result = new PathGeometry();
				}
				else
				{
					HRESULT.Check(num);
					result = new PathGeometry(figureList.Figures, fillRule, null);
				}
			}
			finally
			{
				if (gchandle.IsAllocated)
				{
					gchandle.Free();
				}
			}
			array2 = null;
			return result;
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x000ADDC8 File Offset: 0x000AC3C8
		public PathGeometry GetWidenedPathGeometry(Pen pen)
		{
			return this.GetWidenedPathGeometry(pen, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x000ADDD7 File Offset: 0x000AC3D7
		public static PathGeometry Combine(Geometry geometry1, Geometry geometry2, GeometryCombineMode mode, Transform transform, double tolerance, ToleranceType type)
		{
			return PathGeometry.InternalCombine(geometry1, geometry2, mode, transform, tolerance, type);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000ADDE6 File Offset: 0x000AC3E6
		public static PathGeometry Combine(Geometry geometry1, Geometry geometry2, GeometryCombineMode mode, Transform transform)
		{
			return PathGeometry.InternalCombine(geometry1, geometry2, mode, transform, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x000ADDF8 File Offset: 0x000AC3F8
		public unsafe virtual PathGeometry GetOutlinedPathGeometry(double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			if (this.IsObviouslyEmpty())
			{
				return new PathGeometry();
			}
			Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
			if (pathGeometryData.IsEmpty())
			{
				return new PathGeometry();
			}
			byte[] array;
			byte* ptr;
			if ((array = pathGeometryData.SerializedData) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			Invariant.Assert(ptr != null);
			FillRule fillRule = FillRule.Nonzero;
			PathGeometry.FigureList figureList = new PathGeometry.FigureList();
			int num = UnsafeNativeMethods.MilCoreApi.MilUtility_PathGeometryOutline(&pathGeometryData.Matrix, pathGeometryData.FillRule, ptr, pathGeometryData.Size, tolerance, type == ToleranceType.Relative, new PathGeometry.AddFigureToListDelegate(figureList.AddFigureToList), out fillRule);
			PathGeometry result;
			if (num == -2003304438)
			{
				result = new PathGeometry();
			}
			else
			{
				HRESULT.Check(num);
				result = new PathGeometry(figureList.Figures, fillRule, null);
			}
			array = null;
			return result;
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x000ADEC1 File Offset: 0x000AC4C1
		public PathGeometry GetOutlinedPathGeometry()
		{
			return this.GetOutlinedPathGeometry(Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06000F7C RID: 3964
		internal abstract PathGeometry GetAsPathGeometry();

		// Token: 0x06000F7D RID: 3965
		internal abstract Geometry.PathGeometryData GetPathGeometryData();

		// Token: 0x06000F7E RID: 3966 RVA: 0x000ADECF File Offset: 0x000AC4CF
		internal PathFigureCollection GetPathFigureCollection()
		{
			return this.GetTransformedFigureCollection(null);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x000ADED8 File Offset: 0x000AC4D8
		internal Matrix GetCombinedMatrix(Transform transform)
		{
			Matrix matrix = Matrix.Identity;
			Transform transform2 = this.Transform;
			if (transform2 != null && !transform2.IsIdentity)
			{
				matrix = transform2.Value;
				if (transform != null && !transform.IsIdentity)
				{
					matrix *= transform.Value;
				}
			}
			else if (transform != null && !transform.IsIdentity)
			{
				matrix = transform.Value;
			}
			return matrix;
		}

		// Token: 0x06000F80 RID: 3968
		internal abstract PathFigureCollection GetTransformedFigureCollection(Transform transform);

		// Token: 0x06000F81 RID: 3969 RVA: 0x000ADF31 File Offset: 0x000AC531
		internal virtual bool IsObviouslyEmpty()
		{
			return this.IsEmpty();
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool CanSerializeToString()
		{
			return false;
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000ADF39 File Offset: 0x000AC539
		internal static Geometry.PathGeometryData GetEmptyPathGeometryData()
		{
			return Geometry.s_emptyPathGeometryData;
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x000ADF40 File Offset: 0x000AC540
		private unsafe static Geometry.PathGeometryData MakeEmptyPathGeometryData()
		{
			Geometry.PathGeometryData pathGeometryData = default(Geometry.PathGeometryData);
			pathGeometryData.FillRule = FillRule.EvenOdd;
			pathGeometryData.Matrix = CompositionResourceManager.MatrixToMilMatrix3x2D(Matrix.Identity);
			int num = sizeof(MIL_PATHGEOMETRY);
			pathGeometryData.SerializedData = new byte[num];
			byte[] array;
			byte* ptr;
			if ((array = pathGeometryData.SerializedData) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			ptr2->FigureCount = 0U;
			ptr2->Size = (uint)num;
			array = null;
			return pathGeometryData;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000ADFB5 File Offset: 0x000AC5B5
		private static Geometry MakeEmptyGeometry()
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			streamGeometry.Freeze();
			return streamGeometry;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x000ADFC2 File Offset: 0x000AC5C2
		public new Geometry Clone()
		{
			return (Geometry)base.Clone();
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000ADFCF File Offset: 0x000AC5CF
		public new Geometry CloneCurrentValue()
		{
			return (Geometry)base.CloneCurrentValue();
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x000ADFDC File Offset: 0x000AC5DC
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Geometry geometry = (Geometry)d;
			geometry.TransformPropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Transform resource = (Transform)e.OldValue;
			Transform resource2 = (Transform)e.NewValue;
			if (geometry.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometry;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometry.ReleaseResource(resource, channel);
						geometry.AddRefResource(resource2, channel);
					}
				}
			}
			geometry.PropertyChanged(Geometry.TransformProperty);
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x000AE09C File Offset: 0x000AC69C
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x000AE0AE File Offset: 0x000AC6AE
		public Transform Transform
		{
			get
			{
				return (Transform)base.GetValue(Geometry.TransformProperty);
			}
			set
			{
				base.SetValueInternal(Geometry.TransformProperty, value);
			}
		}

		// Token: 0x06000F8B RID: 3979
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x06000F8C RID: 3980 RVA: 0x000AE0BC File Offset: 0x000AC6BC
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06000F8D RID: 3981
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x06000F8E RID: 3982 RVA: 0x000AE0F8 File Offset: 0x000AC6F8
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06000F8F RID: 3983
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06000F90 RID: 3984 RVA: 0x000AE134 File Offset: 0x000AC734
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06000F91 RID: 3985
		internal abstract int GetChannelCountCore();

		// Token: 0x06000F92 RID: 3986 RVA: 0x000AE170 File Offset: 0x000AC770
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06000F93 RID: 3987
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06000F94 RID: 3988 RVA: 0x000AE178 File Offset: 0x000AC778
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x000AE181 File Offset: 0x000AC781
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000AE191 File Offset: 0x000AC791
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000AE1A1 File Offset: 0x000AC7A1
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x000AE1B4 File Offset: 0x000AC7B4
		public static Geometry Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			return Parsers.ParseGeometry(source, invariantEnglishUS);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x000AE1D0 File Offset: 0x000AC7D0
		static Geometry()
		{
			Type typeFromHandle = typeof(Geometry);
			Geometry.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform), typeFromHandle, Transform.Identity, new PropertyChangedCallback(Geometry.TransformPropertyChanged), null, false, null);
		}

		// Token: 0x04000B3C RID: 2876
		private const double c_tolerance = 0.25;

		// Token: 0x04000B3D RID: 2877
		private static Geometry s_empty = Geometry.MakeEmptyGeometry();

		// Token: 0x04000B3E RID: 2878
		private static Geometry.PathGeometryData s_emptyPathGeometryData = Geometry.MakeEmptyPathGeometryData();

		// Token: 0x04000B3F RID: 2879
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04000B40 RID: 2880
		internal static Transform s_Transform = Transform.Identity;

		// Token: 0x02000611 RID: 1553
		internal struct PathGeometryData
		{
			// Token: 0x06003D73 RID: 15731 RVA: 0x00158F44 File Offset: 0x00157544
			internal unsafe bool IsEmpty()
			{
				if (this.SerializedData == null || this.SerializedData.Length == 0)
				{
					return true;
				}
				byte[] serializedData;
				byte* ptr;
				if ((serializedData = this.SerializedData) == null || serializedData.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &serializedData[0];
				}
				MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
				return ptr2->FigureCount <= 0U;
			}

			// Token: 0x17000D81 RID: 3457
			// (get) Token: 0x06003D74 RID: 15732 RVA: 0x00158F90 File Offset: 0x00157590
			internal unsafe uint Size
			{
				get
				{
					if (this.SerializedData == null || this.SerializedData.Length == 0)
					{
						return 0U;
					}
					byte[] serializedData;
					byte* ptr;
					if ((serializedData = this.SerializedData) == null || serializedData.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &serializedData[0];
					}
					MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
					uint num = (ptr2 == null) ? 0U : ptr2->Size;
					Invariant.Assert(num <= (uint)this.SerializedData.Length);
					return num;
				}
			}

			// Token: 0x04002800 RID: 10240
			internal FillRule FillRule;

			// Token: 0x04002801 RID: 10241
			internal MilMatrix3x2D Matrix;

			// Token: 0x04002802 RID: 10242
			internal byte[] SerializedData;
		}
	}
}
