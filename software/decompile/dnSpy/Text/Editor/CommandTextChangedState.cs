using System;
using System.Threading;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000141 RID: 321
	internal sealed class CommandTextChangedState : IDisposable
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x000319C3 File Offset: 0x0002FBC3
		public CancellationToken CancellationToken { get; }

		// Token: 0x06000A96 RID: 2710 RVA: 0x000319CB File Offset: 0x0002FBCB
		public CommandTextChangedState(int version)
		{
			this.cancellationTokenSource = new CancellationTokenSource();
			this.CancellationToken = this.cancellationTokenSource.Token;
			this.version = version;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000319F6 File Offset: 0x0002FBF6
		public void Cancel()
		{
			this.cancellationTokenSource.Cancel();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00031A03 File Offset: 0x0002FC03
		public void CancelIfSameVersion(int version)
		{
			if (this.version == version)
			{
				this.cancellationTokenSource.Cancel();
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00031A19 File Offset: 0x0002FC19
		public void Dispose()
		{
			this.cancellationTokenSource.Dispose();
			this.hasDisposed = true;
		}

		// Token: 0x0400038B RID: 907
		private readonly CancellationTokenSource cancellationTokenSource;

		// Token: 0x0400038C RID: 908
		private readonly int version;

		// Token: 0x0400038D RID: 909
		private bool hasDisposed;
	}
}
