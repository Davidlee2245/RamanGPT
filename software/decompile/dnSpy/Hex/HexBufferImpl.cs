using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200030C RID: 780
	internal sealed class HexBufferImpl : HexBuffer
	{
		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x0006AEDB File Offset: 0x000690DB
		public override bool IsVolatile
		{
			get
			{
				return this.stream.IsVolatile;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x0006AEE8 File Offset: 0x000690E8
		public override bool IsReadOnly
		{
			get
			{
				return this.stream.IsReadOnly;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x0006AEF5 File Offset: 0x000690F5
		public override HexSpan Span
		{
			get
			{
				return this.stream.Span;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x0006AF02 File Offset: 0x00069102
		public override string Name
		{
			get
			{
				return this.stream.Name;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x0006AF0F File Offset: 0x0006910F
		public override HexVersion Version
		{
			get
			{
				return this.currentHexVersion;
			}
		}

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06001B0F RID: 6927 RVA: 0x0006AF18 File Offset: 0x00069118
		// (remove) Token: 0x06001B10 RID: 6928 RVA: 0x0006AF50 File Offset: 0x00069150
		public override event EventHandler<HexContentChangingEventArgs> Changing;

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06001B11 RID: 6929 RVA: 0x0006AF88 File Offset: 0x00069188
		// (remove) Token: 0x06001B12 RID: 6930 RVA: 0x0006AFC0 File Offset: 0x000691C0
		public override event EventHandler<HexContentChangedEventArgs> ChangedHighPriority;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06001B13 RID: 6931 RVA: 0x0006AFF8 File Offset: 0x000691F8
		// (remove) Token: 0x06001B14 RID: 6932 RVA: 0x0006B030 File Offset: 0x00069230
		public override event EventHandler<HexContentChangedEventArgs> Changed;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06001B15 RID: 6933 RVA: 0x0006B068 File Offset: 0x00069268
		// (remove) Token: 0x06001B16 RID: 6934 RVA: 0x0006B0A0 File Offset: 0x000692A0
		public override event EventHandler<HexContentChangedEventArgs> ChangedLowPriority;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06001B17 RID: 6935 RVA: 0x0006B0D8 File Offset: 0x000692D8
		// (remove) Token: 0x06001B18 RID: 6936 RVA: 0x0006B110 File Offset: 0x00069310
		public override event EventHandler PostChanged;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06001B19 RID: 6937 RVA: 0x0006B145 File Offset: 0x00069345
		// (remove) Token: 0x06001B1A RID: 6938 RVA: 0x0006B17D File Offset: 0x0006937D
		public override event EventHandler<HexBufferSpanInvalidatedEventArgs> BufferSpanInvalidated
		{
			add
			{
				if (this.bufferSpanInvalidated == null)
				{
					this.stream.BufferStreamSpanInvalidated += this.HexBufferStream_BufferStreamSpanInvalidated;
				}
				this.bufferSpanInvalidated = (EventHandler<HexBufferSpanInvalidatedEventArgs>)Delegate.Combine(this.bufferSpanInvalidated, value);
			}
			remove
			{
				this.bufferSpanInvalidated = (EventHandler<HexBufferSpanInvalidatedEventArgs>)Delegate.Remove(this.bufferSpanInvalidated, value);
				if (this.bufferSpanInvalidated == null)
				{
					this.stream.BufferStreamSpanInvalidated -= this.HexBufferStream_BufferStreamSpanInvalidated;
				}
			}
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x0006B1B5 File Offset: 0x000693B5
		public HexBufferImpl(HexBufferStream stream, HexTags tags, bool disposeStream) : base(tags)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.disposeStream = disposeStream;
			this.currentHexVersion = new HexVersionImpl(this, 0, 0);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x0006B1E9 File Offset: 0x000693E9
		public override void Refresh()
		{
			this.VerifyAccess();
			if (this.stream.IsVolatile)
			{
				this.stream.ClearCache();
				EventHandler<HexBufferSpanInvalidatedEventArgs> eventHandler = this.bufferSpanInvalidated;
				if (eventHandler == null)
				{
					return;
				}
				eventHandler(this, new HexBufferSpanInvalidatedEventArgs(this.Span));
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x0006B225 File Offset: 0x00069425
		private void HexBufferStream_BufferStreamSpanInvalidated(object sender, HexBufferStreamSpanInvalidatedEventArgs e)
		{
			EventHandler<HexBufferSpanInvalidatedEventArgs> eventHandler = this.bufferSpanInvalidated;
			if (eventHandler == null)
			{
				return;
			}
			eventHandler(this, new HexBufferSpanInvalidatedEventArgs(e.Span));
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x0006B243 File Offset: 0x00069443
		private void CreateNewVersion(IList<HexChange> changes, int? reiteratedVersionNumber = null)
		{
			this.currentHexVersion = this.currentHexVersion.SetChanges(changes, reiteratedVersionNumber);
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x0006B258 File Offset: 0x00069458
		private bool CheckAccess()
		{
			return this.ownerThread == null || this.ownerThread == Thread.CurrentThread;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x0006B271 File Offset: 0x00069471
		private void VerifyAccess()
		{
			if (!this.CheckAccess())
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x0006B281 File Offset: 0x00069481
		public override bool EditInProgress
		{
			get
			{
				return this.hexEditInProgress != null;
			}
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x0006B28C File Offset: 0x0006948C
		public override bool CheckEditAccess()
		{
			return this.CheckAccess();
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x0006B294 File Offset: 0x00069494
		public override void TakeThreadOwnership()
		{
			if (this.ownerThread != null && this.ownerThread != Thread.CurrentThread)
			{
				throw new InvalidOperationException();
			}
			this.ownerThread = Thread.CurrentThread;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x0006B2BC File Offset: 0x000694BC
		public override HexSpanInfo GetSpanInfo(HexPosition position)
		{
			if (position >= HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			return this.stream.GetSpanInfo(position);
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x0006B2E4 File Offset: 0x000694E4
		public override HexEdit CreateEdit()
		{
			return this.CreateEdit(null, null);
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x0006B304 File Offset: 0x00069504
		public override HexEdit CreateEdit(int? reiteratedVersionNumber, object editTag)
		{
			this.VerifyAccess();
			if (this.EditInProgress)
			{
				throw new InvalidOperationException("An edit operation is in progress");
			}
			return this.hexEditInProgress = new HexEditImpl(this, reiteratedVersionNumber, editTag);
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x0006B33B File Offset: 0x0006953B
		internal void Cancel(HexEditImpl hexEdit)
		{
			this.VerifyAccess();
			if (hexEdit != this.hexEditInProgress)
			{
				throw new InvalidOperationException();
			}
			this.hexEditInProgress = null;
			EventHandler postChanged = this.PostChanged;
			if (postChanged == null)
			{
				return;
			}
			postChanged(this, EventArgs.Empty);
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0006B370 File Offset: 0x00069570
		private bool RaiseChangingGetIsCanceled(object editTag)
		{
			EventHandler<HexContentChangingEventArgs> c = this.Changing;
			if (c == null)
			{
				return false;
			}
			Action<HexContentChangingEventArgs> cancelAction = null;
			HexContentChangingEventArgs args = new HexContentChangingEventArgs(this.Version, editTag, cancelAction);
			Delegate[] invocationList = c.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				((EventHandler<HexContentChangingEventArgs>)invocationList[i])(this, args);
				if (args.Canceled)
				{
					break;
				}
			}
			return args.Canceled;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0006B3D0 File Offset: 0x000695D0
		internal void ApplyChanges(HexEditImpl hexEdit, List<HexChange> changes, int? reiteratedVersionNumber, object editTag)
		{
			this.VerifyAccess();
			if (hexEdit != this.hexEditInProgress)
			{
				throw new InvalidOperationException();
			}
			this.hexEditInProgress = null;
			if (this.RaiseChangingGetIsCanceled(editTag))
			{
				EventHandler postChanged = this.PostChanged;
				if (postChanged == null)
				{
					return;
				}
				postChanged(this, EventArgs.Empty);
				return;
			}
			else
			{
				if (changes.Count != 0)
				{
					changes.Sort(HexBufferImpl.ReverseOldPositionSorter.Instance);
					for (int i = 1; i < changes.Count; i++)
					{
						if (changes[i - 1].OldSpan.OverlapsWith(changes[i].OldSpan))
						{
							throw new InvalidOperationException("Two edit operations overlap");
						}
					}
					HexVersion beforeVersion = this.Version;
					foreach (HexChange change in changes)
					{
						this.stream.Write(change.OldPosition, change.NewData);
					}
					this.CreateNewVersion(changes, reiteratedVersionNumber);
					HexVersion afterVersion = this.Version;
					HexContentChangedEventArgs args = null;
					EventHandler<HexContentChangedEventArgs> changedHighPriority = this.ChangedHighPriority;
					if (changedHighPriority != null)
					{
						HexContentChangedEventArgs e;
						if ((e = args) == null)
						{
							e = (args = new HexContentChangedEventArgs(beforeVersion, afterVersion, editTag));
						}
						changedHighPriority(this, e);
					}
					EventHandler<HexContentChangedEventArgs> changed = this.Changed;
					if (changed != null)
					{
						HexContentChangedEventArgs e2;
						if ((e2 = args) == null)
						{
							e2 = (args = new HexContentChangedEventArgs(beforeVersion, afterVersion, editTag));
						}
						changed(this, e2);
					}
					EventHandler<HexContentChangedEventArgs> changedLowPriority = this.ChangedLowPriority;
					if (changedLowPriority != null)
					{
						HexContentChangedEventArgs e3;
						if ((e3 = args) == null)
						{
							e3 = new HexContentChangedEventArgs(beforeVersion, afterVersion, editTag);
						}
						changedLowPriority(this, e3);
					}
				}
				EventHandler postChanged2 = this.PostChanged;
				if (postChanged2 == null)
				{
					return;
				}
				postChanged2(this, EventArgs.Empty);
				return;
			}
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x0006B55C File Offset: 0x0006975C
		public override int TryReadByte(HexPosition position)
		{
			return this.stream.TryReadByte(position);
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x0006B56A File Offset: 0x0006976A
		public override byte ReadByte(HexPosition position)
		{
			return this.stream.ReadByte(position);
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x0006B578 File Offset: 0x00069778
		public override sbyte ReadSByte(HexPosition position)
		{
			return this.stream.ReadSByte(position);
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x0006B586 File Offset: 0x00069786
		public override short ReadInt16(HexPosition position)
		{
			return this.stream.ReadInt16(position);
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x0006B594 File Offset: 0x00069794
		public override ushort ReadUInt16(HexPosition position)
		{
			return this.stream.ReadUInt16(position);
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x0006B5A2 File Offset: 0x000697A2
		public override int ReadInt32(HexPosition position)
		{
			return this.stream.ReadInt32(position);
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x0006B5B0 File Offset: 0x000697B0
		public override uint ReadUInt32(HexPosition position)
		{
			return this.stream.ReadUInt32(position);
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x0006B5BE File Offset: 0x000697BE
		public override long ReadInt64(HexPosition position)
		{
			return this.stream.ReadInt64(position);
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x0006B5CC File Offset: 0x000697CC
		public override ulong ReadUInt64(HexPosition position)
		{
			return this.stream.ReadUInt64(position);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x0006B5DA File Offset: 0x000697DA
		public override float ReadSingle(HexPosition position)
		{
			return this.stream.ReadSingle(position);
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x0006B5E8 File Offset: 0x000697E8
		public override double ReadDouble(HexPosition position)
		{
			return this.stream.ReadDouble(position);
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x0006B5F6 File Offset: 0x000697F6
		public override short ReadInt16BigEndian(HexPosition position)
		{
			return this.stream.ReadInt16BigEndian(position);
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x0006B604 File Offset: 0x00069804
		public override ushort ReadUInt16BigEndian(HexPosition position)
		{
			return this.stream.ReadUInt16BigEndian(position);
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x0006B612 File Offset: 0x00069812
		public override int ReadInt32BigEndian(HexPosition position)
		{
			return this.stream.ReadInt32BigEndian(position);
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x0006B620 File Offset: 0x00069820
		public override uint ReadUInt32BigEndian(HexPosition position)
		{
			return this.stream.ReadUInt32BigEndian(position);
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x0006B62E File Offset: 0x0006982E
		public override long ReadInt64BigEndian(HexPosition position)
		{
			return this.stream.ReadInt64BigEndian(position);
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x0006B63C File Offset: 0x0006983C
		public override ulong ReadUInt64BigEndian(HexPosition position)
		{
			return this.stream.ReadUInt64BigEndian(position);
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x0006B64A File Offset: 0x0006984A
		public override float ReadSingleBigEndian(HexPosition position)
		{
			return this.stream.ReadSingleBigEndian(position);
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x0006B658 File Offset: 0x00069858
		public override double ReadDoubleBigEndian(HexPosition position)
		{
			return this.stream.ReadDoubleBigEndian(position);
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x0006B666 File Offset: 0x00069866
		public override byte[] ReadBytes(HexPosition position, long length)
		{
			if (length != 0L)
			{
				return this.stream.ReadBytes(position, length);
			}
			return Array.Empty<byte>();
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x0006B67E File Offset: 0x0006987E
		public override byte[] ReadBytes(HexPosition position, ulong length)
		{
			if (length != 0UL)
			{
				return this.stream.ReadBytes(position, checked((long)length));
			}
			return Array.Empty<byte>();
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x0006B697 File Offset: 0x00069897
		public override void ReadBytes(HexPosition position, byte[] destination, long destinationIndex, long length)
		{
			this.stream.ReadBytes(position, destination, destinationIndex, length);
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x0006B6A9 File Offset: 0x000698A9
		public override HexBytes ReadHexBytes(HexPosition position, long length)
		{
			return this.stream.ReadHexBytes(position, length);
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x0006B6B8 File Offset: 0x000698B8
		public override byte[] ReadBytes(HexSpan span)
		{
			if (span.Length >= HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			return this.ReadBytes(span.Start, span.Length.ToUInt64());
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x0006B6FF File Offset: 0x000698FF
		protected override void DisposeCore()
		{
			if (this.disposeStream)
			{
				HexBufferStream hexBufferStream = this.stream;
				if (hexBufferStream != null)
				{
					hexBufferStream.Dispose();
				}
			}
			this.stream = null;
		}

		// Token: 0x04000A1C RID: 2588
		private EventHandler<HexBufferSpanInvalidatedEventArgs> bufferSpanInvalidated;

		// Token: 0x04000A1D RID: 2589
		private HexBufferStream stream;

		// Token: 0x04000A1E RID: 2590
		private HexVersionImpl currentHexVersion;

		// Token: 0x04000A1F RID: 2591
		private readonly bool disposeStream;

		// Token: 0x04000A20 RID: 2592
		private Thread ownerThread;

		// Token: 0x04000A21 RID: 2593
		private HexEditImpl hexEditInProgress;

		// Token: 0x02000A11 RID: 2577
		private sealed class ReverseOldPositionSorter : IComparer<HexChange>
		{
			// Token: 0x06004151 RID: 16721 RVA: 0x000F3668 File Offset: 0x000F1868
			public int Compare([AllowNull] HexChange x, [AllowNull] HexChange y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				return y.OldPosition.CompareTo(x.OldPosition);
			}

			// Token: 0x04001B7E RID: 7038
			public static readonly HexBufferImpl.ReverseOldPositionSorter Instance = new HexBufferImpl.ReverseOldPositionSorter();
		}
	}
}
