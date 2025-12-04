using System;
using System.Collections.Generic;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000124 RID: 292
	[ContentProperty("Figures")]
	public sealed class PathGeometry : Geometry
	{
		// Token: 0x06000EDF RID: 3807 RVA: 0x000ABB6E File Offset: 0x000AA16E
		public PathGeometry()
		{
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x000ABB78 File Offset: 0x000AA178
		public PathGeometry(IEnumerable<PathFigure> figures)
		{
			if (figures != null)
			{
				using (IEnumerator<PathFigure> enumerator = figures.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PathFigure value = enumerator.Current;
						this.Figures.Add(value);
					}
					goto IL_44;
				}
				goto IL_39;
				IL_44:
				this.SetDirty();
				return;
			}
			IL_39:
			throw new ArgumentNullException("figures");
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000ABBE0 File Offset: 0x000AA1E0
		public PathGeometry(IEnumerable<PathFigure> figures, FillRule fillRule, Transform transform)
		{
			base.Transform = transform;
			if (ValidateEnums.IsFillRuleValid(fillRule))
			{
				this.FillRule = fillRule;
				if (figures != null)
				{
					using (IEnumerator<PathFigure> enumerator = figures.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							PathFigure value = enumerator.Current;
							this.Figures.Add(value);
						}
						goto IL_5F;
					}
					goto IL_54;
					IL_5F:
					this.SetDirty();
					return;
				}
				IL_54:
				throw new ArgumentNullException("figures");
			}
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000ABC64 File Offset: 0x000AA264
		public static PathGeometry CreateFromGeometry(Geometry geometry)
		{
			if (geometry == null)
			{
				return null;
			}
			return geometry.GetAsPathGeometry();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x000ABC74 File Offset: 0x000AA274
		internal unsafe static void ParsePathGeometryData(Geometry.PathGeometryData pathData, CapacityStreamGeometryContext ctx)
		{
			if (pathData.IsEmpty())
			{
				return;
			}
			int num = 0;
			byte[] array;
			byte* ptr;
			if ((array = pathData.SerializedData) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			Invariant.Assert(pathData.SerializedData.Length >= num + sizeof(MIL_PATHGEOMETRY));
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			num += sizeof(MIL_PATHGEOMETRY);
			if (ptr2->FigureCount > 0U)
			{
				ctx.SetFigureCount((int)ptr2->FigureCount);
				int num2 = 0;
				while ((long)num2 < (long)((ulong)ptr2->FigureCount))
				{
					MIL_PATHFIGURE* ptr3 = (MIL_PATHFIGURE*)(ptr + num);
					num += sizeof(MIL_PATHFIGURE);
					ctx.BeginFigure(ptr3->StartPoint, (ptr3->Flags & MilPathFigureFlags.IsFillable) > (MilPathFigureFlags)0, (ptr3->Flags & MilPathFigureFlags.IsClosed) > (MilPathFigureFlags)0);
					if (ptr3->Count > 0U)
					{
						ctx.SetSegmentCount((int)ptr3->Count);
						int num3 = 0;
						while ((long)num3 < (long)((ulong)ptr3->Count))
						{
							MIL_SEGMENT* ptr4 = (MIL_SEGMENT*)(ptr + num);
							switch (ptr4->Type)
							{
							case MIL_SEGMENT_TYPE.MilSegmentLine:
							{
								MIL_SEGMENT_LINE* ptr5 = (MIL_SEGMENT_LINE*)(ptr + num);
								ctx.LineTo(ptr5->Point, (ptr5->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr5->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
								num += sizeof(MIL_SEGMENT_LINE);
								break;
							}
							case MIL_SEGMENT_TYPE.MilSegmentBezier:
							{
								MIL_SEGMENT_BEZIER* ptr6 = (MIL_SEGMENT_BEZIER*)(ptr + num);
								ctx.BezierTo(ptr6->Point1, ptr6->Point2, ptr6->Point3, (ptr6->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr6->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
								num += sizeof(MIL_SEGMENT_BEZIER);
								break;
							}
							case MIL_SEGMENT_TYPE.MilSegmentQuadraticBezier:
							{
								MIL_SEGMENT_QUADRATICBEZIER* ptr7 = (MIL_SEGMENT_QUADRATICBEZIER*)(ptr + num);
								ctx.QuadraticBezierTo(ptr7->Point1, ptr7->Point2, (ptr7->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr7->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
								num += sizeof(MIL_SEGMENT_QUADRATICBEZIER);
								break;
							}
							case MIL_SEGMENT_TYPE.MilSegmentArc:
							{
								MIL_SEGMENT_ARC* ptr8 = (MIL_SEGMENT_ARC*)(ptr + num);
								ctx.ArcTo(ptr8->Point, ptr8->Size, ptr8->XRotation, ptr8->LargeArc > 0U, (ptr8->Sweep == 0U) ? SweepDirection.Counterclockwise : SweepDirection.Clockwise, (ptr8->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr8->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
								num += sizeof(MIL_SEGMENT_ARC);
								break;
							}
							case MIL_SEGMENT_TYPE.MilSegmentPolyLine:
							case MIL_SEGMENT_TYPE.MilSegmentPolyBezier:
							case MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier:
							{
								MIL_SEGMENT_POLY* ptr9 = (MIL_SEGMENT_POLY*)(ptr + num);
								if (ptr9->Count > 0U)
								{
									List<Point> list = new List<Point>((int)ptr9->Count);
									Point* ptr10 = (Point*)(ptr + num + sizeof(MIL_SEGMENT_POLY));
									for (uint num4 = 0U; num4 < ptr9->Count; num4 += 1U)
									{
										list.Add(*ptr10);
										ptr10++;
									}
									switch (ptr4->Type)
									{
									case MIL_SEGMENT_TYPE.MilSegmentPolyLine:
										ctx.PolyLineTo(list, (ptr9->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr9->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
										break;
									case MIL_SEGMENT_TYPE.MilSegmentPolyBezier:
										ctx.PolyBezierTo(list, (ptr9->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr9->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
										break;
									case MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier:
										ctx.PolyQuadraticBezierTo(list, (ptr9->Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0, (ptr9->Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0);
										break;
									}
								}
								num += sizeof(MIL_SEGMENT_POLY) + (int)(ptr9->Count * (uint)sizeof(Point));
								break;
							}
							}
							num3++;
						}
					}
					num2++;
				}
			}
			array = null;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000ABFBA File Offset: 0x000AA5BA
		protected override void OnChanged()
		{
			this.SetDirty();
			base.OnChanged();
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000ABFC8 File Offset: 0x000AA5C8
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			Matrix combinedMatrix = base.GetCombinedMatrix(transform);
			PathFigureCollection pathFigureCollection;
			if (combinedMatrix.IsIdentity)
			{
				pathFigureCollection = this.Figures;
				if (pathFigureCollection == null)
				{
					pathFigureCollection = new PathFigureCollection();
				}
			}
			else
			{
				pathFigureCollection = new PathFigureCollection();
				PathFigureCollection figures = this.Figures;
				int num = (figures != null) ? figures.Count : 0;
				for (int i = 0; i < num; i++)
				{
					PathFigure pathFigure = figures.Internal_GetItem(i);
					pathFigureCollection.Add(pathFigure.GetTransformedCopy(combinedMatrix));
				}
			}
			return pathFigureCollection;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000AC03C File Offset: 0x000AA63C
		public void AddGeometry(Geometry geometry)
		{
			if (geometry == null)
			{
				throw new ArgumentNullException("geometry");
			}
			if (geometry.IsEmpty())
			{
				return;
			}
			PathFigureCollection pathFigureCollection = geometry.GetPathFigureCollection();
			PathFigureCollection pathFigureCollection2 = this.Figures;
			if (pathFigureCollection2 == null)
			{
				pathFigureCollection2 = (this.Figures = new PathFigureCollection());
			}
			for (int i = 0; i < pathFigureCollection.Count; i++)
			{
				pathFigureCollection2.Add(pathFigureCollection.Internal_GetItem(i));
			}
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000AC0A0 File Offset: 0x000AA6A0
		public unsafe void GetPointAtFractionLength(double progress, out Point point, out Point tangent)
		{
			if (this.IsEmpty())
			{
				point = default(Point);
				tangent = default(Point);
				return;
			}
			Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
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
			HRESULT.Check(MilCoreApi.MilUtility_GetPointAtLengthFraction(&pathGeometryData.Matrix, pathGeometryData.FillRule, pPathData, pathGeometryData.Size, progress, out point, out tangent));
			array = null;
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000AC110 File Offset: 0x000AA710
		internal unsafe static PathGeometry InternalCombine(Geometry geometry1, Geometry geometry2, GeometryCombineMode mode, Transform transform, double tolerance, ToleranceType type)
		{
			MilMatrix3x2D milMatrix3x2D = CompositionResourceManager.TransformToMilMatrix3x2D(transform);
			Geometry.PathGeometryData pathGeometryData = geometry1.GetPathGeometryData();
			Geometry.PathGeometryData pathGeometryData2 = geometry2.GetPathGeometryData();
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
			byte[] array2;
			byte* pPathData2;
			if ((array2 = pathGeometryData2.SerializedData) == null || array2.Length == 0)
			{
				pPathData2 = null;
			}
			else
			{
				pPathData2 = &array2[0];
			}
			FillRule fillRule = FillRule.Nonzero;
			PathGeometry.FigureList figureList = new PathGeometry.FigureList();
			int num = UnsafeNativeMethods.MilCoreApi.MilUtility_PathGeometryCombine(&milMatrix3x2D, &pathGeometryData.Matrix, pathGeometryData.FillRule, pPathData, pathGeometryData.Size, &pathGeometryData2.Matrix, pathGeometryData2.FillRule, pPathData2, pathGeometryData2.Size, tolerance, type == ToleranceType.Relative, new PathGeometry.AddFigureToListDelegate(figureList.AddFigureToList), mode, out fillRule);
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
			array2 = null;
			array = null;
			return result;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x000AC200 File Offset: 0x000AA800
		public void Clear()
		{
			PathFigureCollection figures = this.Figures;
			if (figures != null)
			{
				figures.Clear();
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x000AC220 File Offset: 0x000AA820
		public override Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				if (this.IsEmpty())
				{
					return Rect.Empty;
				}
				if ((this._flags & PathGeometryInternalFlags.BoundsValid) == PathGeometryInternalFlags.None)
				{
					this._bounds = PathGeometry.GetPathBoundsAsRB(this.GetPathGeometryData(), null, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute, false);
					this._flags |= PathGeometryInternalFlags.BoundsValid;
				}
				return this._bounds.AsRect;
			}
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x000AC284 File Offset: 0x000AA884
		internal static Rect GetPathBounds(Geometry.PathGeometryData pathData, Pen pen, Matrix worldMatrix, double tolerance, ToleranceType type, bool skipHollows)
		{
			if (pathData.IsEmpty())
			{
				return Rect.Empty;
			}
			return PathGeometry.GetPathBoundsAsRB(pathData, pen, worldMatrix, tolerance, type, skipHollows).AsRect;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000AC2B8 File Offset: 0x000AA8B8
		internal unsafe static MilRectD GetPathBoundsAsRB(Geometry.PathGeometryData pathData, Pen pen, Matrix worldMatrix, double tolerance, ToleranceType type, bool skipHollows)
		{
			double[] array = null;
			MIL_PEN_DATA mil_PEN_DATA;
			if (pen != null)
			{
				pen.GetBasicPenData(&mil_PEN_DATA, out array);
			}
			MilMatrix3x2D milMatrix3x2D = CompositionResourceManager.MatrixToMilMatrix3x2D(ref worldMatrix);
			byte[] serializedData;
			byte* pPathData;
			if ((serializedData = pathData.SerializedData) == null || serializedData.Length == 0)
			{
				pPathData = null;
			}
			else
			{
				pPathData = &serializedData[0];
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
			MilRectD naN;
			int num = UnsafeNativeMethods.MilCoreApi.MilUtility_PathGeometryBounds((pen == null) ? null : (&mil_PEN_DATA), pDashArray, &milMatrix3x2D, pathData.FillRule, pPathData, pathData.Size, &pathData.Matrix, tolerance, type == ToleranceType.Relative, skipHollows, &naN);
			if (num == -2003304438)
			{
				naN = MilRectD.NaN;
			}
			else
			{
				HRESULT.Check(num);
			}
			array2 = null;
			return naN;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x000AC370 File Offset: 0x000AA970
		internal unsafe static IntersectionDetail HitTestWithPathGeometry(Geometry geometry1, Geometry geometry2, double tolerance, ToleranceType type)
		{
			IntersectionDetail result = IntersectionDetail.NotCalculated;
			Geometry.PathGeometryData pathGeometryData = geometry1.GetPathGeometryData();
			Geometry.PathGeometryData pathGeometryData2 = geometry2.GetPathGeometryData();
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
			byte[] array2;
			byte* pPathData2;
			if ((array2 = pathGeometryData2.SerializedData) == null || array2.Length == 0)
			{
				pPathData2 = null;
			}
			else
			{
				pPathData2 = &array2[0];
			}
			int num = MilCoreApi.MilUtility_PathGeometryHitTestPathGeometry(&pathGeometryData.Matrix, pathGeometryData.FillRule, pPathData, pathGeometryData.Size, &pathGeometryData2.Matrix, pathGeometryData2.FillRule, pPathData2, pathGeometryData2.Size, tolerance, type == ToleranceType.Relative, &result);
			if (num == -2003304438)
			{
				result = IntersectionDetail.Empty;
			}
			else
			{
				HRESULT.Check(num);
			}
			array2 = null;
			array = null;
			return result;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000AC428 File Offset: 0x000AAA28
		public override bool IsEmpty()
		{
			PathFigureCollection figures = this.Figures;
			return figures == null || figures.Count <= 0;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x000AC450 File Offset: 0x000AAA50
		public override bool MayHaveCurves()
		{
			PathFigureCollection figures = this.Figures;
			int num = (figures != null) ? figures.Count : 0;
			for (int i = 0; i < num; i++)
			{
				if (figures.Internal_GetItem(i).MayHaveCurves())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x000AC48E File Offset: 0x000AAA8E
		internal override PathGeometry GetAsPathGeometry()
		{
			return this.CloneCurrentValue();
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x000AC498 File Offset: 0x000AAA98
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			PathFigureCollection figures = this.Figures;
			bool fillRule = this.FillRule != FillRule.EvenOdd;
			string text = string.Empty;
			if (figures != null)
			{
				text = figures.ConvertToString(format, provider);
			}
			if (fillRule)
			{
				return "F1" + text;
			}
			return text;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x000AC4D3 File Offset: 0x000AAAD3
		internal void SetDirty()
		{
			this._flags = PathGeometryInternalFlags.Dirty;
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x000AC4DC File Offset: 0x000AAADC
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			Geometry.PathGeometryData result = default(Geometry.PathGeometryData);
			result.FillRule = this.FillRule;
			result.Matrix = CompositionResourceManager.TransformToMilMatrix3x2D(base.Transform);
			if (this.IsObviouslyEmpty())
			{
				return Geometry.GetEmptyPathGeometryData();
			}
			ByteStreamGeometryContext byteStreamGeometryContext = new ByteStreamGeometryContext();
			PathFigureCollection figures = this.Figures;
			int num = (figures == null) ? 0 : figures.Count;
			for (int i = 0; i < num; i++)
			{
				figures.Internal_GetItem(i).SerializeData(byteStreamGeometryContext);
			}
			byteStreamGeometryContext.Close();
			result.SerializedData = byteStreamGeometryContext.GetData();
			return result;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000AC56C File Offset: 0x000AAB6C
		private unsafe void ManualUpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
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
				DUCE.MILCMD_PATHGEOMETRY milcmd_PATHGEOMETRY;
				milcmd_PATHGEOMETRY.Type = MILCMD.MilCmdPathGeometry;
				milcmd_PATHGEOMETRY.Handle = this._duceResource.GetHandle(channel);
				milcmd_PATHGEOMETRY.hTransform = hTransform;
				milcmd_PATHGEOMETRY.FillRule = this.FillRule;
				Geometry.PathGeometryData pathGeometryData = this.GetPathGeometryData();
				milcmd_PATHGEOMETRY.FiguresSize = pathGeometryData.Size;
				channel.BeginCommand((byte*)(&milcmd_PATHGEOMETRY), sizeof(DUCE.MILCMD_PATHGEOMETRY), checked((int)milcmd_PATHGEOMETRY.FiguresSize));
				byte[] array;
				byte* pbCommandData;
				if ((array = pathGeometryData.SerializedData) == null || array.Length == 0)
				{
					pbCommandData = null;
				}
				else
				{
					pbCommandData = &array[0];
				}
				channel.AppendCommandData(pbCommandData, checked((int)milcmd_PATHGEOMETRY.FiguresSize));
				array = null;
				channel.EndCommand();
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000AC645 File Offset: 0x000AAC45
		internal override void TransformPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			if ((this._flags & PathGeometryInternalFlags.BoundsValid) != PathGeometryInternalFlags.None)
			{
				this.SetDirty();
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000AC657 File Offset: 0x000AAC57
		internal void FiguresPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			this.SetDirty();
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000AC65F File Offset: 0x000AAC5F
		public new PathGeometry Clone()
		{
			return (PathGeometry)base.Clone();
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000AC66C File Offset: 0x000AAC6C
		public new PathGeometry CloneCurrentValue()
		{
			return (PathGeometry)base.CloneCurrentValue();
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000AC679 File Offset: 0x000AAC79
		private static void FillRulePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PathGeometry)d).PropertyChanged(PathGeometry.FillRuleProperty);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000AC68B File Offset: 0x000AAC8B
		private static void FiguresPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			PathGeometry pathGeometry = (PathGeometry)d;
			pathGeometry.FiguresPropertyChangedHook(e);
			pathGeometry.PropertyChanged(PathGeometry.FiguresProperty);
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x000AC6A4 File Offset: 0x000AACA4
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x000AC6B6 File Offset: 0x000AACB6
		public FillRule FillRule
		{
			get
			{
				return (FillRule)base.GetValue(PathGeometry.FillRuleProperty);
			}
			set
			{
				base.SetValueInternal(PathGeometry.FillRuleProperty, FillRuleBoxes.Box(value));
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x000AC6C9 File Offset: 0x000AACC9
		// (set) Token: 0x06000EFE RID: 3838 RVA: 0x000AC6DB File Offset: 0x000AACDB
		public PathFigureCollection Figures
		{
			get
			{
				return (PathFigureCollection)base.GetValue(PathGeometry.FiguresProperty);
			}
			set
			{
				base.SetValueInternal(PathGeometry.FiguresProperty, value);
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x000AC6E9 File Offset: 0x000AACE9
		protected override Freezable CreateInstanceCore()
		{
			return new PathGeometry();
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x000AC6F0 File Offset: 0x000AACF0
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			this.ManualUpdateResource(channel, skipOnChannelCheck);
			base.UpdateResource(channel, skipOnChannelCheck);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x000AC704 File Offset: 0x000AAD04
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_PATHGEOMETRY))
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

		// Token: 0x06000F02 RID: 3842 RVA: 0x000AC750 File Offset: 0x000AAD50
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

		// Token: 0x06000F03 RID: 3843 RVA: 0x000AC783 File Offset: 0x000AAD83
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x000AC791 File Offset: 0x000AAD91
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x000AC79E File Offset: 0x000AAD9E
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x000AC7AC File Offset: 0x000AADAC
		static PathGeometry()
		{
			Type typeFromHandle = typeof(PathGeometry);
			PathGeometry.FillRuleProperty = Animatable.RegisterProperty("FillRule", typeof(FillRule), typeFromHandle, FillRule.EvenOdd, new PropertyChangedCallback(PathGeometry.FillRulePropertyChanged), new ValidateValueCallback(ValidateEnums.IsFillRuleValid), false, null);
			PathGeometry.FiguresProperty = Animatable.RegisterProperty("Figures", typeof(PathFigureCollection), typeFromHandle, new FreezableDefaultValueFactory(PathFigureCollection.Empty), new PropertyChangedCallback(PathGeometry.FiguresPropertyChanged), null, false, null);
		}

		// Token: 0x04000B26 RID: 2854
		internal PathGeometryInternalFlags _flags;

		// Token: 0x04000B27 RID: 2855
		internal MilRectD _bounds;

		// Token: 0x04000B28 RID: 2856
		public static readonly DependencyProperty FillRuleProperty;

		// Token: 0x04000B29 RID: 2857
		public static readonly DependencyProperty FiguresProperty;

		// Token: 0x04000B2A RID: 2858
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04000B2B RID: 2859
		internal const FillRule c_FillRule = FillRule.EvenOdd;

		// Token: 0x04000B2C RID: 2860
		internal static PathFigureCollection s_Figures = PathFigureCollection.Empty;

		// Token: 0x0200064A RID: 1610
		internal class FigureList
		{
			// Token: 0x06004020 RID: 16416 RVA: 0x00161322 File Offset: 0x0015F922
			internal FigureList()
			{
				this._figures = new PathFigureCollection();
			}

			// Token: 0x17000DFB RID: 3579
			// (get) Token: 0x06004021 RID: 16417 RVA: 0x00161335 File Offset: 0x0015F935
			internal PathFigureCollection Figures
			{
				get
				{
					return this._figures;
				}
			}

			// Token: 0x06004022 RID: 16418 RVA: 0x00161340 File Offset: 0x0015F940
			internal unsafe void AddFigureToList(bool isFilled, bool isClosed, MilPoint2F* pPoints, uint pointCount, byte* pSegTypes, uint segmentCount)
			{
				if (pointCount >= 1U && segmentCount >= 1U)
				{
					PathFigure pathFigure = new PathFigure();
					pathFigure.IsFilled = isFilled;
					pathFigure.StartPoint = new Point((double)pPoints->X, (double)pPoints->Y);
					int num = 1;
					int num2 = 0;
					while ((long)num2 < (long)((ulong)segmentCount))
					{
						byte b = pSegTypes[num2] & 3;
						int num3 = 1;
						while ((long)(num2 + num3) < (long)((ulong)segmentCount) && pSegTypes[num2] == pSegTypes[num2 + num3])
						{
							num3++;
						}
						bool isStroked = (pSegTypes[num2] & 4) == 0;
						bool isSmoothJoin = (pSegTypes[num2] & 8) > 0;
						if (b == 1)
						{
							if ((long)(num + num3) > (long)((ulong)pointCount))
							{
								throw new InvalidOperationException(SR.Get("PathGeometry_InternalReadBackError"));
							}
							if (num3 > 1)
							{
								PointCollection pointCollection = new PointCollection();
								for (int i = 0; i < num3; i++)
								{
									pointCollection.Add(new Point((double)pPoints[num + i].X, (double)pPoints[num + i].Y));
								}
								pointCollection.Freeze();
								PolyLineSegment polyLineSegment = new PolyLineSegment(pointCollection, isStroked, isSmoothJoin);
								polyLineSegment.Freeze();
								pathFigure.Segments.Add(polyLineSegment);
							}
							else
							{
								pathFigure.Segments.Add(new LineSegment(new Point((double)pPoints[num].X, (double)pPoints[num].Y), isStroked, isSmoothJoin));
							}
							num += num3;
						}
						else
						{
							if (b != 2)
							{
								throw new InvalidOperationException(SR.Get("PathGeometry_InternalReadBackError"));
							}
							int num4 = num3 * 3;
							if ((long)(num + num4) > (long)((ulong)pointCount))
							{
								throw new InvalidOperationException(SR.Get("PathGeometry_InternalReadBackError"));
							}
							if (num3 > 1)
							{
								PointCollection pointCollection2 = new PointCollection();
								for (int j = 0; j < num4; j++)
								{
									pointCollection2.Add(new Point((double)pPoints[num + j].X, (double)pPoints[num + j].Y));
								}
								pointCollection2.Freeze();
								PolyBezierSegment polyBezierSegment = new PolyBezierSegment(pointCollection2, isStroked, isSmoothJoin);
								polyBezierSegment.Freeze();
								pathFigure.Segments.Add(polyBezierSegment);
							}
							else
							{
								pathFigure.Segments.Add(new BezierSegment(new Point((double)pPoints[num].X, (double)pPoints[num].Y), new Point((double)pPoints[num + 1].X, (double)pPoints[num + 1].Y), new Point((double)pPoints[num + 2].X, (double)pPoints[num + 2].Y), isStroked, isSmoothJoin));
							}
							num += num4;
						}
						num2 += num3;
					}
					if (isClosed)
					{
						pathFigure.IsClosed = true;
					}
					pathFigure.Freeze();
					this.Figures.Add(pathFigure);
				}
			}

			// Token: 0x040028D8 RID: 10456
			internal PathFigureCollection _figures;
		}

		// Token: 0x0200064C RID: 1612
		// (Invoke) Token: 0x06004024 RID: 16420
		internal unsafe delegate void AddFigureToListDelegate(bool isFilled, bool isClosed, MilPoint2F* pPoints, uint pointCount, byte* pTypes, uint typeCount);
	}
}
