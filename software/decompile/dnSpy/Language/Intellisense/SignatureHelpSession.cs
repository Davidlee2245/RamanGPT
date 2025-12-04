using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using dnSpy.Text;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002FE RID: 766
	internal sealed class SignatureHelpSession : ISignatureHelpSession, IIntellisenseSession, IPropertyOwner
	{
		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001A76 RID: 6774 RVA: 0x00067D09 File Offset: 0x00065F09
		public PropertyCollection Properties { get; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x00067D11 File Offset: 0x00065F11
		public ITextView TextView { get; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001A78 RID: 6776 RVA: 0x00067D19 File Offset: 0x00065F19
		public ReadOnlyObservableCollection<ISignature> Signatures { get; }

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06001A79 RID: 6777 RVA: 0x00067D24 File Offset: 0x00065F24
		// (remove) Token: 0x06001A7A RID: 6778 RVA: 0x00067D5C File Offset: 0x00065F5C
		public event EventHandler<SelectedSignatureChangedEventArgs> SelectedSignatureChanged;

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x00067D91 File Offset: 0x00065F91
		// (set) Token: 0x06001A7C RID: 6780 RVA: 0x00067D99 File Offset: 0x00065F99
		public bool IsDismissed { get; private set; }

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06001A7D RID: 6781 RVA: 0x00067DA4 File Offset: 0x00065FA4
		// (remove) Token: 0x06001A7E RID: 6782 RVA: 0x00067DDC File Offset: 0x00065FDC
		public event EventHandler Dismissed;

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x00067E11 File Offset: 0x00066011
		// (set) Token: 0x06001A80 RID: 6784 RVA: 0x00067E19 File Offset: 0x00066019
		public bool IsStarted { get; private set; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x00067E22 File Offset: 0x00066022
		public IIntellisensePresenter Presenter
		{
			get
			{
				return this.signatureHelpPresenter;
			}
		}

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06001A82 RID: 6786 RVA: 0x00067E2C File Offset: 0x0006602C
		// (remove) Token: 0x06001A83 RID: 6787 RVA: 0x00067E64 File Offset: 0x00066064
		public event EventHandler PresenterChanged;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06001A84 RID: 6788 RVA: 0x00067E9C File Offset: 0x0006609C
		// (remove) Token: 0x06001A85 RID: 6789 RVA: 0x00067ED4 File Offset: 0x000660D4
		public event EventHandler Recalculated;

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x00067F09 File Offset: 0x00066109
		// (set) Token: 0x06001A87 RID: 6791 RVA: 0x00067F14 File Offset: 0x00066114
		public ISignature SelectedSignature
		{
			get
			{
				return this.selectedSignature;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value == this.selectedSignature)
				{
					return;
				}
				if (!this.signatures.Contains(value))
				{
					throw new ArgumentException("value");
				}
				ISignature oldSig = this.selectedSignature;
				this.selectedSignature = value;
				EventHandler<SelectedSignatureChangedEventArgs> selectedSignatureChanged = this.SelectedSignatureChanged;
				if (selectedSignatureChanged == null)
				{
					return;
				}
				selectedSignatureChanged(this, new SelectedSignatureChangedEventArgs(oldSig, this.selectedSignature));
			}
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00067F80 File Offset: 0x00066180
		public SignatureHelpSession(ITextView textView, ITrackingPoint triggerPoint, bool trackCaret, IIntellisensePresenterFactoryService intellisensePresenterFactoryService, Lazy<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata>[] signatureHelpSourceProviders)
		{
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
			this.trackCaret = trackCaret;
			if (intellisensePresenterFactoryService == null)
			{
				throw new ArgumentNullException("intellisensePresenterFactoryService");
			}
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			if (signatureHelpSourceProviders == null)
			{
				throw new ArgumentNullException("signatureHelpSourceProviders");
			}
			this.signatureHelpSourceProviders = signatureHelpSourceProviders;
			this.signatures = new ObservableCollection<ISignature>();
			this.Signatures = new ReadOnlyObservableCollection<ISignature>(this.signatures);
			this.TextView.Closed += this.TextView_Closed;
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x00068034 File Offset: 0x00066234
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			if (this.IsDismissed)
			{
				return;
			}
			CaretPosition caretPos = this.TextView.Caret.Position;
			List<int> sigsToRemove = null;
			for (int i = 0; i < this.signatures.Count; i++)
			{
				if (!this.IsInSignature(this.signatures[i], caretPos))
				{
					if (sigsToRemove == null)
					{
						sigsToRemove = new List<int>();
					}
					sigsToRemove.Add(i);
				}
			}
			if (sigsToRemove != null)
			{
				for (int j = sigsToRemove.Count - 1; j >= 0; j--)
				{
					this.signatures.RemoveAt(sigsToRemove[j]);
				}
			}
			if (this.signatures.Count == 0)
			{
				this.Dismiss();
				return;
			}
			this.Match();
			if (!this.signatures.Contains(this.SelectedSignature))
			{
				this.SelectedSignature = this.signatures.FirstOrDefault<ISignature>();
			}
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00068100 File Offset: 0x00066300
		private bool IsInSignature(ISignature signature, CaretPosition caretPos)
		{
			if (caretPos.VirtualSpaces > 0)
			{
				return false;
			}
			ITrackingSpan atSpan = signature.ApplicableToSpan;
			return atSpan != null && atSpan.GetSpan(caretPos.BufferPosition.Snapshot).IntersectsWith(new SnapshotSpan(caretPos.BufferPosition, 0));
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x0006814F File Offset: 0x0006634F
		private void TextView_Closed(object sender, EventArgs e)
		{
			if (!this.IsDismissed)
			{
				this.Dismiss();
			}
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00068160 File Offset: 0x00066360
		private ISignatureHelpSource[] CreateSignatureHelpSources()
		{
			List<ISignatureHelpSource> list = new List<ISignatureHelpSource>();
			ITextBuffer textBuffer = this.TextView.TextBuffer;
			foreach (Lazy<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata> provider in this.signatureHelpSourceProviders)
			{
				if (this.TextView.TextDataModel.ContentType.IsOfAnyType(provider.Metadata.ContentTypes))
				{
					ISignatureHelpSource source = provider.Value.TryCreateSignatureHelpSource(textBuffer);
					if (source != null)
					{
						list.Add(source);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000681DD File Offset: 0x000663DD
		public void Start()
		{
			this.Recalculate();
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000681E8 File Offset: 0x000663E8
		public void Recalculate()
		{
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			bool flag = !this.IsStarted;
			this.IsStarted = true;
			if (flag && this.trackCaret)
			{
				this.TextView.Caret.PositionChanged += this.Caret_PositionChanged;
			}
			this.DisposeSignatureHelpSources();
			this.signatureHelpSources = this.CreateSignatureHelpSources();
			List<ISignature> list = new List<ISignature>();
			ISignatureHelpSource[] array = this.signatureHelpSources;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AugmentSignatureHelpSession(this, list);
				if (this.IsDismissed)
				{
					return;
				}
			}
			this.signatures.Clear();
			foreach (ISignature sig in list)
			{
				this.signatures.Add(sig);
			}
			if (this.signatures.Count == 0)
			{
				this.Dismiss();
			}
			else
			{
				this.SelectedSignature = this.signatures[0];
				if (this.signatureHelpPresenter == null)
				{
					this.signatureHelpPresenter = this.intellisensePresenterFactoryService.TryCreateIntellisensePresenter(this);
					if (this.signatureHelpPresenter == null)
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

		// Token: 0x06001A8F RID: 6799 RVA: 0x0006834C File Offset: 0x0006654C
		private void DisposeSignatureHelpSources()
		{
			if (this.signatureHelpSources != null)
			{
				ISignatureHelpSource[] array = this.signatureHelpSources;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				this.signatureHelpSources = null;
			}
			this.selectedSignature = null;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0006838C File Offset: 0x0006658C
		public void Dismiss()
		{
			if (this.IsDismissed)
			{
				return;
			}
			this.IsDismissed = true;
			this.TextView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.TextView.Closed -= this.TextView_Closed;
			EventHandler dismissed = this.Dismissed;
			if (dismissed != null)
			{
				dismissed(this, EventArgs.Empty);
			}
			this.DisposeSignatureHelpSources();
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x000683F9 File Offset: 0x000665F9
		public void Collapse()
		{
			this.Dismiss();
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00068404 File Offset: 0x00066604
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
			if (this.signatureHelpSources == null)
			{
				throw new InvalidOperationException();
			}
			ISignatureHelpSource[] array = this.signatureHelpSources;
			for (int i = 0; i < array.Length; i++)
			{
				ISignature signature = array[i].GetBestMatch(this);
				if (signature != null)
				{
					this.SelectedSignature = signature;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00068467 File Offset: 0x00066667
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

		// Token: 0x06001A94 RID: 6804 RVA: 0x00068497 File Offset: 0x00066697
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

		// Token: 0x040009F6 RID: 2550
		private ISignature selectedSignature;

		// Token: 0x040009F7 RID: 2551
		private readonly ITrackingPoint triggerPoint;

		// Token: 0x040009F8 RID: 2552
		private readonly IIntellisensePresenterFactoryService intellisensePresenterFactoryService;

		// Token: 0x040009F9 RID: 2553
		private readonly Lazy<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata>[] signatureHelpSourceProviders;

		// Token: 0x040009FA RID: 2554
		private readonly ObservableCollection<ISignature> signatures;

		// Token: 0x040009FB RID: 2555
		private readonly bool trackCaret;

		// Token: 0x040009FC RID: 2556
		private IIntellisensePresenter signatureHelpPresenter;

		// Token: 0x040009FD RID: 2557
		private ISignatureHelpSource[] signatureHelpSources;
	}
}
