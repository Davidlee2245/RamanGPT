using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200071A RID: 1818
	[ContentProperty("Children")]
	public class ModelVisual3D : Visual3D, IAddChild
	{
		// Token: 0x06004685 RID: 18053 RVA: 0x00173249 File Offset: 0x00171849
		public ModelVisual3D()
		{
			this._children = new Visual3DCollection(this);
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x0017325D File Offset: 0x0017185D
		protected sealed override Visual3D GetVisual3DChild(int index)
		{
			return this._children[index];
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06004687 RID: 18055 RVA: 0x0017326B File Offset: 0x0017186B
		protected sealed override int Visual3DChildrenCount
		{
			get
			{
				return this._children.Count;
			}
		}

		// Token: 0x06004688 RID: 18056 RVA: 0x00173278 File Offset: 0x00171878
		void IAddChild.AddChild(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Visual3D visual3D = value as Visual3D;
			if (visual3D == null)
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					typeof(Visual3D).Name
				}));
			}
			this.Children.Add(visual3D);
		}

		// Token: 0x06004689 RID: 18057 RVA: 0x001732F0 File Offset: 0x001718F0
		void IAddChild.AddText(string text)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (!char.IsWhiteSpace(text[i]))
				{
					throw new InvalidOperationException(SR.Get("AddText_Invalid", new object[]
					{
						base.GetType().Name
					}));
				}
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x00173342 File Offset: 0x00171942
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public Visual3DCollection Children
		{
			get
			{
				base.VerifyAPIReadOnly();
				return this._children;
			}
		}

		// Token: 0x0600468B RID: 18059 RVA: 0x00173350 File Offset: 0x00171950
		private static void ContentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ModelVisual3D modelVisual3D = (ModelVisual3D)d;
			if (!e.IsASubPropertyChange)
			{
				modelVisual3D.Visual3DModel = (Model3D)e.NewValue;
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x0017337F File Offset: 0x0017197F
		// (set) Token: 0x0600468D RID: 18061 RVA: 0x00173391 File Offset: 0x00171991
		public Model3D Content
		{
			get
			{
				return (Model3D)base.GetValue(ModelVisual3D.ContentProperty);
			}
			set
			{
				base.SetValue(ModelVisual3D.ContentProperty, value);
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x0017339F File Offset: 0x0017199F
		// (set) Token: 0x0600468F RID: 18063 RVA: 0x001733B1 File Offset: 0x001719B1
		public new Transform3D Transform
		{
			get
			{
				return (Transform3D)base.GetValue(ModelVisual3D.TransformProperty);
			}
			set
			{
				base.SetValue(ModelVisual3D.TransformProperty, value);
			}
		}

		// Token: 0x04002C33 RID: 11315
		public static readonly DependencyProperty ContentProperty = DependencyProperty.Register("Content", typeof(Model3D), typeof(ModelVisual3D), new PropertyMetadata(new PropertyChangedCallback(ModelVisual3D.ContentPropertyChanged)), (object <p0>) => MediaContext.CurrentMediaContext.WriteAccessEnabled);

		// Token: 0x04002C34 RID: 11316
		public new static readonly DependencyProperty TransformProperty = Visual3D.TransformProperty;

		// Token: 0x04002C35 RID: 11317
		private readonly Visual3DCollection _children;
	}
}
