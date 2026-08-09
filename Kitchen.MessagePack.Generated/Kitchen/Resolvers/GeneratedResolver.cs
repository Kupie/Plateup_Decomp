using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Resolvers
{
	// Token: 0x02000005 RID: 5
	public class GeneratedResolver : IFormatterResolver
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000219F File Offset: 0x0000039F
		private GeneratedResolver()
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021A7 File Offset: 0x000003A7
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return GeneratedResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x04000004 RID: 4
		public static readonly IFormatterResolver Instance = new GeneratedResolver();

		// Token: 0x0200011B RID: 283
		private static class FormatterCache<T>
		{
			// Token: 0x0600034A RID: 842 RVA: 0x00016080 File Offset: 0x00014280
			static FormatterCache()
			{
				object formatter = GeneratedResolverGetFormatterHelper.GetFormatter(typeof(T));
				if (formatter != null)
				{
					GeneratedResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)formatter;
				}
			}

			// Token: 0x04000019 RID: 25
			internal static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
