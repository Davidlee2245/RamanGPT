using System;
using System.Windows.Media.Animation;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x020005CE RID: 1486
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class PathSegment : Animatable
	{
		// Token: 0x06003B66 RID: 15206 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal PathSegment()
		{
		}

		// Token: 0x06003B67 RID: 15207
		internal abstract void AddToFigure(Matrix matrix, PathFigure figure, ref Point current);

		// Token: 0x06003B68 RID: 15208 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool IsEmpty()
		{
			return false;
		}

		// Token: 0x06003B69 RID: 15209
		internal abstract bool IsCurved();

		// Token: 0x06003B6A RID: 15210
		internal abstract string ConvertToString(string format, IFormatProvider provider);

		// Token: 0x06003B6B RID: 15211
		internal abstract void SerializeData(StreamGeometryContext ctx);

		// Token: 0x06003B6C RID: 15212 RVA: 0x00153082 File Offset: 0x00151682
		public new PathSegment Clone()
		{
			return (PathSegment)base.Clone();
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x0015308F File Offset: 0x0015168F
		public new PathSegment CloneCurrentValue()
		{
			return (PathSegment)base.CloneCurrentValue();
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06003B6E RID: 15214 RVA: 0x0015309C File Offset: 0x0015169C
		// (set) Token: 0x06003B6F RID: 15215 RVA: 0x001530AE File Offset: 0x001516AE
		public bool IsStroked
		{
			get
			{
				return (bool)base.GetValue(PathSegment.IsStrokedProperty);
			}
			set
			{
				base.SetValueInternal(PathSegment.IsStrokedProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06003B70 RID: 15216 RVA: 0x001530C1 File Offset: 0x001516C1
		// (set) Token: 0x06003B71 RID: 15217 RVA: 0x001530D3 File Offset: 0x001516D3
		public bool IsSmoothJoin
		{
			get
			{
				return (bool)base.GetValue(PathSegment.IsSmoothJoinProperty);
			}
			set
			{
				base.SetValueInternal(PathSegment.IsSmoothJoinProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x001530E8 File Offset: 0x001516E8
		static PathSegment()
		{
			Type typeFromHandle = typeof(PathSegment);
			PathSegment.IsStrokedProperty = Animatable.RegisterProperty("IsStroked", typeof(bool), typeFromHandle, true, null, null, false, null);
			PathSegment.IsSmoothJoinProperty = Animatable.RegisterProperty("IsSmoothJoin", typeof(bool), typeFromHandle, false, null, null, false, null);
		}

		// Token: 0x040026BA RID: 9914
		internal const bool c_isStrokedDefault = true;

		// Token: 0x040026BB RID: 9915
		public static readonly DependencyProperty IsStrokedProperty;

		// Token: 0x040026BC RID: 9916
		public static readonly DependencyProperty IsSmoothJoinProperty;

		// Token: 0x040026BD RID: 9917
		internal const bool c_IsStroked = true;

		// Token: 0x040026BE RID: 9918
		internal const bool c_IsSmoothJoin = false;
	}
}
