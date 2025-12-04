using System;
using System.IO;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.MVVM.Dialogs;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004DD RID: 1245
	internal sealed class HexBufferDataSaver : IProgressTask
	{
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002859 RID: 10329 RVA: 0x000A85A5 File Offset: 0x000A67A5
		public bool IsIndeterminate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x000A85A8 File Offset: 0x000A67A8
		public double ProgressMinimum
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x0600285B RID: 10331 RVA: 0x000A85B3 File Offset: 0x000A67B3
		public double ProgressMaximum
		{
			get
			{
				return (double)this.progressMaximum;
			}
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x000A85BC File Offset: 0x000A67BC
		public HexBufferDataSaver(HexBuffer buffer, HexSpan span, string filename)
		{
			this.buffer = buffer;
			this.span = span;
			this.filename = filename;
			ulong len = span.IsFull ? ulong.MaxValue : span.Length.ToUInt64();
			if (len + 65536UL - 1UL < len)
			{
				this.progressMaximum = 281474976710656L;
				return;
			}
			this.progressMaximum = (long)((len + 65536UL - 1UL) / 65536UL);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x000A8638 File Offset: 0x000A6838
		public void Execute(IProgress progress)
		{
			progress.SetDescription(this.filename);
			FileStream file = File.Create(this.filename);
			try
			{
				byte[] buf = new byte[65536];
				HexPosition pos = this.span.Start;
				long currentProgress = 0L;
				while (pos < this.span.End)
				{
					progress.ThrowIfCancellationRequested();
					progress.SetTotalProgress((double)currentProgress);
					currentProgress += 1L;
					ulong left = (this.span.End - pos).ToUInt64();
					if (left == 0UL)
					{
						left = ulong.MaxValue;
					}
					int size = (left > (ulong)((long)buf.Length)) ? buf.Length : ((int)left);
					this.buffer.ReadBytes(pos, buf, 0L, (long)size);
					file.Write(buf, 0, size);
					pos += (ulong)((long)size);
				}
				progress.SetTotalProgress((double)currentProgress);
			}
			catch
			{
				file.Dispose();
				try
				{
					File.Delete(this.filename);
				}
				catch
				{
				}
				throw;
			}
			finally
			{
				file.Dispose();
			}
		}

		// Token: 0x04000F92 RID: 3986
		private readonly HexBuffer buffer;

		// Token: 0x04000F93 RID: 3987
		private readonly long progressMaximum;

		// Token: 0x04000F94 RID: 3988
		private readonly string filename;

		// Token: 0x04000F95 RID: 3989
		private readonly HexSpan span;

		// Token: 0x04000F96 RID: 3990
		private const int BUF_SIZE = 65536;
	}
}
