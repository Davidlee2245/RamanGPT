using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000126 RID: 294
	internal class ReadContentAsBinaryHelper
	{
		// Token: 0x06000D4D RID: 3405 RVA: 0x000A03E6 File Offset: 0x0009EFE6
		internal ReadContentAsBinaryHelper(XmlReader reader)
		{
			this._reader = reader;
			this._canReadValueChunk = reader.CanReadValueChunk;
			if (this._canReadValueChunk)
			{
				this._valueChunk = new char[256];
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x000A0419 File Offset: 0x0009F019
		internal static ReadContentAsBinaryHelper CreateOrReset(ReadContentAsBinaryHelper helper, XmlReader reader)
		{
			if (helper == null)
			{
				return new ReadContentAsBinaryHelper(reader);
			}
			helper.Reset();
			return helper;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000A042C File Offset: 0x0009F02C
		internal int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			switch (this._state)
			{
			case ReadContentAsBinaryHelper.State.None:
				if (!this._reader.CanReadContentAs())
				{
					throw this._reader.CreateReadContentAsException("ReadContentAsBase64");
				}
				if (!this.Init())
				{
					return 0;
				}
				break;
			case ReadContentAsBinaryHelper.State.InReadContent:
				if (this._decoder == this._base64Decoder)
				{
					return this.ReadContentAsBinary(buffer, index, count);
				}
				break;
			case ReadContentAsBinaryHelper.State.InReadElementContent:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			default:
				return 0;
			}
			this.InitBase64Decoder();
			return this.ReadContentAsBinary(buffer, index, count);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000A04F0 File Offset: 0x0009F0F0
		internal int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			switch (this._state)
			{
			case ReadContentAsBinaryHelper.State.None:
				if (!this._reader.CanReadContentAs())
				{
					throw this._reader.CreateReadContentAsException("ReadContentAsBinHex");
				}
				if (!this.Init())
				{
					return 0;
				}
				break;
			case ReadContentAsBinaryHelper.State.InReadContent:
				if (this._decoder == this._binHexDecoder)
				{
					return this.ReadContentAsBinary(buffer, index, count);
				}
				break;
			case ReadContentAsBinaryHelper.State.InReadElementContent:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			default:
				return 0;
			}
			this.InitBinHexDecoder();
			return this.ReadContentAsBinary(buffer, index, count);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x000A05B4 File Offset: 0x0009F1B4
		internal int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			switch (this._state)
			{
			case ReadContentAsBinaryHelper.State.None:
				if (this._reader.NodeType != XmlNodeType.Element)
				{
					throw this._reader.CreateReadElementContentAsException("ReadElementContentAsBase64");
				}
				if (!this.InitOnElement())
				{
					return 0;
				}
				break;
			case ReadContentAsBinaryHelper.State.InReadContent:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			case ReadContentAsBinaryHelper.State.InReadElementContent:
				if (this._decoder == this._base64Decoder)
				{
					return this.ReadElementContentAsBinary(buffer, index, count);
				}
				break;
			default:
				return 0;
			}
			this.InitBase64Decoder();
			return this.ReadElementContentAsBinary(buffer, index, count);
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x000A0678 File Offset: 0x0009F278
		internal int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			switch (this._state)
			{
			case ReadContentAsBinaryHelper.State.None:
				if (this._reader.NodeType != XmlNodeType.Element)
				{
					throw this._reader.CreateReadElementContentAsException("ReadElementContentAsBinHex");
				}
				if (!this.InitOnElement())
				{
					return 0;
				}
				break;
			case ReadContentAsBinaryHelper.State.InReadContent:
				throw new InvalidOperationException(SR.Xml_MixingBinaryContentMethods);
			case ReadContentAsBinaryHelper.State.InReadElementContent:
				if (this._decoder == this._binHexDecoder)
				{
					return this.ReadElementContentAsBinary(buffer, index, count);
				}
				break;
			default:
				return 0;
			}
			this.InitBinHexDecoder();
			return this.ReadElementContentAsBinary(buffer, index, count);
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000A073C File Offset: 0x0009F33C
		internal void Finish()
		{
			if (this._state != ReadContentAsBinaryHelper.State.None)
			{
				while (this.MoveToNextContentNode(true))
				{
				}
				if (this._state == ReadContentAsBinaryHelper.State.InReadElementContent)
				{
					if (this._reader.NodeType != XmlNodeType.EndElement)
					{
						throw new XmlException(SR.Xml_InvalidNodeType, this._reader.NodeType.ToString(), this._reader as IXmlLineInfo);
					}
					this._reader.Read();
				}
			}
			this.Reset();
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x000A07B3 File Offset: 0x0009F3B3
		internal void Reset()
		{
			this._state = ReadContentAsBinaryHelper.State.None;
			this._isEnd = false;
			this._valueOffset = 0;
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x000A07CA File Offset: 0x0009F3CA
		private bool Init()
		{
			if (!this.MoveToNextContentNode(false))
			{
				return false;
			}
			this._state = ReadContentAsBinaryHelper.State.InReadContent;
			this._isEnd = false;
			return true;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x000A07E8 File Offset: 0x0009F3E8
		private bool InitOnElement()
		{
			bool isEmptyElement = this._reader.IsEmptyElement;
			this._reader.Read();
			if (isEmptyElement)
			{
				return false;
			}
			if (this.MoveToNextContentNode(false))
			{
				this._state = ReadContentAsBinaryHelper.State.InReadElementContent;
				this._isEnd = false;
				return true;
			}
			if (this._reader.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this._reader.NodeType.ToString(), this._reader as IXmlLineInfo);
			}
			this._reader.Read();
			return false;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000A0876 File Offset: 0x0009F476
		private void InitBase64Decoder()
		{
			if (this._base64Decoder == null)
			{
				this._base64Decoder = new Base64Decoder();
			}
			else
			{
				this._base64Decoder.Reset();
			}
			this._decoder = this._base64Decoder;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000A08A4 File Offset: 0x0009F4A4
		private void InitBinHexDecoder()
		{
			if (this._binHexDecoder == null)
			{
				this._binHexDecoder = new BinHexDecoder();
			}
			else
			{
				this._binHexDecoder.Reset();
			}
			this._decoder = this._binHexDecoder;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000A08D4 File Offset: 0x0009F4D4
		private int ReadContentAsBinary(byte[] buffer, int index, int count)
		{
			if (this._isEnd)
			{
				this.Reset();
				return 0;
			}
			this._decoder.SetNextOutputBuffer(buffer, index, count);
			for (;;)
			{
				if (this._canReadValueChunk)
				{
					for (;;)
					{
						if (this._valueOffset < this._valueChunkLength)
						{
							int num = this._decoder.Decode(this._valueChunk, this._valueOffset, this._valueChunkLength - this._valueOffset);
							this._valueOffset += num;
						}
						if (this._decoder.IsFull)
						{
							goto Block_3;
						}
						if ((this._valueChunkLength = this._reader.ReadValueChunk(this._valueChunk, 0, 256)) == 0)
						{
							break;
						}
						this._valueOffset = 0;
					}
				}
				else
				{
					string value = this._reader.Value;
					int num2 = this._decoder.Decode(value, this._valueOffset, value.Length - this._valueOffset);
					this._valueOffset += num2;
					if (this._decoder.IsFull)
					{
						goto Block_5;
					}
				}
				this._valueOffset = 0;
				if (!this.MoveToNextContentNode(true))
				{
					goto Block_6;
				}
			}
			Block_3:
			return this._decoder.DecodedCount;
			Block_5:
			return this._decoder.DecodedCount;
			Block_6:
			this._isEnd = true;
			return this._decoder.DecodedCount;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x000A0A0C File Offset: 0x0009F60C
		private int ReadElementContentAsBinary(byte[] buffer, int index, int count)
		{
			if (count == 0)
			{
				return 0;
			}
			int num = this.ReadContentAsBinary(buffer, index, count);
			if (num > 0)
			{
				return num;
			}
			if (this._reader.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException(SR.Xml_InvalidNodeType, this._reader.NodeType.ToString(), this._reader as IXmlLineInfo);
			}
			this._reader.Read();
			this._state = ReadContentAsBinaryHelper.State.None;
			return 0;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x000A0A80 File Offset: 0x0009F680
		private bool MoveToNextContentNode(bool moveIfOnContentNode)
		{
			for (;;)
			{
				switch (this._reader.NodeType)
				{
				case XmlNodeType.Attribute:
					goto IL_52;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					if (!moveIfOnContentNode)
					{
						return true;
					}
					goto IL_78;
				case XmlNodeType.EntityReference:
					if (this._reader.CanResolveEntity)
					{
						this._reader.ResolveEntity();
						goto IL_78;
					}
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.EndEntity:
					goto IL_78;
				}
				break;
				IL_78:
				moveIfOnContentNode = false;
				if (!this._reader.Read())
				{
					return false;
				}
			}
			return false;
			IL_52:
			return !moveIfOnContentNode;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x000A0B1C File Offset: 0x0009F71C
		internal Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			ReadContentAsBinaryHelper.<ReadContentAsBase64Async>d__27 <ReadContentAsBase64Async>d__;
			<ReadContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBase64Async>d__.<>4__this = this;
			<ReadContentAsBase64Async>d__.buffer = buffer;
			<ReadContentAsBase64Async>d__.index = index;
			<ReadContentAsBase64Async>d__.count = count;
			<ReadContentAsBase64Async>d__.<>1__state = -1;
			<ReadContentAsBase64Async>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<ReadContentAsBase64Async>d__27>(ref <ReadContentAsBase64Async>d__);
			return <ReadContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000A0B78 File Offset: 0x0009F778
		internal Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			ReadContentAsBinaryHelper.<ReadContentAsBinHexAsync>d__28 <ReadContentAsBinHexAsync>d__;
			<ReadContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinHexAsync>d__.<>4__this = this;
			<ReadContentAsBinHexAsync>d__.buffer = buffer;
			<ReadContentAsBinHexAsync>d__.index = index;
			<ReadContentAsBinHexAsync>d__.count = count;
			<ReadContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadContentAsBinHexAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<ReadContentAsBinHexAsync>d__28>(ref <ReadContentAsBinHexAsync>d__);
			return <ReadContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x000A0BD4 File Offset: 0x0009F7D4
		internal Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			ReadContentAsBinaryHelper.<ReadElementContentAsBase64Async>d__29 <ReadElementContentAsBase64Async>d__;
			<ReadElementContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBase64Async>d__.<>4__this = this;
			<ReadElementContentAsBase64Async>d__.buffer = buffer;
			<ReadElementContentAsBase64Async>d__.index = index;
			<ReadElementContentAsBase64Async>d__.count = count;
			<ReadElementContentAsBase64Async>d__.<>1__state = -1;
			<ReadElementContentAsBase64Async>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<ReadElementContentAsBase64Async>d__29>(ref <ReadElementContentAsBase64Async>d__);
			return <ReadElementContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000A0C30 File Offset: 0x0009F830
		internal Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			ReadContentAsBinaryHelper.<ReadElementContentAsBinHexAsync>d__30 <ReadElementContentAsBinHexAsync>d__;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinHexAsync>d__.<>4__this = this;
			<ReadElementContentAsBinHexAsync>d__.buffer = buffer;
			<ReadElementContentAsBinHexAsync>d__.index = index;
			<ReadElementContentAsBinHexAsync>d__.count = count;
			<ReadElementContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<ReadElementContentAsBinHexAsync>d__30>(ref <ReadElementContentAsBinHexAsync>d__);
			return <ReadElementContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000A0C8C File Offset: 0x0009F88C
		internal Task FinishAsync()
		{
			ReadContentAsBinaryHelper.<FinishAsync>d__31 <FinishAsync>d__;
			<FinishAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishAsync>d__.<>4__this = this;
			<FinishAsync>d__.<>1__state = -1;
			<FinishAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<FinishAsync>d__31>(ref <FinishAsync>d__);
			return <FinishAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x000A0CD0 File Offset: 0x0009F8D0
		private Task<bool> InitAsync()
		{
			ReadContentAsBinaryHelper.<InitAsync>d__32 <InitAsync>d__;
			<InitAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<InitAsync>d__.<>4__this = this;
			<InitAsync>d__.<>1__state = -1;
			<InitAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<InitAsync>d__32>(ref <InitAsync>d__);
			return <InitAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x000A0D14 File Offset: 0x0009F914
		private Task<bool> InitOnElementAsync()
		{
			ReadContentAsBinaryHelper.<InitOnElementAsync>d__33 <InitOnElementAsync>d__;
			<InitOnElementAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<InitOnElementAsync>d__.<>4__this = this;
			<InitOnElementAsync>d__.<>1__state = -1;
			<InitOnElementAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<InitOnElementAsync>d__33>(ref <InitOnElementAsync>d__);
			return <InitOnElementAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x000A0D58 File Offset: 0x0009F958
		private Task<int> ReadContentAsBinaryAsync(byte[] buffer, int index, int count)
		{
			ReadContentAsBinaryHelper.<ReadContentAsBinaryAsync>d__34 <ReadContentAsBinaryAsync>d__;
			<ReadContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinaryAsync>d__.<>4__this = this;
			<ReadContentAsBinaryAsync>d__.buffer = buffer;
			<ReadContentAsBinaryAsync>d__.index = index;
			<ReadContentAsBinaryAsync>d__.count = count;
			<ReadContentAsBinaryAsync>d__.<>1__state = -1;
			<ReadContentAsBinaryAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<ReadContentAsBinaryAsync>d__34>(ref <ReadContentAsBinaryAsync>d__);
			return <ReadContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x000A0DB4 File Offset: 0x0009F9B4
		private Task<int> ReadElementContentAsBinaryAsync(byte[] buffer, int index, int count)
		{
			ReadContentAsBinaryHelper.<ReadElementContentAsBinaryAsync>d__35 <ReadElementContentAsBinaryAsync>d__;
			<ReadElementContentAsBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinaryAsync>d__.<>4__this = this;
			<ReadElementContentAsBinaryAsync>d__.buffer = buffer;
			<ReadElementContentAsBinaryAsync>d__.index = index;
			<ReadElementContentAsBinaryAsync>d__.count = count;
			<ReadElementContentAsBinaryAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinaryAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<ReadElementContentAsBinaryAsync>d__35>(ref <ReadElementContentAsBinaryAsync>d__);
			return <ReadElementContentAsBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x000A0E10 File Offset: 0x0009FA10
		private Task<bool> MoveToNextContentNodeAsync(bool moveIfOnContentNode)
		{
			ReadContentAsBinaryHelper.<MoveToNextContentNodeAsync>d__36 <MoveToNextContentNodeAsync>d__;
			<MoveToNextContentNodeAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<MoveToNextContentNodeAsync>d__.<>4__this = this;
			<MoveToNextContentNodeAsync>d__.moveIfOnContentNode = moveIfOnContentNode;
			<MoveToNextContentNodeAsync>d__.<>1__state = -1;
			<MoveToNextContentNodeAsync>d__.<>t__builder.Start<ReadContentAsBinaryHelper.<MoveToNextContentNodeAsync>d__36>(ref <MoveToNextContentNodeAsync>d__);
			return <MoveToNextContentNodeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0400054F RID: 1359
		private readonly XmlReader _reader;

		// Token: 0x04000550 RID: 1360
		private ReadContentAsBinaryHelper.State _state;

		// Token: 0x04000551 RID: 1361
		private int _valueOffset;

		// Token: 0x04000552 RID: 1362
		private bool _isEnd;

		// Token: 0x04000553 RID: 1363
		private readonly bool _canReadValueChunk;

		// Token: 0x04000554 RID: 1364
		private readonly char[] _valueChunk;

		// Token: 0x04000555 RID: 1365
		private int _valueChunkLength;

		// Token: 0x04000556 RID: 1366
		private IncrementalReadDecoder _decoder;

		// Token: 0x04000557 RID: 1367
		private Base64Decoder _base64Decoder;

		// Token: 0x04000558 RID: 1368
		private BinHexDecoder _binHexDecoder;

		// Token: 0x02000127 RID: 295
		private enum State
		{
			// Token: 0x0400055A RID: 1370
			None,
			// Token: 0x0400055B RID: 1371
			InReadContent,
			// Token: 0x0400055C RID: 1372
			InReadElementContent
		}
	}
}
