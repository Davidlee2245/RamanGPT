using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000344 RID: 836
	[Export(typeof(HexTaggerFactory))]
	internal sealed class HexTaggerFactory
	{
		// Token: 0x06001CA9 RID: 7337 RVA: 0x00070475 File Offset: 0x0006E675
		[ImportingConstructor]
		private HexTaggerFactory([ImportMany] IEnumerable<Lazy<HexTaggerProvider, INamedTaggerMetadata>> hexBufferTaggerProviders, [ImportMany] IEnumerable<Lazy<HexViewTaggerProvider, IViewTaggerMetadata>> hexViewTaggerProviders)
		{
			this.hexBufferTaggerProviders = hexBufferTaggerProviders.ToArray<Lazy<HexTaggerProvider, INamedTaggerMetadata>>();
			this.hexViewTaggerProviders = hexViewTaggerProviders.ToArray<Lazy<HexViewTaggerProvider, IViewTaggerMetadata>>();
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00070495 File Offset: 0x0006E695
		public IEnumerable<IHexTagger<T>> Create<T>(HexView hexView, HexBuffer buffer) where T : HexTag
		{
			foreach (IHexTagger<T> t in this.Create<T>(buffer))
			{
				yield return t;
			}
			IEnumerator<IHexTagger<T>> enumerator = null;
			Type type = typeof(T);
			foreach (Lazy<HexViewTaggerProvider, IViewTaggerMetadata> info in this.hexViewTaggerProviders)
			{
				if ((info.Metadata.TextViewRoles == null || hexView.Roles.ContainsAny(info.Metadata.TextViewRoles)) && HexTaggerFactory.CanCreateTagger(type, info.Metadata.TagTypes))
				{
					IHexTagger<T> tagger = info.Value.CreateTagger<T>(hexView, buffer);
					if (tagger != null)
					{
						yield return tagger;
					}
				}
			}
			Lazy<HexViewTaggerProvider, IViewTaggerMetadata>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x000704B3 File Offset: 0x0006E6B3
		public IEnumerable<IHexTagger<T>> Create<T>(HexBuffer buffer) where T : HexTag
		{
			Type type = typeof(T);
			foreach (Lazy<HexTaggerProvider, INamedTaggerMetadata> info in this.hexBufferTaggerProviders)
			{
				if (HexTaggerFactory.CanCreateTagger(type, info.Metadata.TagTypes))
				{
					IHexTagger<T> tagger = info.Value.CreateTagger<T>(buffer);
					if (tagger != null)
					{
						yield return tagger;
					}
				}
			}
			Lazy<HexTaggerProvider, INamedTaggerMetadata>[] array = null;
			yield break;
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x000704CC File Offset: 0x0006E6CC
		private static bool CanCreateTagger(Type type, IEnumerable<Type> types)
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

		// Token: 0x04000AA7 RID: 2727
		private readonly Lazy<HexTaggerProvider, INamedTaggerMetadata>[] hexBufferTaggerProviders;

		// Token: 0x04000AA8 RID: 2728
		private readonly Lazy<HexViewTaggerProvider, IViewTaggerMetadata>[] hexViewTaggerProviders;
	}
}
