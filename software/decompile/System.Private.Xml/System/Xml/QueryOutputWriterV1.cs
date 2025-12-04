using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x02000125 RID: 293
	internal class QueryOutputWriterV1 : XmlWriter
	{
		// Token: 0x06000D31 RID: 3377 RVA: 0x0009FF3C File Offset: 0x0009EB3C
		public QueryOutputWriterV1(XmlWriter writer, XmlWriterSettings settings)
		{
			this._wrapped = writer;
			this._systemId = settings.DocTypeSystem;
			this._publicId = settings.DocTypePublic;
			if (settings.OutputMethod == XmlOutputMethod.Xml)
			{
				bool flag = false;
				if (this._systemId != null)
				{
					flag = true;
					this._outputDocType = true;
				}
				if (settings.Standalone == XmlStandalone.Yes)
				{
					flag = true;
				}
				if (flag)
				{
					if (settings.Standalone == XmlStandalone.Yes)
					{
						this._wrapped.WriteStartDocument(true);
					}
					else
					{
						this._wrapped.WriteStartDocument();
					}
				}
				if (settings.CDataSectionElements != null && settings.CDataSectionElements.Count > 0)
				{
					this._bitsCData = new BitStack();
					this._lookupCDataElems = new Dictionary<XmlQualifiedName, XmlQualifiedName>();
					this._qnameCData = new XmlQualifiedName();
					foreach (XmlQualifiedName key in settings.CDataSectionElements)
					{
						this._lookupCDataElems[key] = null;
					}
					this._bitsCData.PushBit(false);
					return;
				}
			}
			else if (settings.OutputMethod == XmlOutputMethod.Html && (this._systemId != null || this._publicId != null))
			{
				this._outputDocType = true;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x000A0074 File Offset: 0x0009EC74
		public override WriteState WriteState
		{
			get
			{
				return this._wrapped.WriteState;
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x000A0081 File Offset: 0x0009EC81
		public override void WriteStartDocument()
		{
			this._wrapped.WriteStartDocument();
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x000A008E File Offset: 0x0009EC8E
		public override void WriteStartDocument(bool standalone)
		{
			this._wrapped.WriteStartDocument(standalone);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000A009C File Offset: 0x0009EC9C
		public override void WriteEndDocument()
		{
			this._wrapped.WriteEndDocument();
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x000A00A9 File Offset: 0x0009ECA9
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this._publicId == null && this._systemId == null)
			{
				this._wrapped.WriteDocType(name, pubid, sysid, subset);
			}
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x000A00CC File Offset: 0x0009ECCC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			if (this._outputDocType)
			{
				WriteState writeState = this._wrapped.WriteState;
				if (writeState == WriteState.Start || writeState == WriteState.Prolog)
				{
					this._wrapped.WriteDocType(string.IsNullOrEmpty(prefix) ? localName : (prefix + ":" + localName), this._publicId, this._systemId, null);
				}
				this._outputDocType = false;
			}
			this._wrapped.WriteStartElement(prefix, localName, ns);
			if (this._lookupCDataElems != null)
			{
				this._qnameCData.Init(localName, ns);
				this._bitsCData.PushBit(this._lookupCDataElems.ContainsKey(this._qnameCData));
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x000A016F File Offset: 0x0009ED6F
		public override void WriteEndElement()
		{
			this.EndCDataSection();
			this._wrapped.WriteEndElement();
			if (this._lookupCDataElems != null)
			{
				this._bitsCData.PopBit();
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x000A0196 File Offset: 0x0009ED96
		public override void WriteFullEndElement()
		{
			this.EndCDataSection();
			this._wrapped.WriteFullEndElement();
			if (this._lookupCDataElems != null)
			{
				this._bitsCData.PopBit();
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000A01BD File Offset: 0x0009EDBD
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this._inAttr = true;
			this._wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x000A01D4 File Offset: 0x0009EDD4
		public override void WriteEndAttribute()
		{
			this._inAttr = false;
			this._wrapped.WriteEndAttribute();
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x000A01E8 File Offset: 0x0009EDE8
		public override void WriteCData(string text)
		{
			this._wrapped.WriteCData(text);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000A01F6 File Offset: 0x0009EDF6
		public override void WriteComment(string text)
		{
			this.EndCDataSection();
			this._wrapped.WriteComment(text);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x000A020A File Offset: 0x0009EE0A
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.EndCDataSection();
			this._wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000A021F File Offset: 0x0009EE1F
		public override void WriteWhitespace(string ws)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(ws);
				return;
			}
			this._wrapped.WriteWhitespace(ws);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x000A0252 File Offset: 0x0009EE52
		public override void WriteString(string text)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(text);
				return;
			}
			this._wrapped.WriteString(text);
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x000A0285 File Offset: 0x0009EE85
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this._wrapped.WriteChars(buffer, index, count);
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x000A02C1 File Offset: 0x0009EEC1
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (!this._inAttr && !this._inCDataSection)
			{
				this.StartCDataSection();
			}
			this._wrapped.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x000A02E8 File Offset: 0x0009EEE8
		public override void WriteEntityRef(string name)
		{
			this.EndCDataSection();
			this._wrapped.WriteEntityRef(name);
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x000A02FC File Offset: 0x0009EEFC
		public override void WriteCharEntity(char ch)
		{
			this.EndCDataSection();
			this._wrapped.WriteCharEntity(ch);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x000A0310 File Offset: 0x0009EF10
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EndCDataSection();
			this._wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x000A0325 File Offset: 0x0009EF25
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this._wrapped.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x000A0361 File Offset: 0x0009EF61
		public override void WriteRaw(string data)
		{
			if (!this._inAttr && (this._inCDataSection || this.StartCDataSection()))
			{
				this._wrapped.WriteCData(data);
				return;
			}
			this._wrapped.WriteRaw(data);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x000A0394 File Offset: 0x0009EF94
		public override void Close()
		{
			this._wrapped.Close();
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x000A03A1 File Offset: 0x0009EFA1
		public override void Flush()
		{
			this._wrapped.Flush();
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x000A03AE File Offset: 0x0009EFAE
		public override string LookupPrefix(string ns)
		{
			return this._wrapped.LookupPrefix(ns);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x000A03BC File Offset: 0x0009EFBC
		private bool StartCDataSection()
		{
			if (this._lookupCDataElems != null && this._bitsCData.PeekBit())
			{
				this._inCDataSection = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x000A03DD File Offset: 0x0009EFDD
		private void EndCDataSection()
		{
			this._inCDataSection = false;
		}

		// Token: 0x04000546 RID: 1350
		private readonly XmlWriter _wrapped;

		// Token: 0x04000547 RID: 1351
		private bool _inCDataSection;

		// Token: 0x04000548 RID: 1352
		private readonly Dictionary<XmlQualifiedName, XmlQualifiedName> _lookupCDataElems;

		// Token: 0x04000549 RID: 1353
		private readonly BitStack _bitsCData;

		// Token: 0x0400054A RID: 1354
		private readonly XmlQualifiedName _qnameCData;

		// Token: 0x0400054B RID: 1355
		private bool _outputDocType;

		// Token: 0x0400054C RID: 1356
		private bool _inAttr;

		// Token: 0x0400054D RID: 1357
		private readonly string _systemId;

		// Token: 0x0400054E RID: 1358
		private readonly string _publicId;
	}
}
