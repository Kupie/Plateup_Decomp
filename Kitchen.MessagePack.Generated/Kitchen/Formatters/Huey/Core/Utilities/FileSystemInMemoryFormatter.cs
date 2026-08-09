using System;
using System.Collections.Generic;
using Huey.Core.Utilities;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Huey.Core.Utilities
{
	// Token: 0x0200010D RID: 269
	public sealed class FileSystemInMemoryFormatter : IMessagePackFormatter<FileSystemInMemory>, IMessagePackFormatter
	{
		// Token: 0x0600031E RID: 798 RVA: 0x000156C5 File Offset: 0x000138C5
		public void Serialize(ref MessagePackWriter writer, FileSystemInMemory value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<List<FileSystemInMemory.VFSEntity>>().Serialize(ref writer, value._files, options);
			resolver.GetFormatterWithVerify<List<string>>().Serialize(ref writer, value._directories, options);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00015704 File Offset: 0x00013904
		public FileSystemInMemory Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			FileSystemInMemory fileSystemInMemory = new FileSystemInMemory();
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						fileSystemInMemory._directories = resolver.GetFormatterWithVerify<List<string>>().Deserialize(ref reader, options);
					}
				}
				else
				{
					fileSystemInMemory._files = resolver.GetFormatterWithVerify<List<FileSystemInMemory.VFSEntity>>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return fileSystemInMemory;
		}
	}
}
