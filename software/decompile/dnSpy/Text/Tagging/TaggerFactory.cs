using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Tagging
{
	// Token: 0x02000050 RID: 80
	[Export(typeof(ITaggerFactory))]
	internal sealed class TaggerFactory : ITaggerFactory
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x00010507 File Offset: 0x0000E707
		[ImportingConstructor]
		private TaggerFactory([ImportMany] IEnumerable<Lazy<ITaggerProvider, INamedTaggerMetadata>> textBufferTaggerProviders, [ImportMany] IEnumerable<Lazy<IViewTaggerProvider, IViewTaggerMetadata>> textViewTaggerProviders)
		{
			this.textBufferTaggerProviders = textBufferTaggerProviders.ToArray<Lazy<ITaggerProvider, INamedTaggerMetadata>>();
			this.textViewTaggerProviders = textViewTaggerProviders.ToArray<Lazy<IViewTaggerProvider, IViewTaggerMetadata>>();
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010527 File Offset: 0x0000E727
		public IEnumerable<ITagger<T>> Create<T>(ITextView textView, ITextBuffer textBuffer, IContentType contentType) where T : ITag
		{
			foreach (ITagger<T> t in this.Create<T>(textBuffer, contentType))
			{
				yield return t;
			}
			IEnumerator<ITagger<T>> enumerator = null;
			Type type = typeof(T);
			foreach (Lazy<IViewTaggerProvider, IViewTaggerMetadata> info in this.textViewTaggerProviders)
			{
				if ((info.Metadata.TextViewRoles == null || textView.Roles.ContainsAny(info.Metadata.TextViewRoles)) && TaggerFactory.CanCreateTagger(contentType, type, info.Metadata.ContentTypes, info.Metadata.TagTypes))
				{
					ITagger<T> tagger = info.Value.CreateTagger<T>(textView, textBuffer);
					if (tagger != null)
					{
						yield return tagger;
					}
				}
			}
			Lazy<IViewTaggerProvider, IViewTaggerMetadata>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001054C File Offset: 0x0000E74C
		public IEnumerable<ITagger<T>> Create<T>(ITextBuffer textBuffer, IContentType contentType) where T : ITag
		{
			Type type = typeof(T);
			foreach (Lazy<ITaggerProvider, INamedTaggerMetadata> info in this.textBufferTaggerProviders)
			{
				if (TaggerFactory.CanCreateTagger(contentType, type, info.Metadata.ContentTypes, info.Metadata.TagTypes))
				{
					ITagger<T> tagger = info.Value.CreateTagger<T>(textBuffer);
					if (tagger != null)
					{
						yield return tagger;
					}
				}
			}
			Lazy<ITaggerProvider, INamedTaggerMetadata>[] array = null;
			yield break;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001056C File Offset: 0x0000E76C
		private static bool CanCreateTagger(IContentType contentType, Type type, IEnumerable<string> contentTypes, IEnumerable<Type> types)
		{
			foreach (string ct in contentTypes)
			{
				if (contentType.IsOfType(ct))
				{
					foreach (Type t in types)
					{
						if (type.IsAssignableFrom(t))
						{
							return true;
						}
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x040000FC RID: 252
		private readonly Lazy<ITaggerProvider, INamedTaggerMetadata>[] textBufferTaggerProviders;

		// Token: 0x040000FD RID: 253
		private readonly Lazy<IViewTaggerProvider, IViewTaggerMetadata>[] textViewTaggerProviders;
	}
}
