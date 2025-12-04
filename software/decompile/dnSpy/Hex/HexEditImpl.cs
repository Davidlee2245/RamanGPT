using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000312 RID: 786
	internal sealed class HexEditImpl : HexEdit
	{
		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x0006E238 File Offset: 0x0006C438
		public override bool Canceled
		{
			get
			{
				return this.canceled;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x0006E240 File Offset: 0x0006C440
		public override HexBuffer Buffer
		{
			get
			{
				return this.hexBufferImpl;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x0006E248 File Offset: 0x0006C448
		public override bool HasEffectiveChanges
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x0006E24F File Offset: 0x0006C44F
		public override bool HasFailedChanges
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x0006E256 File Offset: 0x0006C456
		public HexEditImpl(HexBufferImpl hexBufferImpl, int? reiteratedVersionNumber, object editTag)
		{
			if (hexBufferImpl == null)
			{
				throw new ArgumentNullException("hexBufferImpl");
			}
			this.hexBufferImpl = hexBufferImpl;
			this.changes = new List<HexChange>();
			this.reiteratedVersionNumber = reiteratedVersionNumber;
			this.editTag = editTag;
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x0006E28D File Offset: 0x0006C48D
		public override void Apply()
		{
			if (this.Canceled || this.hasApplied)
			{
				throw new InvalidOperationException();
			}
			this.hasApplied = true;
			this.hexBufferImpl.ApplyChanges(this, this.changes, this.reiteratedVersionNumber, this.editTag);
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x0006E2CA File Offset: 0x0006C4CA
		public override void Cancel()
		{
			if (this.canceled)
			{
				return;
			}
			this.canceled = true;
			this.hexBufferImpl.Cancel(this);
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x0006E2E8 File Offset: 0x0006C4E8
		public override bool Replace(HexPosition position, byte value)
		{
			return this.ReplaceSafe(position, new byte[]
			{
				value
			});
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x0006E2FB File Offset: 0x0006C4FB
		public override bool Replace(HexPosition position, sbyte value)
		{
			return this.ReplaceSafe(position, new byte[]
			{
				(byte)value
			});
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x0006E30F File Offset: 0x0006C50F
		public override bool Replace(HexPosition position, short value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0006E31E File Offset: 0x0006C51E
		public override bool Replace(HexPosition position, ushort value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x0006E32D File Offset: 0x0006C52D
		public override bool Replace(HexPosition position, int value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x0006E33C File Offset: 0x0006C53C
		public override bool Replace(HexPosition position, uint value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0006E34B File Offset: 0x0006C54B
		public override bool Replace(HexPosition position, long value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x0006E35A File Offset: 0x0006C55A
		public override bool Replace(HexPosition position, ulong value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0006E369 File Offset: 0x0006C569
		public override bool Replace(HexPosition position, float value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0006E378 File Offset: 0x0006C578
		public override bool Replace(HexPosition position, double value)
		{
			return this.ReplaceSafe(position, BitConverter.GetBytes(value));
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x0006E388 File Offset: 0x0006C588
		public override bool Replace(HexPosition position, byte[] data, long index, long length)
		{
			byte[] newData = new byte[length];
			Array.Copy(data, index, newData, 0L, length);
			return this.ReplaceSafe(position, newData);
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x0006E3B4 File Offset: 0x0006C5B4
		private bool ReplaceSafe(HexPosition position, byte[] replaceWith)
		{
			HexSpan replaceSpan = new HexSpan(position, (ulong)((long)replaceWith.Length));
			return this.ReplaceSafe(replaceSpan, replaceWith);
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0006E3D4 File Offset: 0x0006C5D4
		private bool ReplaceSafe(HexSpan replaceSpan, byte[] replaceWith)
		{
			if (this.Canceled || this.hasApplied)
			{
				throw new InvalidOperationException();
			}
			if (replaceSpan.Length != (ulong)((long)replaceWith.Length))
			{
				throw new NotSupportedException("Must overwrite data");
			}
			if (replaceSpan.IsEmpty && (long)replaceWith.Length == 0L)
			{
				return true;
			}
			byte[] origData = this.hexBufferImpl.ReadBytes(replaceSpan);
			this.changes.Add(new HexChangeImpl(replaceSpan.Start, origData, replaceWith));
			return true;
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x0006E44F File Offset: 0x0006C64F
		public override void Dispose()
		{
			if (!this.Canceled && !this.hasApplied)
			{
				this.Cancel();
			}
		}

		// Token: 0x04000A59 RID: 2649
		private bool canceled;

		// Token: 0x04000A5A RID: 2650
		private readonly HexBufferImpl hexBufferImpl;

		// Token: 0x04000A5B RID: 2651
		private readonly List<HexChange> changes;

		// Token: 0x04000A5C RID: 2652
		private readonly int? reiteratedVersionNumber;

		// Token: 0x04000A5D RID: 2653
		private readonly object editTag;

		// Token: 0x04000A5E RID: 2654
		private bool hasApplied;
	}
}
