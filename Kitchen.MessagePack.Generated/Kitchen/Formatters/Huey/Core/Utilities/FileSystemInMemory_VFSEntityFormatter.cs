using System;
using System.Buffers;
using Huey.Core.Utilities;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Huey.Core.Utilities
{
	// Token: 0x0200010E RID: 270
	public sealed class FileSystemInMemory_VFSEntityFormatter : IMessagePackFormatter<FileSystemInMemory.VFSEntity>, IMessagePackFormatter
	{
		// Token: 0x06000321 RID: 801 RVA: 0x0001579C File Offset: 0x0001399C
		public void Serialize(ref MessagePackWriter writer, FileSystemInMemory.VFSEntity value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(6);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value._fullPath, options);
			writer.Write(value._data);
			writer.WriteNil();
			writer.Write(value.LastWriteTime);
			writer.Write(value.LastAccessTime);
			writer.Write(value.CreationTime);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00015808 File Offset: 0x00013A08
		public FileSystemInMemory.VFSEntity Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			FileSystemInMemory.VFSEntity vfsentity = new FileSystemInMemory.VFSEntity();
			int i = 0;
			while (i < num)
			{
				switch (i)
				{
				case 0:
					vfsentity._fullPath = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 1:
				{
					FileSystemInMemory.VFSEntity vfsentity2 = vfsentity;
					ReadOnlySequence<byte>? readOnlySequence = reader.ReadBytes();
					vfsentity2._data = CodeGenHelpers.GetArrayFromNullableSequence(in readOnlySequence);
					break;
				}
				case 2:
					goto IL_00A7;
				case 3:
					vfsentity.LastWriteTime = reader.ReadInt64();
					break;
				case 4:
					vfsentity.LastAccessTime = reader.ReadInt64();
					break;
				case 5:
					vfsentity.CreationTime = reader.ReadInt64();
					break;
				default:
					goto IL_00A7;
				}
				IL_00AD:
				i++;
				continue;
				IL_00A7:
				reader.Skip();
				goto IL_00AD;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return vfsentity;
		}
	}
}
