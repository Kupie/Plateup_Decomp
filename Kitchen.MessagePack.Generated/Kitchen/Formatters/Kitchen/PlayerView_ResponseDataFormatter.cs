using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B4 RID: 180
	public sealed class PlayerView_ResponseDataFormatter : IMessagePackFormatter<PlayerView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000213 RID: 531 RVA: 0x00011E44 File Offset: 0x00010044
		public void Serialize(ref MessagePackWriter writer, PlayerView.ResponseData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Position, options);
			resolver.GetFormatterWithVerify<Quaternion>().Serialize(ref writer, value.Rotation, options);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00011E78 File Offset: 0x00010078
		public PlayerView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerView.ResponseData responseData = default(PlayerView.ResponseData);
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
						responseData.Rotation = resolver.GetFormatterWithVerify<Quaternion>().Deserialize(ref reader, options);
					}
				}
				else
				{
					responseData.Position = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
