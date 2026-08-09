using System;
using MessagePack;
using MessagePack.Formatters;

namespace Networking.Resolver
{
	// Token: 0x02000116 RID: 278
	public class CustomResolver : IFormatterResolver
	{
		// Token: 0x06000339 RID: 825 RVA: 0x00015E70 File Offset: 0x00014070
		private CustomResolver()
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00015E78 File Offset: 0x00014078
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return CustomResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x04000014 RID: 20
		public static readonly IFormatterResolver Instance = new CustomResolver();

		// Token: 0x0200011C RID: 284
		private static class FormatterCache<T>
		{
			// Token: 0x0400001A RID: 26
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)SampleCustomResolverGetFormatterHelper.GetFormatter(typeof(T));
		}
	}
}
