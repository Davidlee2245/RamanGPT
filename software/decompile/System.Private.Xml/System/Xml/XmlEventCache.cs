using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;
using System.Xml.Xsl.Runtime;

namespace System.Xml
{
	// Token: 0x0200014B RID: 331
	internal sealed class XmlEventCache : XmlRawWriter
	{
		// Token: 0x06000EFD RID: 3837 RVA: 0x000A717A File Offset: 0x000A5D7A
		public XmlEventCache(string baseUri, bool hasRootNode)
		{
			this._baseUri = baseUri;
			this._hasRootNode = hasRootNode;
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000A7190 File Offset: 0x000A5D90
		public void EndEvents()
		{
			if (this._singleText.Count == 0)
			{
				this.AddEvent(XmlEventCache.XmlEventType.Unknown);
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x000A71A6 File Offset: 0x000A5DA6
		public string BaseUri
		{
			get
			{
				return this._baseUri;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x000A71AE File Offset: 0x000A5DAE
		public bool HasRootNode
		{
			get
			{
				return this._hasRootNode;
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x000A71B8 File Offset: 0x000A5DB8
		public void EventsToWriter(XmlWriter writer)
		{
			if (this._singleText.Count != 0)
			{
				writer.WriteString(this._singleText.GetResult());
				return;
			}
			XmlRawWriter xmlRawWriter = writer as XmlRawWriter;
			for (int i = 0; i < this._pages.Count; i++)
			{
				XmlEventCache.XmlEvent[] array = this._pages[i];
				for (int j = 0; j < array.Length; j++)
				{
					switch (array[j].EventType)
					{
					case XmlEventCache.XmlEventType.Unknown:
						return;
					case XmlEventCache.XmlEventType.DocType:
						writer.WriteDocType(array[j].String1, array[j].String2, array[j].String3, (string)array[j].Object);
						break;
					case XmlEventCache.XmlEventType.StartElem:
						writer.WriteStartElement(array[j].String1, array[j].String2, array[j].String3);
						break;
					case XmlEventCache.XmlEventType.StartAttr:
						writer.WriteStartAttribute(array[j].String1, array[j].String2, array[j].String3);
						break;
					case XmlEventCache.XmlEventType.EndAttr:
						writer.WriteEndAttribute();
						break;
					case XmlEventCache.XmlEventType.CData:
						writer.WriteCData(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.Comment:
						writer.WriteComment(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.PI:
						writer.WriteProcessingInstruction(array[j].String1, array[j].String2);
						break;
					case XmlEventCache.XmlEventType.Whitespace:
						writer.WriteWhitespace(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.String:
						writer.WriteString(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.Raw:
						writer.WriteRaw(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.EntRef:
						writer.WriteEntityRef(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.CharEnt:
						writer.WriteCharEntity((char)array[j].Object);
						break;
					case XmlEventCache.XmlEventType.SurrCharEnt:
					{
						char[] array2 = (char[])array[j].Object;
						writer.WriteSurrogateCharEntity(array2[0], array2[1]);
						break;
					}
					case XmlEventCache.XmlEventType.Base64:
					{
						byte[] array3 = (byte[])array[j].Object;
						writer.WriteBase64(array3, 0, array3.Length);
						break;
					}
					case XmlEventCache.XmlEventType.BinHex:
					{
						byte[] array3 = (byte[])array[j].Object;
						writer.WriteBinHex(array3, 0, array3.Length);
						break;
					}
					case XmlEventCache.XmlEventType.XmlDecl1:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteXmlDeclaration((XmlStandalone)array[j].Object);
						}
						break;
					case XmlEventCache.XmlEventType.XmlDecl2:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteXmlDeclaration(array[j].String1);
						}
						break;
					case XmlEventCache.XmlEventType.StartContent:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.StartElementContent();
						}
						break;
					case XmlEventCache.XmlEventType.EndElem:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteEndElement(array[j].String1, array[j].String2, array[j].String3);
						}
						else
						{
							writer.WriteEndElement();
						}
						break;
					case XmlEventCache.XmlEventType.FullEndElem:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteFullEndElement(array[j].String1, array[j].String2, array[j].String3);
						}
						else
						{
							writer.WriteFullEndElement();
						}
						break;
					case XmlEventCache.XmlEventType.Nmsp:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteNamespaceDeclaration(array[j].String1, array[j].String2);
						}
						else
						{
							writer.WriteAttributeString("xmlns", array[j].String1, "http://www.w3.org/2000/xmlns/", array[j].String2);
						}
						break;
					case XmlEventCache.XmlEventType.EndBase64:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteEndBase64();
						}
						break;
					case XmlEventCache.XmlEventType.Close:
						writer.Close();
						break;
					case XmlEventCache.XmlEventType.Flush:
						writer.Flush();
						break;
					case XmlEventCache.XmlEventType.Dispose:
						((IDisposable)writer).Dispose();
						break;
					}
				}
			}
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x000A75C8 File Offset: 0x000A61C8
		public string EventsToString()
		{
			if (this._singleText.Count != 0)
			{
				return this._singleText.GetResult();
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			for (int i = 0; i < this._pages.Count; i++)
			{
				XmlEventCache.XmlEvent[] array = this._pages[i];
				for (int j = 0; j < array.Length; j++)
				{
					switch (array[j].EventType)
					{
					case XmlEventCache.XmlEventType.Unknown:
						return stringBuilder.ToString();
					case XmlEventCache.XmlEventType.StartAttr:
						flag = true;
						break;
					case XmlEventCache.XmlEventType.EndAttr:
						flag = false;
						break;
					case XmlEventCache.XmlEventType.CData:
					case XmlEventCache.XmlEventType.Whitespace:
					case XmlEventCache.XmlEventType.String:
					case XmlEventCache.XmlEventType.Raw:
						if (!flag)
						{
							stringBuilder.Append(array[j].String1);
						}
						break;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x0007140A File Offset: 0x0007000A
		public override XmlWriterSettings Settings
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x000A769E File Offset: 0x000A629E
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.AddEvent(XmlEventCache.XmlEventType.DocType, name, pubid, sysid, subset);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x000A76AC File Offset: 0x000A62AC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.StartElem, prefix, localName, ns);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x000A76B8 File Offset: 0x000A62B8
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.StartAttr, prefix, localName, ns);
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x000A76C4 File Offset: 0x000A62C4
		public override void WriteEndAttribute()
		{
			this.AddEvent(XmlEventCache.XmlEventType.EndAttr);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x000A76CD File Offset: 0x000A62CD
		public override void WriteCData(string text)
		{
			this.AddEvent(XmlEventCache.XmlEventType.CData, text);
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x000A76D7 File Offset: 0x000A62D7
		public override void WriteComment(string text)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Comment, text);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x000A76E1 File Offset: 0x000A62E1
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.AddEvent(XmlEventCache.XmlEventType.PI, name, text);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000A76EC File Offset: 0x000A62EC
		public override void WriteWhitespace(string ws)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Whitespace, ws);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x000A76F6 File Offset: 0x000A62F6
		public override void WriteString(string text)
		{
			if (this._pages == null)
			{
				this._singleText.ConcatNoDelimiter(text);
				return;
			}
			this.AddEvent(XmlEventCache.XmlEventType.String, text);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x000A3E3E File Offset: 0x000A2A3E
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000A3E4E File Offset: 0x000A2A4E
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteRaw(new string(buffer, index, count));
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x000A7716 File Offset: 0x000A6316
		public override void WriteRaw(string data)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Raw, data);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x000A7721 File Offset: 0x000A6321
		public override void WriteEntityRef(string name)
		{
			this.AddEvent(XmlEventCache.XmlEventType.EntRef, name);
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x000A772C File Offset: 0x000A632C
		public override void WriteCharEntity(char ch)
		{
			this.AddEvent(XmlEventCache.XmlEventType.CharEnt, ch);
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x000A773C File Offset: 0x000A633C
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			char[] o = new char[]
			{
				lowChar,
				highChar
			};
			this.AddEvent(XmlEventCache.XmlEventType.SurrCharEnt, o);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x000A7761 File Offset: 0x000A6361
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Base64, XmlEventCache.ToBytes(buffer, index, count));
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x000A7773 File Offset: 0x000A6373
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.AddEvent(XmlEventCache.XmlEventType.BinHex, XmlEventCache.ToBytes(buffer, index, count));
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000A7785 File Offset: 0x000A6385
		public override void Close()
		{
			this.AddEvent(XmlEventCache.XmlEventType.Close);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000A778F File Offset: 0x000A638F
		public override void Flush()
		{
			this.AddEvent(XmlEventCache.XmlEventType.Flush);
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x000A7799 File Offset: 0x000A6399
		public override void WriteValue(object value)
		{
			this.WriteString(XmlUntypedConverter.Untyped.ToString(value, this._resolver));
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x000A77B2 File Offset: 0x000A63B2
		public override void WriteValue(string value)
		{
			this.WriteString(value);
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x000A77BC File Offset: 0x000A63BC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.AddEvent(XmlEventCache.XmlEventType.Dispose);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x000A77F0 File Offset: 0x000A63F0
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.AddEvent(XmlEventCache.XmlEventType.XmlDecl1, standalone);
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x000A7800 File Offset: 0x000A6400
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.AddEvent(XmlEventCache.XmlEventType.XmlDecl2, xmldecl);
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000A780B File Offset: 0x000A640B
		internal override void StartElementContent()
		{
			this.AddEvent(XmlEventCache.XmlEventType.StartContent);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x000A7815 File Offset: 0x000A6415
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.EndElem, prefix, localName, ns);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x000A7822 File Offset: 0x000A6422
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.FullEndElem, prefix, localName, ns);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x000A782F File Offset: 0x000A642F
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Nmsp, prefix, ns);
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x000A783B File Offset: 0x000A643B
		internal override void WriteEndBase64()
		{
			this.AddEvent(XmlEventCache.XmlEventType.EndBase64);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x000A7848 File Offset: 0x000A6448
		private void AddEvent(XmlEventCache.XmlEventType eventType)
		{
			int num = this.NewEvent();
			this._pageCurr[num].InitEvent(eventType);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x000A7870 File Offset: 0x000A6470
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1)
		{
			int num = this.NewEvent();
			this._pageCurr[num].InitEvent(eventType, s1);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x000A7898 File Offset: 0x000A6498
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2)
		{
			int num = this.NewEvent();
			this._pageCurr[num].InitEvent(eventType, s1, s2);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x000A78C0 File Offset: 0x000A64C0
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3)
		{
			int num = this.NewEvent();
			this._pageCurr[num].InitEvent(eventType, s1, s2, s3);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x000A78EC File Offset: 0x000A64EC
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o)
		{
			int num = this.NewEvent();
			this._pageCurr[num].InitEvent(eventType, s1, s2, s3, o);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x000A7918 File Offset: 0x000A6518
		private void AddEvent(XmlEventCache.XmlEventType eventType, object o)
		{
			int num = this.NewEvent();
			this._pageCurr[num].InitEvent(eventType, o);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x000A7940 File Offset: 0x000A6540
		private int NewEvent()
		{
			if (this._pages == null)
			{
				this._pages = new List<XmlEventCache.XmlEvent[]>();
				this._pageCurr = new XmlEventCache.XmlEvent[32];
				this._pages.Add(this._pageCurr);
				if (this._singleText.Count != 0)
				{
					this._pageCurr[0].InitEvent(XmlEventCache.XmlEventType.String, this._singleText.GetResult());
					this._pageSize++;
					this._singleText.Clear();
				}
			}
			else if (this._pageSize >= this._pageCurr.Length)
			{
				this._pageCurr = new XmlEventCache.XmlEvent[this._pageSize * 2];
				this._pages.Add(this._pageCurr);
				this._pageSize = 0;
			}
			int pageSize = this._pageSize;
			this._pageSize = pageSize + 1;
			return pageSize;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x000A7A10 File Offset: 0x000A6610
		private static byte[] ToBytes(byte[] buffer, int index, int count)
		{
			if (index != 0 || count != buffer.Length)
			{
				if (buffer.Length - index > count)
				{
					count = buffer.Length - index;
				}
				byte[] array = new byte[count];
				Array.Copy(buffer, index, array, 0, count);
				return array;
			}
			return buffer;
		}

		// Token: 0x0400061A RID: 1562
		private List<XmlEventCache.XmlEvent[]> _pages;

		// Token: 0x0400061B RID: 1563
		private XmlEventCache.XmlEvent[] _pageCurr;

		// Token: 0x0400061C RID: 1564
		private int _pageSize;

		// Token: 0x0400061D RID: 1565
		private readonly bool _hasRootNode;

		// Token: 0x0400061E RID: 1566
		private StringConcat _singleText;

		// Token: 0x0400061F RID: 1567
		private readonly string _baseUri;

		// Token: 0x0200014C RID: 332
		private enum XmlEventType
		{
			// Token: 0x04000621 RID: 1569
			Unknown,
			// Token: 0x04000622 RID: 1570
			DocType,
			// Token: 0x04000623 RID: 1571
			StartElem,
			// Token: 0x04000624 RID: 1572
			StartAttr,
			// Token: 0x04000625 RID: 1573
			EndAttr,
			// Token: 0x04000626 RID: 1574
			CData,
			// Token: 0x04000627 RID: 1575
			Comment,
			// Token: 0x04000628 RID: 1576
			PI,
			// Token: 0x04000629 RID: 1577
			Whitespace,
			// Token: 0x0400062A RID: 1578
			String,
			// Token: 0x0400062B RID: 1579
			Raw,
			// Token: 0x0400062C RID: 1580
			EntRef,
			// Token: 0x0400062D RID: 1581
			CharEnt,
			// Token: 0x0400062E RID: 1582
			SurrCharEnt,
			// Token: 0x0400062F RID: 1583
			Base64,
			// Token: 0x04000630 RID: 1584
			BinHex,
			// Token: 0x04000631 RID: 1585
			XmlDecl1,
			// Token: 0x04000632 RID: 1586
			XmlDecl2,
			// Token: 0x04000633 RID: 1587
			StartContent,
			// Token: 0x04000634 RID: 1588
			EndElem,
			// Token: 0x04000635 RID: 1589
			FullEndElem,
			// Token: 0x04000636 RID: 1590
			Nmsp,
			// Token: 0x04000637 RID: 1591
			EndBase64,
			// Token: 0x04000638 RID: 1592
			Close,
			// Token: 0x04000639 RID: 1593
			Flush,
			// Token: 0x0400063A RID: 1594
			Dispose
		}

		// Token: 0x0200014D RID: 333
		private struct XmlEvent
		{
			// Token: 0x06000F29 RID: 3881 RVA: 0x000A7A49 File Offset: 0x000A6649
			public void InitEvent(XmlEventCache.XmlEventType eventType)
			{
				this._eventType = eventType;
			}

			// Token: 0x06000F2A RID: 3882 RVA: 0x000A7A52 File Offset: 0x000A6652
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1)
			{
				this._eventType = eventType;
				this._s1 = s1;
			}

			// Token: 0x06000F2B RID: 3883 RVA: 0x000A7A62 File Offset: 0x000A6662
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2)
			{
				this._eventType = eventType;
				this._s1 = s1;
				this._s2 = s2;
			}

			// Token: 0x06000F2C RID: 3884 RVA: 0x000A7A79 File Offset: 0x000A6679
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3)
			{
				this._eventType = eventType;
				this._s1 = s1;
				this._s2 = s2;
				this._s3 = s3;
			}

			// Token: 0x06000F2D RID: 3885 RVA: 0x000A7A98 File Offset: 0x000A6698
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o)
			{
				this._eventType = eventType;
				this._s1 = s1;
				this._s2 = s2;
				this._s3 = s3;
				this._o = o;
			}

			// Token: 0x06000F2E RID: 3886 RVA: 0x000A7ABF File Offset: 0x000A66BF
			public void InitEvent(XmlEventCache.XmlEventType eventType, object o)
			{
				this._eventType = eventType;
				this._o = o;
			}

			// Token: 0x170005DA RID: 1498
			// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000A7ACF File Offset: 0x000A66CF
			public XmlEventCache.XmlEventType EventType
			{
				get
				{
					return this._eventType;
				}
			}

			// Token: 0x170005DB RID: 1499
			// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000A7AD7 File Offset: 0x000A66D7
			public string String1
			{
				get
				{
					return this._s1;
				}
			}

			// Token: 0x170005DC RID: 1500
			// (get) Token: 0x06000F31 RID: 3889 RVA: 0x000A7ADF File Offset: 0x000A66DF
			public string String2
			{
				get
				{
					return this._s2;
				}
			}

			// Token: 0x170005DD RID: 1501
			// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000A7AE7 File Offset: 0x000A66E7
			public string String3
			{
				get
				{
					return this._s3;
				}
			}

			// Token: 0x170005DE RID: 1502
			// (get) Token: 0x06000F33 RID: 3891 RVA: 0x000A7AEF File Offset: 0x000A66EF
			public object Object
			{
				get
				{
					return this._o;
				}
			}

			// Token: 0x0400063B RID: 1595
			private XmlEventCache.XmlEventType _eventType;

			// Token: 0x0400063C RID: 1596
			private string _s1;

			// Token: 0x0400063D RID: 1597
			private string _s2;

			// Token: 0x0400063E RID: 1598
			private string _s3;

			// Token: 0x0400063F RID: 1599
			private object _o;
		}
	}
}
