using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000171 RID: 369
	internal sealed class UriTagger : ITagger<IUrlTag>
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06000C12 RID: 3090 RVA: 0x00037C28 File Offset: 0x00035E28
		// (remove) Token: 0x06000C13 RID: 3091 RVA: 0x00037C60 File Offset: 0x00035E60
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000C14 RID: 3092 RVA: 0x00037C98 File Offset: 0x00035E98
		public UriTagger(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.maxLineLength = textView.Options.GetOptionValue<int>(DefaultOptions.LongBufferLineThresholdId);
			textView.Closed += this.TextView_Closed;
			textView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateOptions();
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00037D06 File Offset: 0x00035F06
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			this.UpdateOptions();
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00037D10 File Offset: 0x00035F10
		private void UpdateOptions()
		{
			bool newValue = this.textView.Options.GetOptionValue<bool>(DefaultTextViewOptions.DisplayUrlsAsHyperlinksId);
			if (newValue == this.enableLinks)
			{
				return;
			}
			this.enableLinks = newValue;
			ITextSnapshot snapshot = this.textView.TextSnapshot;
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new SnapshotSpanEventArgs(new SnapshotSpan(snapshot, 0, snapshot.Length)));
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00037D73 File Offset: 0x00035F73
		public IEnumerable<ITagSpan<IUrlTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (!this.enableLinks)
			{
				yield break;
			}
			ITextSnapshotLine line = null;
			foreach (SnapshotSpan span in spans)
			{
				int pos = span.Start;
				if (line == null || line.ExtentIncludingLineBreak.End.Position <= pos)
				{
					do
					{
						if (line != null && line.ExtentIncludingLineBreak.End.Position == pos)
						{
							if (line.Snapshot.LineCount == line.LineNumber + 1)
							{
								break;
							}
							line = line.Snapshot.GetLineFromLineNumber(line.LineNumber + 1);
						}
						else
						{
							line = span.Snapshot.GetLineFromPosition(pos);
						}
						if (line.Length != 0 && line.Length <= this.maxLineLength)
						{
							string lineText = line.GetText();
							UriFinder uriFinder = new UriFinder(lineText);
							for (;;)
							{
								Span? res = uriFinder.GetNext();
								if (res == null || res.Value.Length == 0)
								{
									break;
								}
								int start = line.Start.Position + res.Value.Start;
								if (start + res.Value.Length > line.Snapshot.Length)
								{
									break;
								}
								SnapshotSpan uriSpan = new SnapshotSpan(line.Snapshot, start, res.Value.Length);
								Uri uri = UriTagger.TryCreateUri(uriSpan.GetText());
								if (uri != null)
								{
									yield return new TagSpan<IUrlTag>(uriSpan, new UrlTag(uri));
								}
							}
							uriFinder = default(UriFinder);
						}
						pos = line.ExtentIncludingLineBreak.End;
					}
					while (pos < span.End);
					span = default(SnapshotSpan);
				}
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00037D8C File Offset: 0x00035F8C
		private static Uri TryCreateUri(string text)
		{
			try
			{
				return new Uri(text, UriKind.RelativeOrAbsolute);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00037DBC File Offset: 0x00035FBC
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.textView.Closed -= this.TextView_Closed;
			this.textView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x04000436 RID: 1078
		private readonly ITextView textView;

		// Token: 0x04000437 RID: 1079
		private readonly int maxLineLength;

		// Token: 0x04000438 RID: 1080
		private bool enableLinks;
	}
}
