using System;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x02000524 RID: 1316
	public abstract class StylusPlugIn
	{
		// Token: 0x06003595 RID: 13717 RVA: 0x0014060E File Offset: 0x0013EC0E
		internal void Added(StylusPlugInCollection plugInCollection)
		{
			this._pic = plugInCollection;
			this.OnAdded();
			this.InvalidateIsActiveForInput();
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnAdded()
		{
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00140623 File Offset: 0x0013EC23
		internal void Removed()
		{
			if (this._activeForInput)
			{
				this.InvalidateIsActiveForInput();
			}
			this.OnRemoved();
			this._pic = null;
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnRemoved()
		{
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x00140640 File Offset: 0x0013EC40
		internal void StylusEnterLeave(bool isEnter, RawStylusInput rawStylusInput, bool confirmed)
		{
			if (this.__enabled && this._pic != null)
			{
				if (isEnter)
				{
					this.OnStylusEnter(rawStylusInput, confirmed);
					return;
				}
				this.OnStylusLeave(rawStylusInput, confirmed);
			}
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x00140668 File Offset: 0x0013EC68
		internal void RawStylusInput(RawStylusInput rawStylusInput)
		{
			if (this.__enabled && this._pic != null)
			{
				RawStylusActions actions = rawStylusInput.Report.Actions;
				if (actions == RawStylusActions.Down)
				{
					this.OnStylusDown(rawStylusInput);
					return;
				}
				if (actions != RawStylusActions.Up)
				{
					if (actions != RawStylusActions.Move)
					{
						return;
					}
					this.OnStylusMove(rawStylusInput);
					return;
				}
				else
				{
					this.OnStylusUp(rawStylusInput);
				}
			}
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusEnter(RawStylusInput rawStylusInput, bool confirmed)
		{
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusLeave(RawStylusInput rawStylusInput, bool confirmed)
		{
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusDown(RawStylusInput rawStylusInput)
		{
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusMove(RawStylusInput rawStylusInput)
		{
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusUp(RawStylusInput rawStylusInput)
		{
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x001406B8 File Offset: 0x0013ECB8
		internal void FireCustomData(object callbackData, RawStylusActions action, bool targetVerified)
		{
			if (this.__enabled && this._pic != null)
			{
				if (action == RawStylusActions.Down)
				{
					this.OnStylusDownProcessed(callbackData, targetVerified);
					return;
				}
				if (action != RawStylusActions.Up)
				{
					if (action != RawStylusActions.Move)
					{
						return;
					}
					this.OnStylusMoveProcessed(callbackData, targetVerified);
					return;
				}
				else
				{
					this.OnStylusUpProcessed(callbackData, targetVerified);
				}
			}
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusDownProcessed(object callbackData, bool targetVerified)
		{
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusMoveProcessed(object callbackData, bool targetVerified)
		{
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusUpProcessed(object callbackData, bool targetVerified)
		{
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060035A4 RID: 13732 RVA: 0x001406F4 File Offset: 0x0013ECF4
		public UIElement Element
		{
			get
			{
				if (this._pic == null)
				{
					return null;
				}
				return this._pic.Element;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x0014070C File Offset: 0x0013ED0C
		public Rect ElementBounds
		{
			get
			{
				if (this._pic == null)
				{
					return default(Rect);
				}
				return this._pic.Rect;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060035A6 RID: 13734 RVA: 0x00140736 File Offset: 0x0013ED36
		// (set) Token: 0x060035A7 RID: 13735 RVA: 0x00140740 File Offset: 0x0013ED40
		public bool Enabled
		{
			get
			{
				return this.__enabled;
			}
			set
			{
				if (this._pic != null)
				{
					this._pic.Element.VerifyAccess();
				}
				if (value != this.__enabled)
				{
					if (this._pic != null && this._pic.IsActiveForInput)
					{
						using (this._pic.Element.Dispatcher.DisableProcessing())
						{
							this._pic.ExecuteWithPotentialLock(delegate
							{
								this.__enabled = value;
								if (!value)
								{
									this.InvalidateIsActiveForInput();
									this.OnEnabledChanged();
									return;
								}
								this.OnEnabledChanged();
								this.InvalidateIsActiveForInput();
							});
							return;
						}
					}
					this.__enabled = value;
					if (!value)
					{
						this.InvalidateIsActiveForInput();
						this.OnEnabledChanged();
						return;
					}
					this.OnEnabledChanged();
					this.InvalidateIsActiveForInput();
				}
			}
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnEnabledChanged()
		{
		}

		// Token: 0x060035A9 RID: 13737 RVA: 0x00140820 File Offset: 0x0013EE20
		internal void InvalidateIsActiveForInput()
		{
			bool flag = this._pic != null && (this.Enabled && this._pic.Contains(this)) && this._pic.IsActiveForInput;
			if (flag != this._activeForInput)
			{
				this._activeForInput = flag;
				this.OnIsActiveForInputChanged();
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060035AA RID: 13738 RVA: 0x00140873 File Offset: 0x0013EE73
		public bool IsActiveForInput
		{
			get
			{
				return this._activeForInput;
			}
		}

		// Token: 0x060035AB RID: 13739 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsActiveForInputChanged()
		{
		}

		// Token: 0x04002306 RID: 8966
		private volatile bool __enabled = true;

		// Token: 0x04002307 RID: 8967
		private bool _activeForInput;

		// Token: 0x04002308 RID: 8968
		private StylusPlugInCollection _pic;
	}
}
