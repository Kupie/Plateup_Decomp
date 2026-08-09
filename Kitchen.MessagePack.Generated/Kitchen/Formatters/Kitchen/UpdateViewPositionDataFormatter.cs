using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000EA RID: 234
	public sealed class UpdateViewPositionDataFormatter : IMessagePackFormatter<UpdateViewPositionData>, IMessagePackFormatter
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x00014694 File Offset: 0x00012894
		public void Serialize(ref MessagePackWriter writer, UpdateViewPositionData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.Position, options);
			resolver.GetFormatterWithVerify<Quaternion>().Serialize(ref writer, value.Rotation, options);
			writer.Write(value.Force);
			resolver.GetFormatterWithVerify<ViewMode>().Serialize(ref writer, value.Mode, options);
			writer.Write(value.GameTime);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00014700 File Offset: 0x00012900
		public UpdateViewPositionData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			UpdateViewPositionData updateViewPositionData = default(UpdateViewPositionData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					updateViewPositionData.Position = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 1:
					updateViewPositionData.Rotation = resolver.GetFormatterWithVerify<Quaternion>().Deserialize(ref reader, options);
					break;
				case 2:
					updateViewPositionData.Force = reader.ReadBoolean();
					break;
				case 3:
					updateViewPositionData.Mode = resolver.GetFormatterWithVerify<ViewMode>().Deserialize(ref reader, options);
					break;
				case 4:
					updateViewPositionData.GameTime = reader.ReadSingle();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return updateViewPositionData;
		}
	}
}
