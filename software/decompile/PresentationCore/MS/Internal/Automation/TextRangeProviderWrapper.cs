using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Automation.Text;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace MS.Internal.Automation
{
	// Token: 0x02000309 RID: 777
	internal class TextRangeProviderWrapper : MarshalByRefObject, ITextRangeProvider
	{
		// Token: 0x06002082 RID: 8322 RVA: 0x000E9AA5 File Offset: 0x000E80A5
		internal TextRangeProviderWrapper(AutomationPeer peer, ITextRangeProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000E9ABB File Offset: 0x000E80BB
		public ITextRangeProvider Clone()
		{
			return (ITextRangeProvider)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Clone), null);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000E9ADC File Offset: 0x000E80DC
		public bool Compare(ITextRangeProvider range)
		{
			if (!(range is TextRangeProviderWrapper))
			{
				throw new ArgumentException(SR.Get("TextRangeProvider_InvalidRangeProvider", new object[]
				{
					"range"
				}));
			}
			return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Compare), range);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000E9B2C File Offset: 0x000E812C
		public int CompareEndpoints(TextPatternRangeEndpoint endpoint, ITextRangeProvider targetRange, TextPatternRangeEndpoint targetEndpoint)
		{
			if (!(targetRange is TextRangeProviderWrapper))
			{
				throw new ArgumentException(SR.Get("TextRangeProvider_InvalidRangeProvider", new object[]
				{
					"targetRange"
				}));
			}
			object[] arg = new object[]
			{
				endpoint,
				targetRange,
				targetEndpoint
			};
			return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.CompareEndpoints), arg);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000E9B9C File Offset: 0x000E819C
		public void ExpandToEnclosingUnit(TextUnit unit)
		{
			object[] arg = new object[]
			{
				unit
			};
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.ExpandToEnclosingUnit), arg);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000E9BD4 File Offset: 0x000E81D4
		public ITextRangeProvider FindAttribute(int attribute, object val, bool backward)
		{
			object[] arg = new object[]
			{
				attribute,
				val,
				backward
			};
			return (ITextRangeProvider)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.FindAttribute), arg);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000E9C1C File Offset: 0x000E821C
		public ITextRangeProvider FindText(string text, bool backward, bool ignoreCase)
		{
			object[] arg = new object[]
			{
				text,
				backward,
				ignoreCase
			};
			return (ITextRangeProvider)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.FindText), arg);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000E9C64 File Offset: 0x000E8264
		public object GetAttributeValue(int attribute)
		{
			object[] arg = new object[]
			{
				attribute
			};
			return ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetAttributeValue), arg);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000E9C99 File Offset: 0x000E8299
		public double[] GetBoundingRectangles()
		{
			return (double[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetBoundingRectangles), null);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000E9CB8 File Offset: 0x000E82B8
		public IRawElementProviderSimple GetEnclosingElement()
		{
			return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetEnclosingElement), null);
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000E9CD8 File Offset: 0x000E82D8
		public string GetText(int maxLength)
		{
			object[] arg = new object[]
			{
				maxLength
			};
			return (string)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetText), arg);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000E9D14 File Offset: 0x000E8314
		public int Move(TextUnit unit, int count)
		{
			object[] arg = new object[]
			{
				unit,
				count
			};
			return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Move), arg);
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000E9D58 File Offset: 0x000E8358
		public int MoveEndpointByUnit(TextPatternRangeEndpoint endpoint, TextUnit unit, int count)
		{
			object[] arg = new object[]
			{
				endpoint,
				unit,
				count
			};
			return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.MoveEndpointByUnit), arg);
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000E9DA4 File Offset: 0x000E83A4
		public void MoveEndpointByRange(TextPatternRangeEndpoint endpoint, ITextRangeProvider targetRange, TextPatternRangeEndpoint targetEndpoint)
		{
			if (!(targetRange is TextRangeProviderWrapper))
			{
				throw new ArgumentException(SR.Get("TextRangeProvider_InvalidRangeProvider", new object[]
				{
					"targetRange"
				}));
			}
			object[] arg = new object[]
			{
				endpoint,
				targetRange,
				targetEndpoint
			};
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.MoveEndpointByRange), arg);
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000E9E0D File Offset: 0x000E840D
		public void Select()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Select), null);
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000E9E28 File Offset: 0x000E8428
		public void AddToSelection()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.AddToSelection), null);
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000E9E43 File Offset: 0x000E8443
		public void RemoveFromSelection()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.RemoveFromSelection), null);
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000E9E5E File Offset: 0x000E845E
		public void ScrollIntoView(bool alignToTop)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.ScrollIntoView), alignToTop);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000E9E7E File Offset: 0x000E847E
		public IRawElementProviderSimple[] GetChildren()
		{
			return (IRawElementProviderSimple[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetChildren), null);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000E9E9D File Offset: 0x000E849D
		internal static ITextRangeProvider WrapArgument(ITextRangeProvider argument, AutomationPeer peer)
		{
			if (argument == null)
			{
				return null;
			}
			if (argument is TextRangeProviderWrapper)
			{
				return argument;
			}
			return new TextRangeProviderWrapper(peer, argument);
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000E9EB8 File Offset: 0x000E84B8
		internal static ITextRangeProvider[] WrapArgument(ITextRangeProvider[] argument, AutomationPeer peer)
		{
			if (argument == null)
			{
				return null;
			}
			if (argument is TextRangeProviderWrapper[])
			{
				return argument;
			}
			ITextRangeProvider[] array = new ITextRangeProvider[argument.Length];
			for (int i = 0; i < argument.Length; i++)
			{
				array[i] = TextRangeProviderWrapper.WrapArgument(argument[i], peer);
			}
			return array;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000E9EF8 File Offset: 0x000E84F8
		internal static ITextRangeProvider UnwrapArgument(ITextRangeProvider argument)
		{
			if (argument is TextRangeProviderWrapper)
			{
				return ((TextRangeProviderWrapper)argument)._iface;
			}
			return argument;
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000E9F0F File Offset: 0x000E850F
		private object Clone(object unused)
		{
			return TextRangeProviderWrapper.WrapArgument(this._iface.Clone(), this._peer);
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000E9F28 File Offset: 0x000E8528
		private object Compare(object arg)
		{
			ITextRangeProvider argument = (ITextRangeProvider)arg;
			return this._iface.Compare(TextRangeProviderWrapper.UnwrapArgument(argument));
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x000E9F54 File Offset: 0x000E8554
		private object CompareEndpoints(object arg)
		{
			object[] array = (object[])arg;
			TextPatternRangeEndpoint endpoint = (TextPatternRangeEndpoint)array[0];
			ITextRangeProvider argument = (ITextRangeProvider)array[1];
			TextPatternRangeEndpoint targetEndpoint = (TextPatternRangeEndpoint)array[2];
			return this._iface.CompareEndpoints(endpoint, TextRangeProviderWrapper.UnwrapArgument(argument), targetEndpoint);
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x000E9F9C File Offset: 0x000E859C
		private object ExpandToEnclosingUnit(object arg)
		{
			TextUnit unit = (TextUnit)((object[])arg)[0];
			this._iface.ExpandToEnclosingUnit(unit);
			return null;
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000E9FC4 File Offset: 0x000E85C4
		private object FindAttribute(object arg)
		{
			object[] array = (object[])arg;
			int attribute = (int)array[0];
			object value = array[1];
			bool backward = (bool)array[2];
			return TextRangeProviderWrapper.WrapArgument(this._iface.FindAttribute(attribute, value, backward), this._peer);
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x000EA008 File Offset: 0x000E8608
		private object FindText(object arg)
		{
			object[] array = (object[])arg;
			string text = (string)array[0];
			bool backward = (bool)array[1];
			bool ignoreCase = (bool)array[2];
			return TextRangeProviderWrapper.WrapArgument(this._iface.FindText(text, backward, ignoreCase), this._peer);
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x000EA050 File Offset: 0x000E8650
		private object GetAttributeValue(object arg)
		{
			int attribute = (int)((object[])arg)[0];
			return this._iface.GetAttributeValue(attribute);
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x000EA077 File Offset: 0x000E8677
		private object GetBoundingRectangles(object unused)
		{
			return this._iface.GetBoundingRectangles();
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000EA084 File Offset: 0x000E8684
		private object GetEnclosingElement(object unused)
		{
			return this._iface.GetEnclosingElement();
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000EA094 File Offset: 0x000E8694
		private object GetText(object arg)
		{
			int maxLength = (int)((object[])arg)[0];
			return this._iface.GetText(maxLength);
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000EA0BC File Offset: 0x000E86BC
		private object Move(object arg)
		{
			object[] array = (object[])arg;
			TextUnit unit = (TextUnit)array[0];
			int count = (int)array[1];
			return this._iface.Move(unit, count);
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x000EA0F4 File Offset: 0x000E86F4
		private object MoveEndpointByUnit(object arg)
		{
			object[] array = (object[])arg;
			TextPatternRangeEndpoint endpoint = (TextPatternRangeEndpoint)array[0];
			TextUnit unit = (TextUnit)array[1];
			int count = (int)array[2];
			return this._iface.MoveEndpointByUnit(endpoint, unit, count);
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x000EA134 File Offset: 0x000E8734
		private object MoveEndpointByRange(object arg)
		{
			object[] array = (object[])arg;
			TextPatternRangeEndpoint endpoint = (TextPatternRangeEndpoint)array[0];
			ITextRangeProvider argument = (ITextRangeProvider)array[1];
			TextPatternRangeEndpoint targetEndpoint = (TextPatternRangeEndpoint)array[2];
			this._iface.MoveEndpointByRange(endpoint, TextRangeProviderWrapper.UnwrapArgument(argument), targetEndpoint);
			return null;
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x000EA175 File Offset: 0x000E8775
		private object Select(object unused)
		{
			this._iface.Select();
			return null;
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x000EA183 File Offset: 0x000E8783
		private object AddToSelection(object unused)
		{
			this._iface.AddToSelection();
			return null;
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x000EA191 File Offset: 0x000E8791
		private object RemoveFromSelection(object unused)
		{
			this._iface.RemoveFromSelection();
			return null;
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000EA1A0 File Offset: 0x000E87A0
		private object ScrollIntoView(object arg)
		{
			bool alignToTop = (bool)arg;
			this._iface.ScrollIntoView(alignToTop);
			return null;
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000EA1C1 File Offset: 0x000E87C1
		private object GetChildren(object unused)
		{
			return this._iface.GetChildren();
		}

		// Token: 0x04001568 RID: 5480
		private AutomationPeer _peer;

		// Token: 0x04001569 RID: 5481
		private ITextRangeProvider _iface;
	}
}
