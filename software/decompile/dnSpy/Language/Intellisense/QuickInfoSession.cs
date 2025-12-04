using System;
using System.Collections.Generic;
using dnSpy.Text;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F6 RID: 758
	internal sealed class QuickInfoSession : IQuickInfoSession2, IQuickInfoSession, IIntellisenseSession, IPropertyOwner
	{
		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x0006635A File Offset: 0x0006455A
		public PropertyCollection Properties { get; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x00066362 File Offset: 0x00064562
		public BulkObservableCollection<object> QuickInfoContent { get; }

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06001A06 RID: 6662 RVA: 0x0006636C File Offset: 0x0006456C
		// (remove) Token: 0x06001A07 RID: 6663 RVA: 0x000663A4 File Offset: 0x000645A4
		public event EventHandler ApplicableToSpanChanged;

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x000663D9 File Offset: 0x000645D9
		public bool TrackMouse { get; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x000663E1 File Offset: 0x000645E1
		public ITextView TextView { get; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001A0A RID: 6666 RVA: 0x000663E9 File Offset: 0x000645E9
		public IIntellisensePresenter Presenter
		{
			get
			{
				return this.quickInfoPresenter;
			}
		}

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06001A0B RID: 6667 RVA: 0x000663F4 File Offset: 0x000645F4
		// (remove) Token: 0x06001A0C RID: 6668 RVA: 0x0006642C File Offset: 0x0006462C
		public event EventHandler PresenterChanged;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06001A0D RID: 6669 RVA: 0x00066464 File Offset: 0x00064664
		// (remove) Token: 0x06001A0E RID: 6670 RVA: 0x0006649C File Offset: 0x0006469C
		public event EventHandler Recalculated;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06001A0F RID: 6671 RVA: 0x000664D4 File Offset: 0x000646D4
		// (remove) Token: 0x06001A10 RID: 6672 RVA: 0x0006650C File Offset: 0x0006470C
		public event EventHandler Dismissed;

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x00066541 File Offset: 0x00064741
		// (set) Token: 0x06001A12 RID: 6674 RVA: 0x00066549 File Offset: 0x00064749
		public bool IsDismissed { get; private set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001A13 RID: 6675 RVA: 0x00066552 File Offset: 0x00064752
		// (set) Token: 0x06001A14 RID: 6676 RVA: 0x0006655A File Offset: 0x0006475A
		public bool HasInteractiveContent { get; private set; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x00066563 File Offset: 0x00064763
		// (set) Token: 0x06001A16 RID: 6678 RVA: 0x0006656B File Offset: 0x0006476B
		private bool IsStarted { get; set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x00066574 File Offset: 0x00064774
		// (set) Token: 0x06001A18 RID: 6680 RVA: 0x0006657C File Offset: 0x0006477C
		public ITrackingSpan ApplicableToSpan
		{
			get
			{
				return this.applicableToSpan;
			}
			private set
			{
				if (!TrackingSpanHelpers.IsSameTrackingSpan(this.applicableToSpan, value))
				{
					this.applicableToSpan = value;
					EventHandler applicableToSpanChanged = this.ApplicableToSpanChanged;
					if (applicableToSpanChanged == null)
					{
						return;
					}
					applicableToSpanChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x000665AC File Offset: 0x000647AC
		public QuickInfoSession(ITextView textView, ITrackingPoint triggerPoint, bool trackMouse, IIntellisensePresenterFactoryService intellisensePresenterFactoryService, Lazy<IQuickInfoSourceProvider, IOrderableContentTypeMetadata>[] quickInfoSourceProviders)
		{
			this.Properties = new PropertyCollection();
			this.QuickInfoContent = new BulkObservableCollection<object>();
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			this.triggerPoint = triggerPoint;
			this.TrackMouse = trackMouse;
			if (intellisensePresenterFactoryService == null)
			{
				throw new ArgumentNullException("intellisensePresenterFactoryService");
			}
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			if (quickInfoSourceProviders == null)
			{
				throw new ArgumentNullException("quickInfoSourceProviders");
			}
			this.quickInfoSourceProviders = quickInfoSourceProviders;
			this.TextView.Closed += this.TextView_Closed;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x0006664D File Offset: 0x0006484D
		private void TextView_Closed(object sender, EventArgs e)
		{
			if (!this.IsDismissed)
			{
				this.Dismiss();
			}
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x00066660 File Offset: 0x00064860
		private IQuickInfoSource[] CreateQuickInfoSources()
		{
			List<IQuickInfoSource> list = null;
			ITextBuffer textBuffer = this.TextView.TextBuffer;
			foreach (Lazy<IQuickInfoSourceProvider, IOrderableContentTypeMetadata> provider in this.quickInfoSourceProviders)
			{
				if (this.TextView.TextDataModel.ContentType.IsOfAnyType(provider.Metadata.ContentTypes))
				{
					IQuickInfoSource source = provider.Value.TryCreateQuickInfoSource(textBuffer);
					if (source != null)
					{
						if (list == null)
						{
							list = new List<IQuickInfoSource>();
						}
						list.Add(source);
					}
				}
			}
			return ((list != null) ? list.ToArray() : null) ?? Array.Empty<IQuickInfoSource>();
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x000666F4 File Offset: 0x000648F4
		private void DisposeQuickInfoSources()
		{
			if (this.quickInfoSources != null)
			{
				IQuickInfoSource[] array = this.quickInfoSources;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				this.quickInfoSources = null;
			}
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x0006672D File Offset: 0x0006492D
		public void Start()
		{
			if (this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			this.Recalculate();
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x00066754 File Offset: 0x00064954
		public void Recalculate()
		{
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			this.IsStarted = true;
			this.DisposeQuickInfoSources();
			this.quickInfoSources = this.CreateQuickInfoSources();
			List<object> newContent = new List<object>();
			ITrackingSpan applicableToSpan = null;
			IQuickInfoSource[] array = this.quickInfoSources;
			for (int i = 0; i < array.Length; i++)
			{
				ITrackingSpan applicableToSpanTmp;
				array[i].AugmentQuickInfoSession(this, newContent, out applicableToSpanTmp);
				if (this.IsDismissed)
				{
					return;
				}
				if (applicableToSpan == null)
				{
					applicableToSpan = applicableToSpanTmp;
				}
			}
			if (newContent.Count == 0 || applicableToSpan == null)
			{
				this.Dismiss();
			}
			else
			{
				this.QuickInfoContent.BeginBulkOperation();
				this.QuickInfoContent.Clear();
				this.QuickInfoContent.AddRange(newContent);
				this.QuickInfoContent.EndBulkOperation();
				this.HasInteractiveContent = this.CalculateHasInteractiveContent();
				this.ApplicableToSpan = applicableToSpan;
				if (this.quickInfoPresenter == null)
				{
					this.quickInfoPresenter = this.intellisensePresenterFactoryService.TryCreateIntellisensePresenter(this);
					if (this.quickInfoPresenter == null)
					{
						this.Dismiss();
						return;
					}
					EventHandler presenterChanged = this.PresenterChanged;
					if (presenterChanged != null)
					{
						presenterChanged(this, EventArgs.Empty);
					}
				}
			}
			EventHandler recalculated = this.Recalculated;
			if (recalculated == null)
			{
				return;
			}
			recalculated(this, EventArgs.Empty);
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x0006686C File Offset: 0x00064A6C
		private bool CalculateHasInteractiveContent()
		{
			using (IEnumerator<object> enumerator = this.QuickInfoContent.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current is IInteractiveQuickInfoContent)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000668C0 File Offset: 0x00064AC0
		public void Dismiss()
		{
			if (this.IsDismissed)
			{
				return;
			}
			this.IsDismissed = true;
			this.TextView.Closed -= this.TextView_Closed;
			EventHandler dismissed = this.Dismissed;
			if (dismissed != null)
			{
				dismissed(this, EventArgs.Empty);
			}
			this.DisposeQuickInfoSources();
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x00066911 File Offset: 0x00064B11
		public bool Match()
		{
			return false;
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x00066914 File Offset: 0x00064B14
		public void Collapse()
		{
			this.Dismiss();
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x0006691C File Offset: 0x00064B1C
		public ITrackingPoint GetTriggerPoint(ITextBuffer textBuffer)
		{
			if (!this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			return IntellisenseSessionHelper.GetTriggerPoint(this.TextView, this.triggerPoint, textBuffer);
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x0006694C File Offset: 0x00064B4C
		public SnapshotPoint? GetTriggerPoint(ITextSnapshot textSnapshot)
		{
			if (!this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			return IntellisenseSessionHelper.GetTriggerPoint(this.TextView, this.triggerPoint, textSnapshot);
		}

		// Token: 0x040009C1 RID: 2497
		private ITrackingSpan applicableToSpan;

		// Token: 0x040009C2 RID: 2498
		private readonly Lazy<IQuickInfoSourceProvider, IOrderableContentTypeMetadata>[] quickInfoSourceProviders;

		// Token: 0x040009C3 RID: 2499
		private readonly ITrackingPoint triggerPoint;

		// Token: 0x040009C4 RID: 2500
		private readonly IIntellisensePresenterFactoryService intellisensePresenterFactoryService;

		// Token: 0x040009C5 RID: 2501
		private IQuickInfoSource[] quickInfoSources;

		// Token: 0x040009C6 RID: 2502
		private IIntellisensePresenter quickInfoPresenter;
	}
}
