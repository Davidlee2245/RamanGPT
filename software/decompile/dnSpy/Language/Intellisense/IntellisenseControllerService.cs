using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E7 RID: 743
	[Export(typeof(ITextViewConnectionListener))]
	[ContentType("any")]
	[TextViewRole("EDITABLE")]
	[TextViewRole("EMBEDDED_PEEK_TEXT_VIEW")]
	[TextViewRole("dnSpy-CanHaveIntellisenseControllers")]
	internal sealed class IntellisenseControllerService : ITextViewConnectionListener
	{
		// Token: 0x0600197F RID: 6527 RVA: 0x000648EE File Offset: 0x00062AEE
		[ImportingConstructor]
		private IntellisenseControllerService([ImportMany] IEnumerable<Lazy<IIntellisenseControllerProvider, IContentTypeMetadata>> intellisenseControllerProviders)
		{
			this.intellisenseControllerProviders = intellisenseControllerProviders.ToArray<Lazy<IIntellisenseControllerProvider, IContentTypeMetadata>>();
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00064904 File Offset: 0x00062B04
		private IntellisenseControllerService.TextViewState GetTextViewState(ITextView textView)
		{
			return textView.Properties.GetOrCreateSingletonProperty<IntellisenseControllerService.TextViewState>(typeof(IntellisenseControllerService.TextViewState), () => new IntellisenseControllerService.TextViewState(textView, this.intellisenseControllerProviders));
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0006494B File Offset: 0x00062B4B
		public void SubjectBuffersConnected(ITextView textView, ConnectionReason reason, IReadOnlyCollection<ITextBuffer> subjectBuffers)
		{
			if (textView.IsClosed)
			{
				return;
			}
			this.GetTextViewState(textView).SubjectBuffersConnected(reason, subjectBuffers);
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x00064964 File Offset: 0x00062B64
		public void SubjectBuffersDisconnected(ITextView textView, ConnectionReason reason, IReadOnlyCollection<ITextBuffer> subjectBuffers)
		{
			this.GetTextViewState(textView).SubjectBuffersDisconnected(reason, subjectBuffers);
		}

		// Token: 0x0400099E RID: 2462
		private readonly Lazy<IIntellisenseControllerProvider, IContentTypeMetadata>[] intellisenseControllerProviders;

		// Token: 0x02000A00 RID: 2560
		private sealed class TextViewState
		{
			// Token: 0x06004102 RID: 16642 RVA: 0x000F2724 File Offset: 0x000F0924
			public TextViewState(ITextView textView, Lazy<IIntellisenseControllerProvider, IContentTypeMetadata>[] intellisenseControllerProviders)
			{
				this.textView = textView;
				this.controllerInfos = (from a in intellisenseControllerProviders
				select new IntellisenseControllerService.ControllerInfo(a)).ToArray<IntellisenseControllerService.ControllerInfo>();
				textView.Closed += this.TextView_Closed;
			}

			// Token: 0x06004103 RID: 16643 RVA: 0x000F2780 File Offset: 0x000F0980
			public void SubjectBuffersConnected(ConnectionReason reason, IReadOnlyCollection<ITextBuffer> subjectBuffers)
			{
				List<ITextBuffer> filteredBuffers = new List<ITextBuffer>(subjectBuffers.Count);
				foreach (IntellisenseControllerService.ControllerInfo info in this.controllerInfos)
				{
					info.FilterBuffers(subjectBuffers, filteredBuffers);
					if (filteredBuffers.Count != 0)
					{
						if (info.Controller == null)
						{
							info.Controller = info.Lazy.Value.TryCreateIntellisenseController(this.textView, filteredBuffers);
						}
						else
						{
							foreach (ITextBuffer buffer in filteredBuffers)
							{
								info.Controller.ConnectSubjectBuffer(buffer);
							}
						}
					}
				}
			}

			// Token: 0x06004104 RID: 16644 RVA: 0x000F2834 File Offset: 0x000F0A34
			public void SubjectBuffersDisconnected(ConnectionReason reason, IReadOnlyCollection<ITextBuffer> subjectBuffers)
			{
				List<ITextBuffer> filteredBuffers = new List<ITextBuffer>(subjectBuffers.Count);
				foreach (IntellisenseControllerService.ControllerInfo info in this.controllerInfos)
				{
					if (info.Controller != null)
					{
						info.FilterBuffers(subjectBuffers, filteredBuffers);
						if (filteredBuffers.Count != 0)
						{
							foreach (ITextBuffer buffer in filteredBuffers)
							{
								info.Controller.DisconnectSubjectBuffer(buffer);
							}
						}
					}
				}
			}

			// Token: 0x06004105 RID: 16645 RVA: 0x000F28C8 File Offset: 0x000F0AC8
			private void TextView_Closed(object sender, EventArgs e)
			{
				IntellisenseControllerService.ControllerInfo[] array = this.controllerInfos;
				for (int i = 0; i < array.Length; i++)
				{
					IIntellisenseController controller = array[i].Controller;
					if (controller != null)
					{
						controller.Detach(this.textView);
					}
				}
				this.textView.Closed -= this.TextView_Closed;
			}

			// Token: 0x04001B55 RID: 6997
			private readonly ITextView textView;

			// Token: 0x04001B56 RID: 6998
			private readonly IntellisenseControllerService.ControllerInfo[] controllerInfos;
		}

		// Token: 0x02000A01 RID: 2561
		private sealed class ControllerInfo
		{
			// Token: 0x17001118 RID: 4376
			// (get) Token: 0x06004106 RID: 16646 RVA: 0x000F291A File Offset: 0x000F0B1A
			public Lazy<IIntellisenseControllerProvider, IContentTypeMetadata> Lazy { get; }

			// Token: 0x17001119 RID: 4377
			// (get) Token: 0x06004107 RID: 16647 RVA: 0x000F2922 File Offset: 0x000F0B22
			// (set) Token: 0x06004108 RID: 16648 RVA: 0x000F292A File Offset: 0x000F0B2A
			public IIntellisenseController Controller { get; set; }

			// Token: 0x06004109 RID: 16649 RVA: 0x000F2933 File Offset: 0x000F0B33
			public ControllerInfo(Lazy<IIntellisenseControllerProvider, IContentTypeMetadata> lazy)
			{
				this.Lazy = lazy;
			}

			// Token: 0x0600410A RID: 16650 RVA: 0x000F2944 File Offset: 0x000F0B44
			public List<ITextBuffer> FilterBuffers(IReadOnlyCollection<ITextBuffer> buffers, List<ITextBuffer> filteredBuffers)
			{
				filteredBuffers.Clear();
				foreach (ITextBuffer buffer in buffers)
				{
					if (buffer.ContentType.IsOfAnyType(this.Lazy.Metadata.ContentTypes))
					{
						filteredBuffers.Add(buffer);
					}
				}
				return filteredBuffers;
			}
		}
	}
}
