using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000370 RID: 880
	internal sealed class HexQuickInfoSessionImpl : HexQuickInfoSession
	{
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x00076962 File Offset: 0x00074B62
		public override BulkObservableCollection<object> QuickInfoContent { get; }

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x06001E4C RID: 7756 RVA: 0x0007696C File Offset: 0x00074B6C
		// (remove) Token: 0x06001E4D RID: 7757 RVA: 0x000769A4 File Offset: 0x00074BA4
		public override event EventHandler ApplicableToSpanChanged;

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x000769D9 File Offset: 0x00074BD9
		public override bool TrackMouse { get; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001E4F RID: 7759 RVA: 0x000769E1 File Offset: 0x00074BE1
		public override HexView HexView { get; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x000769E9 File Offset: 0x00074BE9
		public override HexIntellisensePresenter Presenter
		{
			get
			{
				return this.quickInfoPresenter;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001E51 RID: 7761 RVA: 0x000769F1 File Offset: 0x00074BF1
		public override HexCellPosition TriggerPoint { get; }

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06001E52 RID: 7762 RVA: 0x000769FC File Offset: 0x00074BFC
		// (remove) Token: 0x06001E53 RID: 7763 RVA: 0x00076A34 File Offset: 0x00074C34
		public override event EventHandler PresenterChanged;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x06001E54 RID: 7764 RVA: 0x00076A6C File Offset: 0x00074C6C
		// (remove) Token: 0x06001E55 RID: 7765 RVA: 0x00076AA4 File Offset: 0x00074CA4
		public override event EventHandler Recalculated;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x06001E56 RID: 7766 RVA: 0x00076ADC File Offset: 0x00074CDC
		// (remove) Token: 0x06001E57 RID: 7767 RVA: 0x00076B14 File Offset: 0x00074D14
		public override event EventHandler Dismissed;

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x00076B49 File Offset: 0x00074D49
		public override bool IsDismissed
		{
			get
			{
				return this.isDismissed;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x00076B51 File Offset: 0x00074D51
		public override bool HasInteractiveContent
		{
			get
			{
				return this.hasInteractiveContent;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x00076B59 File Offset: 0x00074D59
		// (set) Token: 0x06001E5B RID: 7771 RVA: 0x00076B61 File Offset: 0x00074D61
		private bool IsStarted { get; set; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x00076B6A File Offset: 0x00074D6A
		public override HexBufferSpanSelection ApplicableToSpan
		{
			get
			{
				return this.applicableToSpan;
			}
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00076B72 File Offset: 0x00074D72
		private void SetApplicableToSpan(HexBufferSpanSelection newValue)
		{
			if (!this.applicableToSpan.Equals(newValue))
			{
				this.applicableToSpan = newValue;
				EventHandler applicableToSpanChanged = this.ApplicableToSpanChanged;
				if (applicableToSpanChanged == null)
				{
					return;
				}
				applicableToSpanChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x00076BA0 File Offset: 0x00074DA0
		public HexQuickInfoSessionImpl(HexView hexView, HexCellPosition triggerPoint, bool trackMouse, HexIntellisensePresenterFactoryService intellisensePresenterFactoryService, Lazy<HexQuickInfoSourceProvider, IOrderable>[] quickInfoSourceProviders)
		{
			if (triggerPoint.IsDefault)
			{
				throw new ArgumentException();
			}
			this.QuickInfoContent = new BulkObservableCollection<object>();
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			this.TriggerPoint = triggerPoint;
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
			this.HexView.Closed += this.HexView_Closed;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x00076C36 File Offset: 0x00074E36
		private void HexView_Closed(object sender, EventArgs e)
		{
			if (!this.IsDismissed)
			{
				this.Dismiss();
			}
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x00076C48 File Offset: 0x00074E48
		private HexQuickInfoSource[] CreateQuickInfoSources()
		{
			List<HexQuickInfoSource> list = null;
			Lazy<HexQuickInfoSourceProvider, IOrderable>[] array = this.quickInfoSourceProviders;
			for (int i = 0; i < array.Length; i++)
			{
				HexQuickInfoSource source = array[i].Value.TryCreateQuickInfoSource(this.HexView);
				if (source != null)
				{
					if (list == null)
					{
						list = new List<HexQuickInfoSource>();
					}
					list.Add(source);
				}
			}
			return ((list != null) ? list.ToArray() : null) ?? Array.Empty<HexQuickInfoSource>();
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x00076CA8 File Offset: 0x00074EA8
		private void DisposeQuickInfoSources()
		{
			if (this.quickInfoSources != null)
			{
				HexQuickInfoSource[] array = this.quickInfoSources;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				this.quickInfoSources = null;
			}
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00076CE1 File Offset: 0x00074EE1
		public override void Start()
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

		// Token: 0x06001E63 RID: 7779 RVA: 0x00076D08 File Offset: 0x00074F08
		public override void Recalculate()
		{
			if (this.IsDismissed)
			{
				throw new InvalidOperationException();
			}
			this.IsStarted = true;
			this.DisposeQuickInfoSources();
			this.quickInfoSources = this.CreateQuickInfoSources();
			List<object> newContent = new List<object>();
			HexBufferSpanSelection applicableToSpan = default(HexBufferSpanSelection);
			HexQuickInfoSource[] array = this.quickInfoSources;
			for (int i = 0; i < array.Length; i++)
			{
				HexBufferSpanSelection applicableToSpanTmp;
				array[i].AugmentQuickInfoSession(this, newContent, out applicableToSpanTmp);
				if (this.IsDismissed)
				{
					return;
				}
				if (applicableToSpan.IsDefault)
				{
					applicableToSpan = applicableToSpanTmp;
				}
			}
			if (newContent.Count == 0 || applicableToSpan.IsDefault)
			{
				this.Dismiss();
			}
			else
			{
				this.QuickInfoContent.BeginBulkOperation();
				this.QuickInfoContent.Clear();
				this.QuickInfoContent.AddRange(newContent);
				this.QuickInfoContent.EndBulkOperation();
				this.hasInteractiveContent = this.CalculateHasInteractiveContent();
				this.SetApplicableToSpan(applicableToSpan);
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

		// Token: 0x06001E64 RID: 7780 RVA: 0x00076E34 File Offset: 0x00075034
		private bool CalculateHasInteractiveContent()
		{
			using (IEnumerator<object> enumerator = this.QuickInfoContent.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current is IHexInteractiveQuickInfoContent)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00076E88 File Offset: 0x00075088
		public override void Dismiss()
		{
			if (this.IsDismissed)
			{
				return;
			}
			this.isDismissed = true;
			this.HexView.Closed -= this.HexView_Closed;
			EventHandler dismissed = this.Dismissed;
			if (dismissed != null)
			{
				dismissed(this, EventArgs.Empty);
			}
			this.DisposeQuickInfoSources();
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x00076ED9 File Offset: 0x000750D9
		public override bool Match()
		{
			return false;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x00076EDC File Offset: 0x000750DC
		public override void Collapse()
		{
			this.Dismiss();
		}

		// Token: 0x04000B07 RID: 2823
		private bool isDismissed;

		// Token: 0x04000B08 RID: 2824
		private bool hasInteractiveContent;

		// Token: 0x04000B0A RID: 2826
		private HexBufferSpanSelection applicableToSpan;

		// Token: 0x04000B0B RID: 2827
		private readonly Lazy<HexQuickInfoSourceProvider, IOrderable>[] quickInfoSourceProviders;

		// Token: 0x04000B0C RID: 2828
		private readonly HexIntellisensePresenterFactoryService intellisensePresenterFactoryService;

		// Token: 0x04000B0D RID: 2829
		private HexQuickInfoSource[] quickInfoSources;

		// Token: 0x04000B0E RID: 2830
		private HexIntellisensePresenter quickInfoPresenter;
	}
}
