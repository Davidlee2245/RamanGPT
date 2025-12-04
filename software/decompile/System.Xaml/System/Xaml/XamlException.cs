using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class XamlException : Exception
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x000206F4 File Offset: 0x0001F4F4
		public XamlException(string message, Exception innerException, int lineNumber, int linePosition) : base(message, innerException)
		{
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00020710 File Offset: 0x0001F510
		public XamlException(string message, Exception innerException) : base(message, innerException)
		{
			XamlException ex = innerException as XamlException;
			if (ex != null)
			{
				this.LineNumber = ex.LineNumber;
				this.LinePosition = ex.LinePosition;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00020747 File Offset: 0x0001F547
		internal void SetLineInfo(int lineNumber, int linePosition)
		{
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00020758 File Offset: 0x0001F558
		public override string Message
		{
			get
			{
				if (this.LineNumber == 0)
				{
					return base.Message;
				}
				if (this.LinePosition != 0)
				{
					return SR.Get("LineNumberAndPosition", new object[]
					{
						base.Message,
						this.LineNumber,
						this.LinePosition
					});
				}
				return SR.Get("LineNumberOnly", new object[]
				{
					base.Message,
					this.LineNumber
				});
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001FB RID: 507 RVA: 0x000207D9 File Offset: 0x0001F5D9
		// (set) Token: 0x060001FC RID: 508 RVA: 0x000207E1 File Offset: 0x0001F5E1
		public int LineNumber { get; protected set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000207EA File Offset: 0x0001F5EA
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000207F2 File Offset: 0x0001F5F2
		public int LinePosition { get; protected set; }

		// Token: 0x060001FF RID: 511 RVA: 0x000207FB File Offset: 0x0001F5FB
		public XamlException()
		{
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00020803 File Offset: 0x0001F603
		public XamlException(string message) : base(message)
		{
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0002080C File Offset: 0x0001F60C
		protected XamlException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.LineNumber = info.GetInt32("Line");
			this.LinePosition = info.GetInt32("Offset");
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00020846 File Offset: 0x0001F646
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("Line", this.LineNumber);
			info.AddValue("Offset", this.LinePosition);
			base.GetObjectData(info, context);
		}
	}
}
