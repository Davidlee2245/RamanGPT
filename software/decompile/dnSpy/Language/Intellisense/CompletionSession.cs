using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Text;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D5 RID: 725
	internal sealed class CompletionSession : ICompletionSession, IIntellisenseSession, IPropertyOwner
	{
		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x00063301 File Offset: 0x00061501
		public PropertyCollection Properties { get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x00063309 File Offset: 0x00061509
		public ITextView TextView { get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x00063311 File Offset: 0x00061511
		public ReadOnlyObservableCollection<CompletionSet> CompletionSets { get; }

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06001917 RID: 6423 RVA: 0x0006331C File Offset: 0x0006151C
		// (remove) Token: 0x06001918 RID: 6424 RVA: 0x00063354 File Offset: 0x00061554
		public event EventHandler<ValueChangedEventArgs<CompletionSet>> SelectedCompletionSetChanged;

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x00063389 File Offset: 0x00061589
		// (set) Token: 0x0600191A RID: 6426 RVA: 0x00063391 File Offset: 0x00061591
		public bool IsDismissed { get; private set; }

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x0600191B RID: 6427 RVA: 0x0006339C File Offset: 0x0006159C
		// (remove) Token: 0x0600191C RID: 6428 RVA: 0x000633D4 File Offset: 0x000615D4
		public event EventHandler Dismissed;

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x00063409 File Offset: 0x00061609
		// (set) Token: 0x0600191E RID: 6430 RVA: 0x00063411 File Offset: 0x00061611
		public bool IsStarted { get; private set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x0006341A File Offset: 0x0006161A
		public IIntellisensePresenter Presenter
		{
			get
			{
				return this.completionPresenter;
			}
		}

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06001920 RID: 6432 RVA: 0x00063424 File Offset: 0x00061624
		// (remove) Token: 0x06001921 RID: 6433 RVA: 0x0006345C File Offset: 0x0006165C
		public event EventHandler PresenterChanged;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06001922 RID: 6434 RVA: 0x00063494 File Offset: 0x00061694
		// (remove) Token: 0x06001923 RID: 6435 RVA: 0x000634CC File Offset: 0x000616CC
		public event EventHandler Recalculated;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06001924 RID: 6436 RVA: 0x00063504 File Offset: 0x00061704
		// (remove) Token: 0x06001925 RID: 6437 RVA: 0x0006353C File Offset: 0x0006173C
		public event EventHandler Committed;

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x00063571 File Offset: 0x00061771
		// (set) Token: 0x06001927 RID: 6439 RVA: 0x0006357C File Offset: 0x0006177C
		public CompletionSet SelectedCompletionSet
		{
			get
			{
				return this.selectedCompletionSet;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this.CompletionSets.Contains(value))
				{
					throw new ArgumentException();
				}
				if (this.selectedCompletionSet == value)
				{
					return;
				}
				CompletionSet oldValue = this.selectedCompletionSet;
				this.selectedCompletionSet = value;
				EventHandler<ValueChangedEventArgs<CompletionSet>> selectedCompletionSetChanged = this.SelectedCompletionSetChanged;
				if (selectedCompletionSetChanged != null)
				{
					selectedCompletionSetChanged(this, new ValueChangedEventArgs<CompletionSet>(oldValue, this.selectedCompletionSet));
				}
				this.Filter();
				this.Match();
			}
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000635F0 File Offset: 0x000617F0
		public CompletionSession(ITextView textView, ITrackingPoint triggerPoint, bool trackCaret, IIntellisensePresenterFactoryService intellisensePresenterFactoryService, Lazy<ICompletionSourceProvider, IOrderableContentTypeMetadata>[] completionSourceProviders)
		{
			this.completionSets = new ObservableCollection<CompletionSet>();
			this.CompletionSets = new ReadOnlyObservableCollection<CompletionSet>(this.completionSets);
			this.Properties = new PropertyCollection();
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
			if (intellisensePresenterFactoryService == null)
			{
				throw new ArgumentNullException("intellisensePresenterFactoryService");
			}
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			if (completionSourceProviders == null)
			{
				throw new ArgumentNullException("completionSourceProviders");
			}
			this.completionSourceProviders = completionSourceProviders;
			this.TextView.Closed += this.TextView_Closed;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x0006369B File Offset: 0x0006189B
		private void TextView_Closed(object sender, EventArgs e)
		{
			if (!this.IsDismissed)
			{
				this.Dismiss();
			}
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000636AC File Offset: 0x000618AC
		private ICompletionSource[] CreateCompletionSources()
		{
			List<ICompletionSource> list = new List<ICompletionSource>();
			ITextBuffer textBuffer = this.TextView.TextBuffer;
			foreach (Lazy<ICompletionSourceProvider, IOrderableContentTypeMetadata> provider in this.completionSourceProviders)
			{
				if (this.TextView.TextDataModel.ContentType.IsOfAnyType(provider.Metadata.ContentTypes))
				{
					ICompletionSource source = provider.Value.TryCreateCompletionSource(textBuffer);
					if (source != null)
					{
						list.Add(source);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x0006372C File Offset: 0x0006192C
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
			this.IsStarted = true;
			this.completionSources = this.CreateCompletionSources();
			List<CompletionSet> list = new List<CompletionSet>();
			ICompletionSource[] array = this.completionSources;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AugmentCompletionSession(this, list);
			}
			foreach (CompletionSet cc in list)
			{
				this.completionSets.Add(cc);
			}
			if (this.completionSets.Count == 0)
			{
				this.Dismiss();
				return;
			}
			this.SelectedCompletionSet = this.completionSets[0];
			this.completionPresenter = this.intellisensePresenterFactoryService.TryCreateIntellisensePresenter(this);
			if (this.completionPresenter == null)
			{
				this.Dismiss();
				return;
			}
			EventHandler presenterChanged = this.PresenterChanged;
			if (presenterChanged != null)
			{
				presenterChanged(this, EventArgs.Empty);
			}
			this.completionSessionCommandTargetFilter = new CompletionSessionCommandTargetFilter(this);
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x00063840 File Offset: 0x00061A40
		public void Recalculate()
		{
			if (!this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			foreach (CompletionSet completionSet in this.completionSets)
			{
				completionSet.Recalculate();
				if (this.IsDismissed)
				{
					return;
				}
			}
			this.Match();
			EventHandler recalculated = this.Recalculated;
			if (recalculated == null)
			{
				return;
			}
			recalculated(this, EventArgs.Empty);
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000638D0 File Offset: 0x00061AD0
		private ITrackingPoint GetTrackingPoint(CompletionSet coll)
		{
			ITrackingSpan applicableTo = coll.ApplicableTo;
			ITextSnapshot snapshot = applicableTo.TextBuffer.CurrentSnapshot;
			return snapshot.CreateTrackingPoint(applicableTo.GetStartPoint(snapshot).Position, PointTrackingMode.Negative);
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00063904 File Offset: 0x00061B04
		public void Commit()
		{
			if (!this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			CompletionSet completionSet = this.SelectedCompletionSet;
			Completion completion = (completionSet != null) ? completionSet.SelectionStatus.Completion : null;
			if (completion != null)
			{
				ICustomCommit customCommit = completion as ICustomCommit;
				if (customCommit != null)
				{
					customCommit.Commit();
				}
				else
				{
					string insertionText = completion.InsertionText;
					if (insertionText != null)
					{
						ITrackingSpan applicableTo = completionSet.ApplicableTo;
						ITextBuffer buffer = applicableTo.TextBuffer;
						buffer.Replace(applicableTo.GetSpan(buffer.CurrentSnapshot).Span, insertionText);
					}
				}
			}
			EventHandler committed = this.Committed;
			if (committed != null)
			{
				committed(this, EventArgs.Empty);
			}
			this.Dismiss();
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000639B0 File Offset: 0x00061BB0
		public void Dismiss()
		{
			if (this.IsDismissed)
			{
				return;
			}
			this.IsDismissed = true;
			this.TextView.Closed -= this.TextView_Closed;
			CompletionSessionCommandTargetFilter completionSessionCommandTargetFilter = this.completionSessionCommandTargetFilter;
			if (completionSessionCommandTargetFilter != null)
			{
				completionSessionCommandTargetFilter.Close();
			}
			this.completionSessionCommandTargetFilter = null;
			EventHandler dismissed = this.Dismissed;
			if (dismissed != null)
			{
				dismissed(this, EventArgs.Empty);
			}
			if (this.completionSources != null)
			{
				ICompletionSource[] array = this.completionSources;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				this.completionSources = null;
			}
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x00063A3F File Offset: 0x00061C3F
		public void Collapse()
		{
			this.Dismiss();
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00063A47 File Offset: 0x00061C47
		public void Filter()
		{
			if (!this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			if (this.selectedCompletionSet == null)
			{
				return;
			}
			this.selectedCompletionSet.Filter();
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x00063A7C File Offset: 0x00061C7C
		public bool Match()
		{
			if (!this.IsStarted)
			{
				throw new InvalidOperationException();
			}
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			if (this.selectedCompletionSet == null)
			{
				throw new InvalidOperationException();
			}
			this.selectedCompletionSet.SelectBestMatch();
			return this.selectedCompletionSet.SelectionStatus.Completion != null;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00063AD1 File Offset: 0x00061CD1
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

		// Token: 0x06001934 RID: 6452 RVA: 0x00063B01 File Offset: 0x00061D01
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

		// Token: 0x0400097A RID: 2426
		private CompletionSet selectedCompletionSet;

		// Token: 0x0400097B RID: 2427
		private readonly ObservableCollection<CompletionSet> completionSets;

		// Token: 0x0400097C RID: 2428
		private readonly Lazy<ICompletionSourceProvider, IOrderableContentTypeMetadata>[] completionSourceProviders;

		// Token: 0x0400097D RID: 2429
		private readonly ITrackingPoint triggerPoint;

		// Token: 0x0400097E RID: 2430
		private readonly IIntellisensePresenterFactoryService intellisensePresenterFactoryService;

		// Token: 0x0400097F RID: 2431
		private CompletionSessionCommandTargetFilter completionSessionCommandTargetFilter;

		// Token: 0x04000980 RID: 2432
		private IIntellisensePresenter completionPresenter;

		// Token: 0x04000981 RID: 2433
		private ICompletionSource[] completionSources;
	}
}
