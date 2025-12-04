using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace MS.Internal.Automation
{
	// Token: 0x02000308 RID: 776
	internal class TextProviderWrapper : MarshalByRefObject, ITextProvider
	{
		// Token: 0x06002074 RID: 8308 RVA: 0x000E98DD File Offset: 0x000E7EDD
		private TextProviderWrapper(AutomationPeer peer, ITextProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000E98F3 File Offset: 0x000E7EF3
		public ITextRangeProvider[] GetSelection()
		{
			return (ITextRangeProvider[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetSelection), null);
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000E9912 File Offset: 0x000E7F12
		public ITextRangeProvider[] GetVisibleRanges()
		{
			return (ITextRangeProvider[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetVisibleRanges), null);
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000E9934 File Offset: 0x000E7F34
		public ITextRangeProvider RangeFromChild(IRawElementProviderSimple childElement)
		{
			if (!(childElement is ElementProxy))
			{
				throw new ArgumentException(SR.Get("TextProvider_InvalidChild", new object[]
				{
					"childElement"
				}));
			}
			return (ITextRangeProvider)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.RangeFromChild), childElement);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000E9984 File Offset: 0x000E7F84
		public ITextRangeProvider RangeFromPoint(Point screenLocation)
		{
			return (ITextRangeProvider)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.RangeFromPoint), screenLocation);
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x000E99A8 File Offset: 0x000E7FA8
		public ITextRangeProvider DocumentRange
		{
			get
			{
				return (ITextRangeProvider)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetDocumentRange), null);
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x000E99C7 File Offset: 0x000E7FC7
		public SupportedTextSelection SupportedTextSelection
		{
			get
			{
				return (SupportedTextSelection)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetSupportedTextSelection), null);
			}
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000E99E6 File Offset: 0x000E7FE6
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new TextProviderWrapper(peer, (ITextProvider)iface);
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000E99F4 File Offset: 0x000E7FF4
		private object GetSelection(object unused)
		{
			return TextRangeProviderWrapper.WrapArgument(this._iface.GetSelection(), this._peer);
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000E9A0C File Offset: 0x000E800C
		private object GetVisibleRanges(object unused)
		{
			return TextRangeProviderWrapper.WrapArgument(this._iface.GetVisibleRanges(), this._peer);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000E9A24 File Offset: 0x000E8024
		private object RangeFromChild(object arg)
		{
			IRawElementProviderSimple childElement = (IRawElementProviderSimple)arg;
			return TextRangeProviderWrapper.WrapArgument(this._iface.RangeFromChild(childElement), this._peer);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000E9A50 File Offset: 0x000E8050
		private object RangeFromPoint(object arg)
		{
			Point screenLocation = (Point)arg;
			return TextRangeProviderWrapper.WrapArgument(this._iface.RangeFromPoint(screenLocation), this._peer);
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000E9A7B File Offset: 0x000E807B
		private object GetDocumentRange(object unused)
		{
			return TextRangeProviderWrapper.WrapArgument(this._iface.DocumentRange, this._peer);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000E9A93 File Offset: 0x000E8093
		private object GetSupportedTextSelection(object unused)
		{
			return this._iface.SupportedTextSelection;
		}

		// Token: 0x04001566 RID: 5478
		private AutomationPeer _peer;

		// Token: 0x04001567 RID: 5479
		private ITextProvider _iface;
	}
}
