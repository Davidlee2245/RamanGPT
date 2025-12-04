using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020001C6 RID: 454
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	[ContentProperty("Children")]
	public sealed class GeneralTransformGroup : GeneralTransform
	{
		// Token: 0x060015B0 RID: 5552 RVA: 0x000C49A0 File Offset: 0x000C2FA0
		public override bool TryTransform(Point inPoint, out Point result)
		{
			result = inPoint;
			if (this.Children == null || this.Children.Count == 0)
			{
				return false;
			}
			bool result2 = true;
			for (int i = 0; i < this.Children.Count; i++)
			{
				if (!this.Children.Internal_GetItem(i).TryTransform(inPoint, out result))
				{
					result2 = false;
				}
				inPoint = result;
			}
			return result2;
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x000C4A04 File Offset: 0x000C3004
		public override Rect TransformBounds(Rect rect)
		{
			if (this.Children == null || this.Children.Count == 0)
			{
				return rect;
			}
			Rect rect2 = rect;
			for (int i = 0; i < this.Children.Count; i++)
			{
				rect2 = this.Children.Internal_GetItem(i).TransformBounds(rect2);
			}
			return rect2;
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x000C4A54 File Offset: 0x000C3054
		public override GeneralTransform Inverse
		{
			get
			{
				base.ReadPreamble();
				if (this.Children == null || this.Children.Count == 0)
				{
					return null;
				}
				GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
				for (int i = this.Children.Count - 1; i >= 0; i--)
				{
					GeneralTransform inverse = this.Children.Internal_GetItem(i).Inverse;
					if (inverse == null)
					{
						return null;
					}
					generalTransformGroup.Children.Add(inverse);
				}
				return generalTransformGroup;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x000C4AC0 File Offset: 0x000C30C0
		internal override Transform AffineTransform
		{
			[FriendAccessAllowed]
			get
			{
				if (this.Children == null || this.Children.Count == 0)
				{
					return null;
				}
				Matrix matrix = Matrix.Identity;
				foreach (GeneralTransform generalTransform in this.Children)
				{
					Transform affineTransform = generalTransform.AffineTransform;
					if (affineTransform != null)
					{
						matrix *= affineTransform.Value;
					}
				}
				return new MatrixTransform(matrix);
			}
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x000C4B44 File Offset: 0x000C3144
		public new GeneralTransformGroup Clone()
		{
			return (GeneralTransformGroup)base.Clone();
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x000C4B51 File Offset: 0x000C3151
		public new GeneralTransformGroup CloneCurrentValue()
		{
			return (GeneralTransformGroup)base.CloneCurrentValue();
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x000C4B5E File Offset: 0x000C315E
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x000C4B70 File Offset: 0x000C3170
		public GeneralTransformCollection Children
		{
			get
			{
				return (GeneralTransformCollection)base.GetValue(GeneralTransformGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(GeneralTransformGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x000C4B7E File Offset: 0x000C317E
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransformGroup();
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000C4B88 File Offset: 0x000C3188
		static GeneralTransformGroup()
		{
			Type typeFromHandle = typeof(GeneralTransformGroup);
			GeneralTransformGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(GeneralTransformCollection), typeFromHandle, new FreezableDefaultValueFactory(GeneralTransformCollection.Empty), null, null, false, null);
		}

		// Token: 0x04000E2D RID: 3629
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04000E2E RID: 3630
		internal static GeneralTransformCollection s_Children = GeneralTransformCollection.Empty;
	}
}
