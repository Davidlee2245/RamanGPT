using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Language.Intellisense;
using dnSpy.Contracts.MVVM;
using Microsoft.VisualStudio.Language.Intellisense;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002DC RID: 732
	internal sealed class CompletionVM : ViewModelBase
	{
		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x00064137 File Offset: 0x00062337
		public object ImageUIObject { get; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x0006413F File Offset: 0x0006233F
		public object DisplayTextObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x00064142 File Offset: 0x00062342
		public object SuffixObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x00064145 File Offset: 0x00062345
		public Completion Completion { get; }

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x00064150 File Offset: 0x00062350
		public IEnumerable<CompletionIconVM> AttributeIcons
		{
			get
			{
				IEnumerable<CompletionIconVM> result;
				if ((result = this.attributeIcons) == null)
				{
					result = (this.attributeIcons = this.CreateAttributeIcons());
				}
				return result;
			}
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00064178 File Offset: 0x00062378
		public CompletionVM(Completion completion)
		{
			if (completion == null)
			{
				throw new ArgumentNullException("completion");
			}
			this.Completion = completion;
			this.Completion.Properties.AddProperty(typeof(CompletionVM), this);
			this.ImageUIObject = CompletionVM.CreateImageUIObject(completion);
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x000641C8 File Offset: 0x000623C8
		private static object CreateImageUIObject(Completion completion)
		{
			DsCompletion dsCompletion = completion as DsCompletion;
			if (dsCompletion == null)
			{
				ImageSource iconSource = completion.IconSource;
				if (iconSource == null)
				{
					return null;
				}
				return new Image
				{
					Width = 16.0,
					Height = 16.0,
					Source = iconSource
				};
			}
			else
			{
				ImageReference imageReference = dsCompletion.ImageReference;
				if (imageReference.IsDefault)
				{
					return null;
				}
				return new DsImage
				{
					ImageReference = imageReference
				};
			}
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00064234 File Offset: 0x00062434
		private static object CreateImageUIObject(CompletionIcon icon)
		{
			DsCompletionIcon dsIcon = icon as DsCompletionIcon;
			if (dsIcon == null)
			{
				ImageSource iconSource = icon.IconSource;
				if (iconSource == null)
				{
					return null;
				}
				return new Image
				{
					Width = 16.0,
					Height = 16.0,
					Source = iconSource
				};
			}
			else
			{
				ImageReference imageReference = dsIcon.ImageReference;
				if (imageReference.IsDefault)
				{
					return null;
				}
				DsImage image = new DsImage
				{
					ImageReference = imageReference
				};
				if (!dsIcon.ThemeImage)
				{
					DsImage.SetBackgroundColor(image, null);
					DsImage.SetBackgroundBrush(image, null);
				}
				return image;
			}
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x000642C4 File Offset: 0x000624C4
		public static CompletionVM TryGet(Completion completion)
		{
			if (completion == null)
			{
				return null;
			}
			CompletionVM vm;
			if (completion.Properties.TryGetProperty<CompletionVM>(typeof(CompletionVM), out vm))
			{
				return vm;
			}
			return null;
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x000642F4 File Offset: 0x000624F4
		private IEnumerable<CompletionIconVM> CreateAttributeIcons()
		{
			Completion2 completion = this.Completion as Completion2;
			IEnumerable<CompletionIcon> icons = (completion != null) ? completion.AttributeIcons : null;
			if (icons == null)
			{
				return Array.Empty<CompletionIconVM>();
			}
			List<CompletionIconVM> list = new List<CompletionIconVM>();
			foreach (CompletionIcon icon in icons)
			{
				object imageUIObject = CompletionVM.CreateImageUIObject(icon);
				if (imageUIObject != null)
				{
					list.Add(new CompletionIconVM(imageUIObject));
				}
			}
			return list;
		}

		// Token: 0x04000990 RID: 2448
		private IEnumerable<CompletionIconVM> attributeIcons;
	}
}
