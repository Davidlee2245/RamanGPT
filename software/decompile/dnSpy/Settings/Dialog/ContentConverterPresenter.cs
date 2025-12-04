using System;
using System.Windows;
using System.Windows.Controls;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001FE RID: 510
	internal sealed class ContentConverterPresenter : ContentPresenter
	{
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0004BA7F File Offset: 0x00049C7F
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0004BA8C File Offset: 0x00049C8C
		public object OwnerControl
		{
			get
			{
				return base.GetValue(ContentConverterPresenter.OwnerControlProperty);
			}
			set
			{
				base.SetValue(ContentConverterPresenter.OwnerControlProperty, value);
			}
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0004BA9A File Offset: 0x00049C9A
		private static void OwnerControlPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentConverterPresenter)d).UpdateContent();
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x0004BAA7 File Offset: 0x00049CA7
		// (set) Token: 0x06001131 RID: 4401 RVA: 0x0004BAB9 File Offset: 0x00049CB9
		public IContentConverter ContentConverter
		{
			get
			{
				return (IContentConverter)base.GetValue(ContentConverterPresenter.ContentConverterProperty);
			}
			set
			{
				base.SetValue(ContentConverterPresenter.ContentConverterProperty, value);
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0004BAC7 File Offset: 0x00049CC7
		private static void ContentConverterPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentConverterPresenter)d).UpdateContent();
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x0004BAD4 File Offset: 0x00049CD4
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x0004BAE6 File Offset: 0x00049CE6
		public int ContentConverterVersion
		{
			get
			{
				return (int)base.GetValue(ContentConverterPresenter.ContentConverterVersionProperty);
			}
			set
			{
				base.SetValue(ContentConverterPresenter.ContentConverterVersionProperty, value);
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0004BAF9 File Offset: 0x00049CF9
		private static void ContentConverterVersionPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentConverterPresenter)d).UpdateContent();
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0004BB06 File Offset: 0x00049D06
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x0004BB13 File Offset: 0x00049D13
		public object Text
		{
			get
			{
				return base.GetValue(ContentConverterPresenter.TextProperty);
			}
			set
			{
				base.SetValue(ContentConverterPresenter.TextProperty, value);
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0004BB21 File Offset: 0x00049D21
		private static void TextPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentConverterPresenter)d).UpdateContent(e.NewValue);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0004BB35 File Offset: 0x00049D35
		private void UpdateContent()
		{
			this.UpdateContent(this.Text);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0004BB43 File Offset: 0x00049D43
		private void UpdateContent(object value)
		{
			base.Content = this.CreateContent(value);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0004BB54 File Offset: 0x00049D54
		private object CreateContent(object value)
		{
			object ownerControl = this.OwnerControl;
			if (ownerControl == null)
			{
				return value;
			}
			IContentConverter converter = this.ContentConverter;
			if (converter == null)
			{
				return value;
			}
			return converter.Convert(value, ownerControl);
		}

		// Token: 0x04000744 RID: 1860
		public static readonly DependencyProperty OwnerControlProperty = DependencyProperty.Register("OwnerControl", typeof(object), typeof(ContentConverterPresenter), new UIPropertyMetadata(null, new PropertyChangedCallback(ContentConverterPresenter.OwnerControlPropertyChangedCallback)));

		// Token: 0x04000745 RID: 1861
		public static readonly DependencyProperty ContentConverterProperty = DependencyProperty.Register("ContentConverter", typeof(IContentConverter), typeof(ContentConverterPresenter), new UIPropertyMetadata(null, new PropertyChangedCallback(ContentConverterPresenter.ContentConverterPropertyChangedCallback)));

		// Token: 0x04000746 RID: 1862
		public static readonly DependencyProperty ContentConverterVersionProperty = DependencyProperty.Register("ContentConverterVersion", typeof(int), typeof(ContentConverterPresenter), new UIPropertyMetadata(-1, new PropertyChangedCallback(ContentConverterPresenter.ContentConverterVersionPropertyChangedCallback)));

		// Token: 0x04000747 RID: 1863
		public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(object), typeof(ContentConverterPresenter), new UIPropertyMetadata(null, new PropertyChangedCallback(ContentConverterPresenter.TextPropertyChangedCallback)));
	}
}
