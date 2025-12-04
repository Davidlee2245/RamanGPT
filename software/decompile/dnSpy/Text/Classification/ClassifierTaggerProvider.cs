using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B4 RID: 436
	[Export(typeof(ITaggerProvider))]
	[TagType(typeof(ClassificationTag))]
	[ContentType("any")]
	internal sealed class ClassifierTaggerProvider : ITaggerProvider
	{
		// Token: 0x06000EA3 RID: 3747 RVA: 0x00041EE5 File Offset: 0x000400E5
		[ImportingConstructor]
		private ClassifierTaggerProvider(IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<IClassifierProvider, INamedContentTypeMetadata>> classifierProviders)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.classifierProviders = classifierProviders.ToArray<Lazy<IClassifierProvider, INamedContentTypeMetadata>>();
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00041F00 File Offset: 0x00040100
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			IClassifier[] classifiers = this.GetClassifiers(buffer).ToArray<IClassifier>();
			if (classifiers.Length != 0)
			{
				return new ClassifierTagger(classifiers) as ITagger<T>;
			}
			return null;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00041F39 File Offset: 0x00040139
		private IEnumerable<IClassifier> GetClassifiers(ITextBuffer buffer)
		{
			IContentType bufferContentType = buffer.ContentType;
			foreach (Lazy<IClassifierProvider, INamedContentTypeMetadata> info in this.classifierProviders)
			{
				foreach (string ct in info.Metadata.ContentTypes)
				{
					if (bufferContentType.IsOfType(ct))
					{
						IClassifier classifier = info.Value.GetClassifier(buffer);
						if (classifier != null)
						{
							yield return classifier;
							break;
						}
						break;
					}
				}
				IEnumerator<string> enumerator = null;
			}
			Lazy<IClassifierProvider, INamedContentTypeMetadata>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x04000527 RID: 1319
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x04000528 RID: 1320
		private readonly Lazy<IClassifierProvider, INamedContentTypeMetadata>[] classifierProviders;
	}
}
