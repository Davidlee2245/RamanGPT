using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004A0 RID: 1184
	internal class UseAttributeSetsAction : CompiledAction
	{
		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x00167722 File Offset: 0x00166322
		internal XmlQualifiedName[] UsedSets
		{
			get
			{
				return this._useAttributeSets;
			}
		}

		// Token: 0x06003045 RID: 12357 RVA: 0x0016772C File Offset: 0x0016632C
		internal override void Compile(Compiler compiler)
		{
			this._useString = compiler.Input.Value;
			if (this._useString.Length == 0)
			{
				this._useAttributeSets = Array.Empty<XmlQualifiedName>();
				return;
			}
			string[] array = XmlConvert.SplitString(this._useString);
			try
			{
				this._useAttributeSets = new XmlQualifiedName[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					this._useAttributeSets[i] = compiler.CreateXPathQName(array[i]);
				}
			}
			catch (XsltException)
			{
				if (!compiler.ForwardCompatibility)
				{
					throw;
				}
				this._useAttributeSets = Array.Empty<XmlQualifiedName>();
			}
		}

		// Token: 0x06003046 RID: 12358 RVA: 0x001677C8 File Offset: 0x001663C8
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 2)
				{
					return;
				}
			}
			else
			{
				frame.Counter = 0;
				frame.State = 2;
			}
			if (frame.Counter < this._useAttributeSets.Length)
			{
				AttributeSetAction attributeSet = processor.RootAction.GetAttributeSet(this._useAttributeSets[frame.Counter]);
				frame.IncrementCounter();
				processor.PushActionFrame(attributeSet, frame.NodeSet);
				return;
			}
			frame.Finished();
		}

		// Token: 0x04001AC8 RID: 6856
		private XmlQualifiedName[] _useAttributeSets;

		// Token: 0x04001AC9 RID: 6857
		private string _useString;
	}
}
