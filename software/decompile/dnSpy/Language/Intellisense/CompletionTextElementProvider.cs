using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.Language.Intellisense;
using dnSpy.Contracts.Language.Intellisense.Classification;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002DA RID: 730
	internal sealed class CompletionTextElementProvider : ICompletionTextElementProvider, IDisposable
	{
		// Token: 0x06001944 RID: 6468 RVA: 0x00063EC8 File Offset: 0x000620C8
		public CompletionTextElementProvider(ITextClassifierAggregatorService textClassifierAggregatorService, IClassificationFormatMap classificationFormatMap, IContentTypeRegistryService contentTypeRegistryService)
		{
			if (textClassifierAggregatorService == null)
			{
				throw new ArgumentNullException("textClassifierAggregatorService");
			}
			this.textClassifierAggregatorService = textClassifierAggregatorService;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (contentTypeRegistryService == null)
			{
				throw new ArgumentNullException("contentTypeRegistryService");
			}
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.toClassifier = new Dictionary<IContentType, ITextClassifier>();
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00063F28 File Offset: 0x00062128
		private ITextClassifier GetTextClassifier(IContentType contentType)
		{
			ITextClassifier completionClassifier;
			if (!this.toClassifier.TryGetValue(contentType, out completionClassifier))
			{
				this.toClassifier.Add(contentType, completionClassifier = this.textClassifierAggregatorService.Create(contentType));
			}
			return completionClassifier;
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00063F60 File Offset: 0x00062160
		public FrameworkElement Create(CompletionSet completionSet, Completion completion, CompletionClassifierKind kind, bool colorize)
		{
			if (completionSet == null)
			{
				throw new ArgumentNullException("completionSet");
			}
			if (completion == null)
			{
				throw new ArgumentNullException("completion");
			}
			CompletionClassifierContext context;
			string defaultContentType;
			if (kind != CompletionClassifierKind.DisplayText)
			{
				if (kind != CompletionClassifierKind.Suffix)
				{
					throw new ArgumentOutOfRangeException("kind");
				}
				DsCompletion dsCompletion = completion as DsCompletion;
				string suffix = ((dsCompletion != null) ? dsCompletion.Suffix : null) ?? string.Empty;
				context = new CompletionSuffixClassifierContext(completionSet, completion, suffix, colorize);
				defaultContentType = "CompletionSuffix";
			}
			else
			{
				string inputText = completionSet.ApplicableTo.GetText(completionSet.ApplicableTo.TextBuffer.CurrentSnapshot);
				context = new CompletionDisplayTextClassifierContext(completionSet, completion, completion.DisplayText, inputText, colorize);
				defaultContentType = "CompletionDisplayText";
			}
			ICompletionSetContentTypeProvider completionSetContentTypeProvider = completionSet as ICompletionSetContentTypeProvider;
			IContentType contentType = (completionSetContentTypeProvider != null) ? completionSetContentTypeProvider.GetContentType(this.contentTypeRegistryService, kind) : null;
			if (contentType == null)
			{
				contentType = this.contentTypeRegistryService.GetContentType(defaultContentType);
			}
			ITextClassifier classifier = this.GetTextClassifier(contentType);
			return TextBlockFactory.Create(context.Text, this.classificationFormatMap.DefaultTextProperties, from a in classifier.GetTags(context)
			select new TextRunPropertiesAndSpan(a.Span, this.classificationFormatMap.GetTextProperties(a.ClassificationType)), TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize);
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00064068 File Offset: 0x00062268
		public void Dispose()
		{
			foreach (ITextClassifier textClassifier in this.toClassifier.Values)
			{
				IDisposable disposable = textClassifier as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			this.toClassifier.Clear();
		}

		// Token: 0x04000987 RID: 2439
		private readonly ITextClassifierAggregatorService textClassifierAggregatorService;

		// Token: 0x04000988 RID: 2440
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000989 RID: 2441
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400098A RID: 2442
		private readonly Dictionary<IContentType, ITextClassifier> toClassifier;
	}
}
