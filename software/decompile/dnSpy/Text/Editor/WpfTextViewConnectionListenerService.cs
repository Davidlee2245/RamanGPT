using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000179 RID: 377
	internal sealed class WpfTextViewConnectionListenerService
	{
		// Token: 0x06000CBF RID: 3263 RVA: 0x0003B05C File Offset: 0x0003925C
		public WpfTextViewConnectionListenerService(IWpfTextView wpfTextView, Lazy<IWpfTextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>[] wpfTextViewConnectionListeners, Lazy<ITextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>[] textViewConnectionListeners)
		{
			if (wpfTextViewConnectionListeners == null)
			{
				throw new ArgumentNullException("wpfTextViewConnectionListeners");
			}
			IWpfTextView wpfTextView2 = wpfTextView;
			if (wpfTextView2 == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView2;
			List<WpfTextViewConnectionListenerService.ListenerInfo> list = new List<WpfTextViewConnectionListenerService.ListenerInfo>();
			list.AddRange(from a in wpfTextViewConnectionListeners
			where wpfTextView.Roles.ContainsAny(a.Metadata.TextViewRoles)
			select new WpfTextViewConnectionListenerService.WpfTextViewListenerInfo(a));
			list.AddRange(from a in textViewConnectionListeners
			where wpfTextView.Roles.ContainsAny(a.Metadata.TextViewRoles)
			select new WpfTextViewConnectionListenerService.TextViewListenerInfo(a));
			this.listenerInfos = list.ToArray();
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
			this.InitializeListeners();
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0003B168 File Offset: 0x00039368
		private void InitializeListeners()
		{
			ITextBuffer buffer = this.wpfTextView.TextBuffer;
			IContentType contentType = this.wpfTextView.TextDataModel.ContentType;
			foreach (WpfTextViewConnectionListenerService.ListenerInfo info in this.listenerInfos)
			{
				if (contentType.IsOfAnyType(info.Metadata.ContentTypes))
				{
					info.Buffers.Add(buffer);
					info.SubjectBuffersConnected(this.wpfTextView, ConnectionReason.TextViewLifetime, info.Buffers);
				}
			}
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0003B1E4 File Offset: 0x000393E4
		private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			ITextBuffer buffer = this.wpfTextView.TextBuffer;
			Collection<ITextBuffer> coll = new Collection<ITextBuffer>
			{
				buffer
			};
			foreach (WpfTextViewConnectionListenerService.ListenerInfo info in this.listenerInfos)
			{
				bool isBefore = e.BeforeContentType.IsOfAnyType(info.Metadata.ContentTypes);
				bool isAfter = e.AfterContentType.IsOfAnyType(info.Metadata.ContentTypes);
				if ((isAfter && isBefore) || isAfter)
				{
					if (!info.Buffers.Contains(buffer))
					{
						info.Buffers.Add(buffer);
						info.SubjectBuffersConnected(this.wpfTextView, ConnectionReason.ContentTypeChange, coll);
					}
				}
				else if (isBefore && info.Buffers.Contains(buffer))
				{
					info.Buffers.Remove(buffer);
					info.SubjectBuffersDisconnected(this.wpfTextView, ConnectionReason.ContentTypeChange, coll);
				}
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0003B2C4 File Offset: 0x000394C4
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			foreach (WpfTextViewConnectionListenerService.ListenerInfo info in this.listenerInfos)
			{
				if (info.Buffers.Count > 0)
				{
					info.SubjectBuffersDisconnected(this.wpfTextView, ConnectionReason.TextViewLifetime, info.Buffers);
					info.Buffers.Clear();
				}
			}
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
		}

		// Token: 0x0400047D RID: 1149
		private readonly IWpfTextView wpfTextView;

		// Token: 0x0400047E RID: 1150
		private readonly WpfTextViewConnectionListenerService.ListenerInfo[] listenerInfos;

		// Token: 0x02000820 RID: 2080
		private abstract class ListenerInfo
		{
			// Token: 0x1700109B RID: 4251
			// (get) Token: 0x06003D28 RID: 15656 RVA: 0x000EBAF7 File Offset: 0x000E9CF7
			public Collection<ITextBuffer> Buffers { get; }

			// Token: 0x1700109C RID: 4252
			// (get) Token: 0x06003D29 RID: 15657
			public abstract IContentTypeAndTextViewRoleMetadata Metadata { get; }

			// Token: 0x06003D2A RID: 15658 RVA: 0x000EBAFF File Offset: 0x000E9CFF
			protected ListenerInfo()
			{
				this.Buffers = new Collection<ITextBuffer>();
			}

			// Token: 0x06003D2B RID: 15659
			public abstract void SubjectBuffersConnected(IWpfTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers);

			// Token: 0x06003D2C RID: 15660
			public abstract void SubjectBuffersDisconnected(IWpfTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers);
		}

		// Token: 0x02000821 RID: 2081
		private sealed class WpfTextViewListenerInfo : WpfTextViewConnectionListenerService.ListenerInfo
		{
			// Token: 0x1700109D RID: 4253
			// (get) Token: 0x06003D2D RID: 15661 RVA: 0x000EBB12 File Offset: 0x000E9D12
			private Lazy<IWpfTextViewConnectionListener, IContentTypeAndTextViewRoleMetadata> Lazy { get; }

			// Token: 0x1700109E RID: 4254
			// (get) Token: 0x06003D2E RID: 15662 RVA: 0x000EBB1A File Offset: 0x000E9D1A
			public override IContentTypeAndTextViewRoleMetadata Metadata
			{
				get
				{
					return this.Lazy.Metadata;
				}
			}

			// Token: 0x06003D2F RID: 15663 RVA: 0x000EBB27 File Offset: 0x000E9D27
			public WpfTextViewListenerInfo(Lazy<IWpfTextViewConnectionListener, IContentTypeAndTextViewRoleMetadata> lazy)
			{
				this.Lazy = lazy;
			}

			// Token: 0x06003D30 RID: 15664 RVA: 0x000EBB36 File Offset: 0x000E9D36
			public override void SubjectBuffersConnected(IWpfTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers)
			{
				this.Lazy.Value.SubjectBuffersConnected(textView, reason, subjectBuffers);
			}

			// Token: 0x06003D31 RID: 15665 RVA: 0x000EBB4B File Offset: 0x000E9D4B
			public override void SubjectBuffersDisconnected(IWpfTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers)
			{
				this.Lazy.Value.SubjectBuffersDisconnected(textView, reason, subjectBuffers);
			}
		}

		// Token: 0x02000822 RID: 2082
		private sealed class TextViewListenerInfo : WpfTextViewConnectionListenerService.ListenerInfo
		{
			// Token: 0x1700109F RID: 4255
			// (get) Token: 0x06003D32 RID: 15666 RVA: 0x000EBB60 File Offset: 0x000E9D60
			private Lazy<ITextViewConnectionListener, IContentTypeAndTextViewRoleMetadata> Lazy { get; }

			// Token: 0x170010A0 RID: 4256
			// (get) Token: 0x06003D33 RID: 15667 RVA: 0x000EBB68 File Offset: 0x000E9D68
			public override IContentTypeAndTextViewRoleMetadata Metadata
			{
				get
				{
					return this.Lazy.Metadata;
				}
			}

			// Token: 0x06003D34 RID: 15668 RVA: 0x000EBB75 File Offset: 0x000E9D75
			public TextViewListenerInfo(Lazy<ITextViewConnectionListener, IContentTypeAndTextViewRoleMetadata> lazy)
			{
				this.Lazy = lazy;
			}

			// Token: 0x06003D35 RID: 15669 RVA: 0x000EBB84 File Offset: 0x000E9D84
			public override void SubjectBuffersConnected(IWpfTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers)
			{
				this.Lazy.Value.SubjectBuffersConnected(textView, reason, subjectBuffers);
			}

			// Token: 0x06003D36 RID: 15670 RVA: 0x000EBB99 File Offset: 0x000E9D99
			public override void SubjectBuffersDisconnected(IWpfTextView textView, ConnectionReason reason, Collection<ITextBuffer> subjectBuffers)
			{
				this.Lazy.Value.SubjectBuffersDisconnected(textView, reason, subjectBuffers);
			}
		}
	}
}
