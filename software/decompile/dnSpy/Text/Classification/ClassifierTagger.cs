using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B3 RID: 435
	internal sealed class ClassifierTagger : ITagger<ClassificationTag>, IDisposable
	{
		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06000E9D RID: 3741 RVA: 0x00041DB0 File Offset: 0x0003FFB0
		// (remove) Token: 0x06000E9E RID: 3742 RVA: 0x00041DE8 File Offset: 0x0003FFE8
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000E9F RID: 3743 RVA: 0x00041E20 File Offset: 0x00040020
		public ClassifierTagger(IClassifier[] classifiers)
		{
			if (classifiers == null)
			{
				throw new ArgumentNullException("classifiers");
			}
			this.classifiers = classifiers;
			for (int i = 0; i < classifiers.Length; i++)
			{
				classifiers[i].ClassificationChanged += this.Classifier_ClassificationChanged;
			}
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00041E6D File Offset: 0x0004006D
		public IEnumerable<ITagSpan<ClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			foreach (IClassifier classifier in this.classifiers)
			{
				foreach (SnapshotSpan span in spans)
				{
					IList<ClassificationSpan> cspans = classifier.GetClassificationSpans(span);
					foreach (ClassificationSpan cspan in cspans)
					{
						yield return new TagSpan<ClassificationTag>(cspan.Span, new ClassificationTag(cspan.ClassificationType));
					}
					IEnumerator<ClassificationSpan> enumerator2 = null;
				}
				IEnumerator<SnapshotSpan> enumerator = null;
				classifier = null;
			}
			IClassifier[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00041E84 File Offset: 0x00040084
		private void Classifier_ClassificationChanged(object sender, ClassificationChangedEventArgs e)
		{
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new SnapshotSpanEventArgs(e.ChangeSpan));
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00041EA4 File Offset: 0x000400A4
		public void Dispose()
		{
			IClassifier[] array = this.classifiers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ClassificationChanged -= this.Classifier_ClassificationChanged;
			}
			this.classifiers = Array.Empty<IClassifier>();
		}

		// Token: 0x04000525 RID: 1317
		private IClassifier[] classifiers;
	}
}
