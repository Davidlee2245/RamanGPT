using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x0200063C RID: 1596
	internal sealed class CodeToolTipProvider : ICodeToolTipProvider
	{
		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x000C4F82 File Offset: 0x000C3182
		// (set) Token: 0x060030A7 RID: 12455 RVA: 0x000C4F8A File Offset: 0x000C318A
		public ImageReference? Image { get; set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x000C4F93 File Offset: 0x000C3193
		public ICodeToolTipWriter Output
		{
			get
			{
				return this.writers[this.writers.Count - 1];
			}
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000C4FB0 File Offset: 0x000C31B0
		public CodeToolTipProvider(IWpfTextView wpfTextView, IDotNetImageService dotNetImageService, IClassificationFormatMap classificationFormatMap, IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService, bool syntaxHighlight)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (dotNetImageService == null)
			{
				throw new ArgumentNullException("dotNetImageService");
			}
			this.dotNetImageService = dotNetImageService;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.themeClassificationTypeService = themeClassificationTypeService;
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.syntaxHighlight = syntaxHighlight;
			this.writers = new List<CodeToolTipWriter>();
			this.CreateNewOutput();
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x000C5050 File Offset: 0x000C3250
		public object Create()
		{
			StackPanel res = new StackPanel
			{
				Orientation = Orientation.Vertical
			};
			Grid sigGrid = new Grid();
			sigGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			sigGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			res.Children.Add(sigGrid);
			for (int i = 1; i < this.writers.Count; i++)
			{
				CodeToolTipWriter output = this.writers[i];
				if (!output.IsEmpty)
				{
					res.Children.Add(output.Create());
				}
			}
			if (this.Image != null)
			{
				DsImage img = new DsImage
				{
					ImageReference = this.Image.Value,
					Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
					VerticalAlignment = VerticalAlignment.Top,
					HorizontalAlignment = HorizontalAlignment.Left
				};
				Grid.SetColumn(img, 0);
				sigGrid.Children.Add(img);
			}
			UIElement sig = this.writers[0].Create();
			Grid.SetColumn(sig, 1);
			sigGrid.Children.Add(sig);
			return res;
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x000C51A4 File Offset: 0x000C33A4
		public ICodeToolTipWriter CreateNewOutput()
		{
			this.writers.Add(new CodeToolTipWriter(this.classificationFormatMap, this.themeClassificationTypeService, this.classificationTypeRegistryService, this.syntaxHighlight));
			return this.writers[this.writers.Count - 1];
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x000C51F1 File Offset: 0x000C33F1
		public void SetImage(object @ref)
		{
			this.Image = this.TryGetImageReference(@ref);
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x000C5200 File Offset: 0x000C3400
		private ImageReference? TryGetImageReference(object @ref)
		{
			TypeDef td = @ref as TypeDef;
			if (td != null)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReference(td));
			}
			MethodDef md = @ref as MethodDef;
			if (md != null)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReference(md));
			}
			PropertyDef pd = @ref as PropertyDef;
			if (pd != null)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReference(pd));
			}
			EventDef ed = @ref as EventDef;
			if (ed != null)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReference(ed));
			}
			FieldDef fd = @ref as FieldDef;
			if (fd != null)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReference(fd));
			}
			if (@ref is NamespaceReference)
			{
				return new ImageReference?(this.dotNetImageService.GetNamespaceImageReference());
			}
			if (@ref is GenericParam)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReferenceGenericParameter());
			}
			if (@ref is Local || @ref is SourceLocal)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReferenceLocal());
			}
			if (@ref is Parameter || @ref is SourceParameter)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReferenceParameter());
			}
			if (@ref is IType)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReferenceType());
			}
			if (@ref is IMethod && ((IMethod)@ref).IsMethod)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReferenceMethod());
			}
			if (@ref is IField && ((IField)@ref).IsField)
			{
				return new ImageReference?(this.dotNetImageService.GetImageReferenceField());
			}
			return null;
		}

		// Token: 0x040012A0 RID: 4768
		private readonly List<CodeToolTipWriter> writers;

		// Token: 0x040012A1 RID: 4769
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040012A2 RID: 4770
		private readonly IDotNetImageService dotNetImageService;

		// Token: 0x040012A3 RID: 4771
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040012A4 RID: 4772
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040012A5 RID: 4773
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x040012A6 RID: 4774
		private readonly bool syntaxHighlight;
	}
}
