using System;
using System.Collections.Generic;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005CF RID: 1487
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	[ContentProperty("Segments")]
	public sealed class PathFigure : Animatable, IFormattable
	{
		// Token: 0x06003B73 RID: 15219 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public PathFigure()
		{
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x00153148 File Offset: 0x00151748
		public PathFigure(Point start, IEnumerable<PathSegment> segments, bool closed)
		{
			this.StartPoint = start;
			PathSegmentCollection segments2 = this.Segments;
			if (segments != null)
			{
				using (IEnumerator<PathSegment> enumerator = segments.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PathSegment value = enumerator.Current;
						segments2.Add(value);
					}
					goto IL_4D;
				}
				goto IL_42;
				IL_4D:
				this.IsClosed = closed;
				return;
			}
			IL_42:
			throw new ArgumentNullException("segments");
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x001531BC File Offset: 0x001517BC
		public PathFigure GetFlattenedPathFigure(double tolerance, ToleranceType type)
		{
			PathGeometry flattenedPathGeometry = new PathGeometry
			{
				Figures = 
				{
					this
				}
			}.GetFlattenedPathGeometry(tolerance, type);
			int count = flattenedPathGeometry.Figures.Count;
			if (count == 0)
			{
				return new PathFigure();
			}
			if (count == 1)
			{
				return flattenedPathGeometry.Figures[0];
			}
			throw new InvalidOperationException(SR.Get("PathGeometry_InternalReadBackError"));
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x00153217 File Offset: 0x00151817
		public PathFigure GetFlattenedPathFigure()
		{
			return this.GetFlattenedPathFigure(Geometry.StandardFlatteningTolerance, ToleranceType.Absolute);
		}

		// Token: 0x06003B77 RID: 15223 RVA: 0x00153228 File Offset: 0x00151828
		public bool MayHaveCurves()
		{
			PathSegmentCollection segments = this.Segments;
			if (segments == null)
			{
				return false;
			}
			int count = segments.Count;
			for (int i = 0; i < count; i++)
			{
				if (segments.Internal_GetItem(i).IsCurved())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003B78 RID: 15224 RVA: 0x00153268 File Offset: 0x00151868
		internal PathFigure GetTransformedCopy(Matrix matrix)
		{
			PathSegmentCollection segments = this.Segments;
			PathFigure pathFigure = new PathFigure();
			Point startPoint = this.StartPoint;
			pathFigure.StartPoint = startPoint * matrix;
			if (segments != null)
			{
				int count = segments.Count;
				for (int i = 0; i < count; i++)
				{
					segments.Internal_GetItem(i).AddToFigure(matrix, pathFigure, ref startPoint);
				}
			}
			pathFigure.IsClosed = this.IsClosed;
			pathFigure.IsFilled = this.IsFilled;
			return pathFigure;
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x001532DA File Offset: 0x001518DA
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06003B7A RID: 15226 RVA: 0x001532EA File Offset: 0x001518EA
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06003B7B RID: 15227 RVA: 0x001532FA File Offset: 0x001518FA
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x0015330C File Offset: 0x0015190C
		internal bool CanSerializeToString()
		{
			PathSegmentCollection segments = this.Segments;
			return this.IsFilled && (segments == null || segments.CanSerializeToString());
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x00153338 File Offset: 0x00151938
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			PathSegmentCollection segments = this.Segments;
			return "M" + ((IFormattable)this.StartPoint).ToString(format, provider) + ((segments != null) ? segments.ConvertToString(format, provider) : "") + (this.IsClosed ? "z" : "");
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x00153390 File Offset: 0x00151990
		internal void SerializeData(StreamGeometryContext ctx)
		{
			ctx.BeginFigure(this.StartPoint, this.IsFilled, this.IsClosed);
			PathSegmentCollection segments = this.Segments;
			int num = (segments == null) ? 0 : segments.Count;
			for (int i = 0; i < num; i++)
			{
				segments.Internal_GetItem(i).SerializeData(ctx);
			}
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x001533E2 File Offset: 0x001519E2
		public new PathFigure Clone()
		{
			return (PathFigure)base.Clone();
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x001533EF File Offset: 0x001519EF
		public new PathFigure CloneCurrentValue()
		{
			return (PathFigure)base.CloneCurrentValue();
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06003B81 RID: 15233 RVA: 0x001533FC File Offset: 0x001519FC
		// (set) Token: 0x06003B82 RID: 15234 RVA: 0x0015340E File Offset: 0x00151A0E
		public Point StartPoint
		{
			get
			{
				return (Point)base.GetValue(PathFigure.StartPointProperty);
			}
			set
			{
				base.SetValueInternal(PathFigure.StartPointProperty, value);
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06003B83 RID: 15235 RVA: 0x00153421 File Offset: 0x00151A21
		// (set) Token: 0x06003B84 RID: 15236 RVA: 0x00153433 File Offset: 0x00151A33
		public bool IsFilled
		{
			get
			{
				return (bool)base.GetValue(PathFigure.IsFilledProperty);
			}
			set
			{
				base.SetValueInternal(PathFigure.IsFilledProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06003B85 RID: 15237 RVA: 0x00153446 File Offset: 0x00151A46
		// (set) Token: 0x06003B86 RID: 15238 RVA: 0x00153458 File Offset: 0x00151A58
		public PathSegmentCollection Segments
		{
			get
			{
				return (PathSegmentCollection)base.GetValue(PathFigure.SegmentsProperty);
			}
			set
			{
				base.SetValueInternal(PathFigure.SegmentsProperty, value);
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06003B87 RID: 15239 RVA: 0x00153466 File Offset: 0x00151A66
		// (set) Token: 0x06003B88 RID: 15240 RVA: 0x00153478 File Offset: 0x00151A78
		public bool IsClosed
		{
			get
			{
				return (bool)base.GetValue(PathFigure.IsClosedProperty);
			}
			set
			{
				base.SetValueInternal(PathFigure.IsClosedProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x0015348B File Offset: 0x00151A8B
		protected override Freezable CreateInstanceCore()
		{
			return new PathFigure();
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x000B6CA1 File Offset: 0x000B52A1
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x00153494 File Offset: 0x00151A94
		static PathFigure()
		{
			Type typeFromHandle = typeof(PathFigure);
			PathFigure.StartPointProperty = Animatable.RegisterProperty("StartPoint", typeof(Point), typeFromHandle, default(Point), null, null, false, null);
			PathFigure.IsFilledProperty = Animatable.RegisterProperty("IsFilled", typeof(bool), typeFromHandle, true, null, null, false, null);
			PathFigure.SegmentsProperty = Animatable.RegisterProperty("Segments", typeof(PathSegmentCollection), typeFromHandle, new FreezableDefaultValueFactory(PathSegmentCollection.Empty), null, null, false, null);
			PathFigure.IsClosedProperty = Animatable.RegisterProperty("IsClosed", typeof(bool), typeFromHandle, false, null, null, false, null);
		}

		// Token: 0x040026BF RID: 9919
		public static readonly DependencyProperty StartPointProperty;

		// Token: 0x040026C0 RID: 9920
		public static readonly DependencyProperty IsFilledProperty;

		// Token: 0x040026C1 RID: 9921
		public static readonly DependencyProperty SegmentsProperty;

		// Token: 0x040026C2 RID: 9922
		public static readonly DependencyProperty IsClosedProperty;

		// Token: 0x040026C3 RID: 9923
		internal static Point s_StartPoint = default(Point);

		// Token: 0x040026C4 RID: 9924
		internal const bool c_IsFilled = true;

		// Token: 0x040026C5 RID: 9925
		internal static PathSegmentCollection s_Segments = PathSegmentCollection.Empty;

		// Token: 0x040026C6 RID: 9926
		internal const bool c_IsClosed = false;
	}
}
