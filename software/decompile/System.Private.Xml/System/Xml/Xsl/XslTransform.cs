using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.XPath;
using System.Xml.Xsl.XsltOld;

namespace System.Xml.Xsl
{
	// Token: 0x020003E3 RID: 995
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class XslTransform
	{
		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06002901 RID: 10497 RVA: 0x00140323 File Offset: 0x0013EF23
		[Nullable(2)]
		private XmlResolver _DocumentResolver
		{
			get
			{
				if (this._isDocumentResolverSet)
				{
					return this._documentResolver;
				}
				return XslTransform.CreateDefaultResolver();
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (set) Token: 0x06002903 RID: 10499 RVA: 0x00140339 File Offset: 0x0013EF39
		[Nullable(2)]
		public XmlResolver XmlResolver
		{
			[NullableContext(2)]
			set
			{
				this._documentResolver = value;
				this._isDocumentResolverSet = true;
			}
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x00140349 File Offset: 0x0013EF49
		public void Load(XmlReader stylesheet)
		{
			this.Load(stylesheet, XslTransform.CreateDefaultResolver());
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x00140357 File Offset: 0x0013EF57
		public void Load(XmlReader stylesheet, [Nullable(2)] XmlResolver resolver)
		{
			if (stylesheet == null)
			{
				throw new ArgumentNullException("stylesheet");
			}
			this.Load(new XPathDocument(stylesheet, XmlSpace.Preserve), resolver);
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x00140375 File Offset: 0x0013EF75
		public void Load(IXPathNavigable stylesheet)
		{
			this.Load(stylesheet, XslTransform.CreateDefaultResolver());
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x00140383 File Offset: 0x0013EF83
		public void Load(IXPathNavigable stylesheet, [Nullable(2)] XmlResolver resolver)
		{
			if (stylesheet == null)
			{
				throw new ArgumentNullException("stylesheet");
			}
			this.Load(stylesheet.CreateNavigator(), resolver);
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x001403A0 File Offset: 0x0013EFA0
		public void Load(XPathNavigator stylesheet)
		{
			if (stylesheet == null)
			{
				throw new ArgumentNullException("stylesheet");
			}
			this.Load(stylesheet, XslTransform.CreateDefaultResolver());
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x001403BC File Offset: 0x0013EFBC
		public void Load(XPathNavigator stylesheet, [Nullable(2)] XmlResolver resolver)
		{
			if (stylesheet == null)
			{
				throw new ArgumentNullException("stylesheet");
			}
			this.Compile(stylesheet, resolver);
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x001403D4 File Offset: 0x0013EFD4
		public void Load(string url)
		{
			XmlTextReaderImpl reader = new XmlTextReaderImpl(url);
			this.Compile(Compiler.LoadDocument(reader).CreateNavigator(), XslTransform.CreateDefaultResolver());
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x00140400 File Offset: 0x0013F000
		public void Load(string url, [Nullable(2)] XmlResolver resolver)
		{
			this.Compile(Compiler.LoadDocument(new XmlTextReaderImpl(url)
			{
				XmlResolver = resolver
			}).CreateNavigator(), resolver);
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0014042D File Offset: 0x0013F02D
		[MemberNotNull("_QueryStore")]
		[MemberNotNull("_CompiledStylesheet")]
		[MemberNotNull("_RootAction")]
		private void CheckCommand()
		{
			if (this._CompiledStylesheet == null)
			{
				throw new InvalidOperationException(SR.Xslt_NoStylesheetLoaded);
			}
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x00140444 File Offset: 0x0013F044
		public XmlReader Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, [Nullable(2)] XmlResolver resolver)
		{
			this.CheckCommand();
			Processor processor = new Processor(input, args, resolver, this._CompiledStylesheet, this._QueryStore, this._RootAction, null);
			return processor.StartReader();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x00140479 File Offset: 0x0013F079
		public XmlReader Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args)
		{
			return this.Transform(input, args, this._DocumentResolver);
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x0014048C File Offset: 0x0013F08C
		public void Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, XmlWriter output, [Nullable(2)] XmlResolver resolver)
		{
			this.CheckCommand();
			Processor processor = new Processor(input, args, resolver, this._CompiledStylesheet, this._QueryStore, this._RootAction, null);
			processor.Execute(output);
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x001404C3 File Offset: 0x0013F0C3
		public void Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, XmlWriter output)
		{
			this.Transform(input, args, output, this._DocumentResolver);
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x001404D4 File Offset: 0x0013F0D4
		public void Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, Stream output, [Nullable(2)] XmlResolver resolver)
		{
			this.CheckCommand();
			Processor processor = new Processor(input, args, resolver, this._CompiledStylesheet, this._QueryStore, this._RootAction, null);
			processor.Execute(output);
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x0014050B File Offset: 0x0013F10B
		public void Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, Stream output)
		{
			this.Transform(input, args, output, this._DocumentResolver);
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x0014051C File Offset: 0x0013F11C
		public void Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, TextWriter output, [Nullable(2)] XmlResolver resolver)
		{
			this.CheckCommand();
			Processor processor = new Processor(input, args, resolver, this._CompiledStylesheet, this._QueryStore, this._RootAction, null);
			processor.Execute(output);
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x00140554 File Offset: 0x0013F154
		public void Transform(XPathNavigator input, [Nullable(2)] XsltArgumentList args, TextWriter output)
		{
			this.CheckCommand();
			Processor processor = new Processor(input, args, this._DocumentResolver, this._CompiledStylesheet, this._QueryStore, this._RootAction, null);
			processor.Execute(output);
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x0014058F File Offset: 0x0013F18F
		public XmlReader Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, [Nullable(2)] XmlResolver resolver)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Transform(input.CreateNavigator(), args, resolver);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x001405AD File Offset: 0x0013F1AD
		public XmlReader Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return this.Transform(input.CreateNavigator(), args, this._DocumentResolver);
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x001405D0 File Offset: 0x0013F1D0
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, TextWriter output, [Nullable(2)] XmlResolver resolver)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.Transform(input.CreateNavigator(), args, output, resolver);
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x001405F0 File Offset: 0x0013F1F0
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, TextWriter output)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.Transform(input.CreateNavigator(), args, output, this._DocumentResolver);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x00140614 File Offset: 0x0013F214
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, Stream output, [Nullable(2)] XmlResolver resolver)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.Transform(input.CreateNavigator(), args, output, resolver);
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x00140634 File Offset: 0x0013F234
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, Stream output)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.Transform(input.CreateNavigator(), args, output, this._DocumentResolver);
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x00140658 File Offset: 0x0013F258
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, XmlWriter output, [Nullable(2)] XmlResolver resolver)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.Transform(input.CreateNavigator(), args, output, resolver);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x00140678 File Offset: 0x0013F278
		public void Transform(IXPathNavigable input, [Nullable(2)] XsltArgumentList args, XmlWriter output)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.Transform(input.CreateNavigator(), args, output, this._DocumentResolver);
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x0014069C File Offset: 0x0013F29C
		public void Transform(string inputfile, string outputfile, [Nullable(2)] XmlResolver resolver)
		{
			FileStream fileStream = null;
			try
			{
				XPathDocument input = new XPathDocument(inputfile);
				fileStream = new FileStream(outputfile, FileMode.Create, FileAccess.ReadWrite);
				this.Transform(input, null, fileStream, resolver);
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Dispose();
				}
			}
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x001406E4 File Offset: 0x0013F2E4
		public void Transform(string inputfile, string outputfile)
		{
			this.Transform(inputfile, outputfile, this._DocumentResolver);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x001406F4 File Offset: 0x0013F2F4
		private void Compile(XPathNavigator stylesheet, XmlResolver resolver)
		{
			Compiler compiler = new Compiler();
			NavigatorInput input = new NavigatorInput(stylesheet);
			compiler.Compile(input, resolver ?? XmlNullResolver.Singleton);
			this._CompiledStylesheet = compiler.CompiledStylesheet;
			this._QueryStore = compiler.QueryStore;
			this._RootAction = compiler.RootAction;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0013FDE8 File Offset: 0x0013E9E8
		private static XmlResolver CreateDefaultResolver()
		{
			if (LocalAppContextSwitches.AllowDefaultResolver)
			{
				return new XmlUrlResolver();
			}
			return XmlNullResolver.Singleton;
		}

		// Token: 0x04001689 RID: 5769
		private XmlResolver _documentResolver;

		// Token: 0x0400168A RID: 5770
		private bool _isDocumentResolverSet;

		// Token: 0x0400168B RID: 5771
		private Stylesheet _CompiledStylesheet;

		// Token: 0x0400168C RID: 5772
		private List<TheQuery> _QueryStore;

		// Token: 0x0400168D RID: 5773
		private RootAction _RootAction;
	}
}
