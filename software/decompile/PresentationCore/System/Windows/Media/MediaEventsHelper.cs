using System;
using System.IO;
using System.Text;
using System.Windows.Threading;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200067D RID: 1661
	internal class MediaEventsHelper : IInvokable
	{
		// Token: 0x06004241 RID: 16961 RVA: 0x00168014 File Offset: 0x00166614
		internal MediaEventsHelper(MediaPlayer mediaPlayer)
		{
			this._mediaOpened = new DispatcherOperationCallback(this.OnMediaOpened);
			this.DispatcherMediaOpened += this._mediaOpened;
			this._mediaFailed = new DispatcherOperationCallback(this.OnMediaFailed);
			this.DispatcherMediaFailed += this._mediaFailed;
			this._mediaPrerolled = new DispatcherOperationCallback(this.OnMediaPrerolled);
			this.DispatcherMediaPrerolled += this._mediaPrerolled;
			this._mediaEnded = new DispatcherOperationCallback(this.OnMediaEnded);
			this.DispatcherMediaEnded += this._mediaEnded;
			this._bufferingStarted = new DispatcherOperationCallback(this.OnBufferingStarted);
			this.DispatcherBufferingStarted += this._bufferingStarted;
			this._bufferingEnded = new DispatcherOperationCallback(this.OnBufferingEnded);
			this.DispatcherBufferingEnded += this._bufferingEnded;
			this._scriptCommand = new DispatcherOperationCallback(this.OnScriptCommand);
			this.DispatcherScriptCommand += this._scriptCommand;
			this._newFrame = new DispatcherOperationCallback(this.OnNewFrame);
			this.DispatcherMediaNewFrame += this._newFrame;
			this.SetSender(mediaPlayer);
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x00168176 File Offset: 0x00166776
		internal static void CreateMediaEventsHelper(MediaPlayer mediaPlayer, out MediaEventsHelper eventsHelper, out SafeMILHandle unmanagedProxy)
		{
			eventsHelper = new MediaEventsHelper(mediaPlayer);
			unmanagedProxy = EventProxyWrapper.CreateEventProxyWrapper(eventsHelper);
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x00168189 File Offset: 0x00166789
		internal void SetSender(MediaPlayer sender)
		{
			this._sender = sender;
			this._dispatcher = sender.Dispatcher;
		}

		// Token: 0x140001B2 RID: 434
		// (add) Token: 0x06004244 RID: 16964 RVA: 0x0016819E File Offset: 0x0016679E
		// (remove) Token: 0x06004245 RID: 16965 RVA: 0x001681AC File Offset: 0x001667AC
		internal event EventHandler<ExceptionEventArgs> MediaFailed
		{
			add
			{
				this._mediaFailedHelper.AddEvent(value);
			}
			remove
			{
				this._mediaFailedHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B3 RID: 435
		// (add) Token: 0x06004246 RID: 16966 RVA: 0x001681BA File Offset: 0x001667BA
		// (remove) Token: 0x06004247 RID: 16967 RVA: 0x001681C8 File Offset: 0x001667C8
		internal event EventHandler MediaOpened
		{
			add
			{
				this._mediaOpenedHelper.AddEvent(value);
			}
			remove
			{
				this._mediaOpenedHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B4 RID: 436
		// (add) Token: 0x06004248 RID: 16968 RVA: 0x001681D6 File Offset: 0x001667D6
		// (remove) Token: 0x06004249 RID: 16969 RVA: 0x001681E4 File Offset: 0x001667E4
		internal event EventHandler MediaPrerolled
		{
			add
			{
				this._mediaPrerolledHelper.AddEvent(value);
			}
			remove
			{
				this._mediaPrerolledHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B5 RID: 437
		// (add) Token: 0x0600424A RID: 16970 RVA: 0x001681F2 File Offset: 0x001667F2
		// (remove) Token: 0x0600424B RID: 16971 RVA: 0x00168200 File Offset: 0x00166800
		internal event EventHandler MediaEnded
		{
			add
			{
				this._mediaEndedHelper.AddEvent(value);
			}
			remove
			{
				this._mediaEndedHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B6 RID: 438
		// (add) Token: 0x0600424C RID: 16972 RVA: 0x0016820E File Offset: 0x0016680E
		// (remove) Token: 0x0600424D RID: 16973 RVA: 0x0016821C File Offset: 0x0016681C
		internal event EventHandler BufferingStarted
		{
			add
			{
				this._bufferingStartedHelper.AddEvent(value);
			}
			remove
			{
				this._bufferingStartedHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B7 RID: 439
		// (add) Token: 0x0600424E RID: 16974 RVA: 0x0016822A File Offset: 0x0016682A
		// (remove) Token: 0x0600424F RID: 16975 RVA: 0x00168238 File Offset: 0x00166838
		internal event EventHandler BufferingEnded
		{
			add
			{
				this._bufferingEndedHelper.AddEvent(value);
			}
			remove
			{
				this._bufferingEndedHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B8 RID: 440
		// (add) Token: 0x06004250 RID: 16976 RVA: 0x00168246 File Offset: 0x00166846
		// (remove) Token: 0x06004251 RID: 16977 RVA: 0x00168254 File Offset: 0x00166854
		internal event EventHandler<MediaScriptCommandEventArgs> ScriptCommand
		{
			add
			{
				this._scriptCommandHelper.AddEvent(value);
			}
			remove
			{
				this._scriptCommandHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001B9 RID: 441
		// (add) Token: 0x06004252 RID: 16978 RVA: 0x00168262 File Offset: 0x00166862
		// (remove) Token: 0x06004253 RID: 16979 RVA: 0x00168270 File Offset: 0x00166870
		internal event EventHandler NewFrame
		{
			add
			{
				this._newFrameHelper.AddEvent(value);
			}
			remove
			{
				this._newFrameHelper.RemoveEvent(value);
			}
		}

		// Token: 0x06004254 RID: 16980 RVA: 0x0016827E File Offset: 0x0016687E
		internal void RaiseMediaFailed(Exception e)
		{
			if (this.DispatcherMediaFailed != null)
			{
				this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherMediaFailed, new ExceptionEventArgs(e));
			}
		}

		// Token: 0x06004255 RID: 16981 RVA: 0x001682A4 File Offset: 0x001668A4
		void IInvokable.RaiseEvent(byte[] buffer, int cb)
		{
			int num = 16;
			if (cb < num)
			{
				return;
			}
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(buffer)))
			{
				AVEvent avevent = (AVEvent)binaryReader.ReadUInt32();
				int hr = (int)binaryReader.ReadUInt32();
				switch (avevent)
				{
				case AVEvent.AVMediaOpened:
					if (this.DispatcherMediaOpened != null)
					{
						this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherMediaOpened, null);
					}
					break;
				case AVEvent.AVMediaEnded:
					if (this.DispatcherMediaEnded != null)
					{
						this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherMediaEnded, null);
					}
					break;
				case AVEvent.AVMediaFailed:
					this.RaiseMediaFailed(HRESULT.ConvertHRToException(hr));
					break;
				case AVEvent.AVMediaBufferingStarted:
					if (this.DispatcherBufferingStarted != null)
					{
						this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherBufferingStarted, null);
					}
					break;
				case AVEvent.AVMediaBufferingEnded:
					if (this.DispatcherBufferingEnded != null)
					{
						this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherBufferingEnded, null);
					}
					break;
				case AVEvent.AVMediaPrerolled:
					if (this.DispatcherMediaPrerolled != null)
					{
						this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherMediaPrerolled, null);
					}
					break;
				case AVEvent.AVMediaScriptCommand:
					this.HandleScriptCommand(binaryReader);
					break;
				case AVEvent.AVMediaNewFrame:
					if (this.DispatcherMediaNewFrame != null)
					{
						this._dispatcher.BeginInvoke(DispatcherPriority.Background, this.DispatcherMediaNewFrame, null);
					}
					break;
				}
			}
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x00168420 File Offset: 0x00166A20
		private void HandleScriptCommand(BinaryReader reader)
		{
			int stringLength = (int)reader.ReadUInt32();
			int stringLength2 = (int)reader.ReadUInt32();
			if (this.DispatcherScriptCommand != null)
			{
				string stringFromReader = this.GetStringFromReader(reader, stringLength);
				string stringFromReader2 = this.GetStringFromReader(reader, stringLength2);
				this._dispatcher.BeginInvoke(DispatcherPriority.Normal, this.DispatcherScriptCommand, new MediaScriptCommandEventArgs(stringFromReader, stringFromReader2));
			}
		}

		// Token: 0x06004257 RID: 16983 RVA: 0x00168470 File Offset: 0x00166A70
		private string GetStringFromReader(BinaryReader reader, int stringLength)
		{
			StringBuilder stringBuilder = new StringBuilder(stringLength);
			stringBuilder.Length = stringLength;
			for (int i = 0; i < stringLength; i++)
			{
				stringBuilder[i] = (char)reader.ReadUInt16();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x001684AA File Offset: 0x00166AAA
		private object OnMediaOpened(object o)
		{
			this._mediaOpenedHelper.InvokeEvents(this._sender, null);
			return null;
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x001684BF File Offset: 0x00166ABF
		private object OnMediaPrerolled(object o)
		{
			this._mediaPrerolledHelper.InvokeEvents(this._sender, null);
			return null;
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x001684D4 File Offset: 0x00166AD4
		private object OnMediaEnded(object o)
		{
			this._mediaEndedHelper.InvokeEvents(this._sender, null);
			return null;
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x001684E9 File Offset: 0x00166AE9
		private object OnBufferingStarted(object o)
		{
			this._bufferingStartedHelper.InvokeEvents(this._sender, null);
			return null;
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x001684FE File Offset: 0x00166AFE
		private object OnBufferingEnded(object o)
		{
			this._bufferingEndedHelper.InvokeEvents(this._sender, null);
			return null;
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x00168514 File Offset: 0x00166B14
		private object OnMediaFailed(object o)
		{
			ExceptionEventArgs args = (ExceptionEventArgs)o;
			this._mediaFailedHelper.InvokeEvents(this._sender, args);
			return null;
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x0016853C File Offset: 0x00166B3C
		private object OnScriptCommand(object o)
		{
			MediaScriptCommandEventArgs args = (MediaScriptCommandEventArgs)o;
			this._scriptCommandHelper.InvokeEvents(this._sender, args);
			return null;
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x00168563 File Offset: 0x00166B63
		private object OnNewFrame(object e)
		{
			this._newFrameHelper.InvokeEvents(this._sender, null);
			return null;
		}

		// Token: 0x140001BA RID: 442
		// (add) Token: 0x06004260 RID: 16992 RVA: 0x00168578 File Offset: 0x00166B78
		// (remove) Token: 0x06004261 RID: 16993 RVA: 0x001685B0 File Offset: 0x00166BB0
		private event DispatcherOperationCallback DispatcherMediaFailed;

		// Token: 0x140001BB RID: 443
		// (add) Token: 0x06004262 RID: 16994 RVA: 0x001685E8 File Offset: 0x00166BE8
		// (remove) Token: 0x06004263 RID: 16995 RVA: 0x00168620 File Offset: 0x00166C20
		private event DispatcherOperationCallback DispatcherMediaOpened;

		// Token: 0x140001BC RID: 444
		// (add) Token: 0x06004264 RID: 16996 RVA: 0x00168658 File Offset: 0x00166C58
		// (remove) Token: 0x06004265 RID: 16997 RVA: 0x00168690 File Offset: 0x00166C90
		private event DispatcherOperationCallback DispatcherMediaPrerolled;

		// Token: 0x140001BD RID: 445
		// (add) Token: 0x06004266 RID: 16998 RVA: 0x001686C8 File Offset: 0x00166CC8
		// (remove) Token: 0x06004267 RID: 16999 RVA: 0x00168700 File Offset: 0x00166D00
		private event DispatcherOperationCallback DispatcherMediaEnded;

		// Token: 0x140001BE RID: 446
		// (add) Token: 0x06004268 RID: 17000 RVA: 0x00168738 File Offset: 0x00166D38
		// (remove) Token: 0x06004269 RID: 17001 RVA: 0x00168770 File Offset: 0x00166D70
		private event DispatcherOperationCallback DispatcherBufferingStarted;

		// Token: 0x140001BF RID: 447
		// (add) Token: 0x0600426A RID: 17002 RVA: 0x001687A8 File Offset: 0x00166DA8
		// (remove) Token: 0x0600426B RID: 17003 RVA: 0x001687E0 File Offset: 0x00166DE0
		private event DispatcherOperationCallback DispatcherBufferingEnded;

		// Token: 0x140001C0 RID: 448
		// (add) Token: 0x0600426C RID: 17004 RVA: 0x00168818 File Offset: 0x00166E18
		// (remove) Token: 0x0600426D RID: 17005 RVA: 0x00168850 File Offset: 0x00166E50
		private event DispatcherOperationCallback DispatcherScriptCommand;

		// Token: 0x140001C1 RID: 449
		// (add) Token: 0x0600426E RID: 17006 RVA: 0x00168888 File Offset: 0x00166E88
		// (remove) Token: 0x0600426F RID: 17007 RVA: 0x001688C0 File Offset: 0x00166EC0
		private event DispatcherOperationCallback DispatcherMediaNewFrame;

		// Token: 0x040029DC RID: 10716
		private MediaPlayer _sender;

		// Token: 0x040029DD RID: 10717
		private Dispatcher _dispatcher;

		// Token: 0x040029DE RID: 10718
		private DispatcherOperationCallback _mediaOpened;

		// Token: 0x040029DF RID: 10719
		private DispatcherOperationCallback _mediaFailed;

		// Token: 0x040029E0 RID: 10720
		private DispatcherOperationCallback _mediaPrerolled;

		// Token: 0x040029E1 RID: 10721
		private DispatcherOperationCallback _mediaEnded;

		// Token: 0x040029E2 RID: 10722
		private DispatcherOperationCallback _bufferingStarted;

		// Token: 0x040029E3 RID: 10723
		private DispatcherOperationCallback _bufferingEnded;

		// Token: 0x040029E4 RID: 10724
		private DispatcherOperationCallback _scriptCommand;

		// Token: 0x040029E5 RID: 10725
		private DispatcherOperationCallback _newFrame;

		// Token: 0x040029E6 RID: 10726
		private UniqueEventHelper<ExceptionEventArgs> _mediaFailedHelper = new UniqueEventHelper<ExceptionEventArgs>();

		// Token: 0x040029E7 RID: 10727
		private UniqueEventHelper _mediaOpenedHelper = new UniqueEventHelper();

		// Token: 0x040029E8 RID: 10728
		private UniqueEventHelper _mediaPrerolledHelper = new UniqueEventHelper();

		// Token: 0x040029E9 RID: 10729
		private UniqueEventHelper _mediaEndedHelper = new UniqueEventHelper();

		// Token: 0x040029EA RID: 10730
		private UniqueEventHelper _bufferingStartedHelper = new UniqueEventHelper();

		// Token: 0x040029EB RID: 10731
		private UniqueEventHelper _bufferingEndedHelper = new UniqueEventHelper();

		// Token: 0x040029EC RID: 10732
		private UniqueEventHelper<MediaScriptCommandEventArgs> _scriptCommandHelper = new UniqueEventHelper<MediaScriptCommandEventArgs>();

		// Token: 0x040029ED RID: 10733
		private UniqueEventHelper _newFrameHelper = new UniqueEventHelper();
	}
}
