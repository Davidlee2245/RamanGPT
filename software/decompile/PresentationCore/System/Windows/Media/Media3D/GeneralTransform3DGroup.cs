using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000709 RID: 1801
	[ContentProperty("Children")]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class GeneralTransform3DGroup : GeneralTransform3D
	{
		// Token: 0x06004583 RID: 17795 RVA: 0x00170014 File Offset: 0x0016E614
		public override bool TryTransform(Point3D inPoint, out Point3D result)
		{
			result = inPoint;
			GeneralTransform3DCollection children = this.Children;
			if (children == null || children.Count == 0)
			{
				return false;
			}
			bool result2 = true;
			int i = 0;
			int count = children.Count;
			while (i < count)
			{
				if (!children._collection[i].TryTransform(inPoint, out result))
				{
					result2 = false;
					break;
				}
				inPoint = result;
				i++;
			}
			return result2;
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x00170074 File Offset: 0x0016E674
		public override Rect3D TransformBounds(Rect3D rect)
		{
			GeneralTransform3DCollection children = this.Children;
			if (children == null || children.Count == 0)
			{
				return rect;
			}
			Rect3D rect3D = rect;
			int i = 0;
			int count = children.Count;
			while (i < count)
			{
				rect3D = children._collection[i].TransformBounds(rect3D);
				i++;
			}
			return rect3D;
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06004585 RID: 17797 RVA: 0x001700C0 File Offset: 0x0016E6C0
		public override GeneralTransform3D Inverse
		{
			get
			{
				GeneralTransform3DCollection children = this.Children;
				if (children == null || children.Count == 0)
				{
					return null;
				}
				GeneralTransform3DGroup generalTransform3DGroup = new GeneralTransform3DGroup();
				for (int i = children.Count - 1; i >= 0; i--)
				{
					GeneralTransform3D inverse = children._collection[i].Inverse;
					if (inverse == null)
					{
						return null;
					}
					generalTransform3DGroup.Children.Add(inverse);
				}
				return generalTransform3DGroup;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06004586 RID: 17798 RVA: 0x00170120 File Offset: 0x0016E720
		internal override Transform3D AffineTransform
		{
			[FriendAccessAllowed]
			get
			{
				GeneralTransform3DCollection children = this.Children;
				if (children == null || children.Count == 0)
				{
					return null;
				}
				Matrix3D identity = Matrix3D.Identity;
				int i = 0;
				int count = children.Count;
				while (i < count)
				{
					children._collection[i].AffineTransform.Append(ref identity);
					i++;
				}
				return new MatrixTransform3D(identity);
			}
		}

		// Token: 0x06004587 RID: 17799 RVA: 0x00170178 File Offset: 0x0016E778
		public new GeneralTransform3DGroup Clone()
		{
			return (GeneralTransform3DGroup)base.Clone();
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x00170185 File Offset: 0x0016E785
		public new GeneralTransform3DGroup CloneCurrentValue()
		{
			return (GeneralTransform3DGroup)base.CloneCurrentValue();
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06004589 RID: 17801 RVA: 0x00170192 File Offset: 0x0016E792
		// (set) Token: 0x0600458A RID: 17802 RVA: 0x001701A4 File Offset: 0x0016E7A4
		public GeneralTransform3DCollection Children
		{
			get
			{
				return (GeneralTransform3DCollection)base.GetValue(GeneralTransform3DGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(GeneralTransform3DGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x001701B2 File Offset: 0x0016E7B2
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransform3DGroup();
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x001701BC File Offset: 0x0016E7BC
		static GeneralTransform3DGroup()
		{
			Type typeFromHandle = typeof(GeneralTransform3DGroup);
			GeneralTransform3DGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(GeneralTransform3DCollection), typeFromHandle, new FreezableDefaultValueFactory(GeneralTransform3DCollection.Empty), null, null, false, null);
		}

		// Token: 0x04002BF6 RID: 11254
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04002BF7 RID: 11255
		internal static GeneralTransform3DCollection s_Children = GeneralTransform3DCollection.Empty;
	}
}
