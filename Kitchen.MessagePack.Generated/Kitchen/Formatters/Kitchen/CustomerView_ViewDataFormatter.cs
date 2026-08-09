using System;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000041 RID: 65
	public sealed class CustomerView_ViewDataFormatter : IMessagePackFormatter<CustomerView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000BA RID: 186 RVA: 0x000072E0 File Offset: 0x000054E0
		public void Serialize(ref MessagePackWriter writer, CustomerView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(11);
			writer.Write(value.Scale);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.SerializableMoveTarget, options);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.SerializableDesiredFacing, options);
			writer.Write(value.IsMoving);
			writer.Write(value.StoppingDistance);
			writer.Write(value.IsPaused);
			resolver.GetFormatterWithVerify<CCustomerState.State>().Serialize(ref writer, value.State, options);
			writer.Write(value.Speed);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.MoveTarget, options);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.DesiredFacing, options);
			writer.Write(value.HasLeftoversBag);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000073A4 File Offset: 0x000055A4
		public CustomerView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CustomerView.ViewData viewData = default(CustomerView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Scale = reader.ReadSingle();
					break;
				case 1:
					viewData.SerializableMoveTarget = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.SerializableDesiredFacing = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.IsMoving = reader.ReadBoolean();
					break;
				case 4:
					viewData.StoppingDistance = reader.ReadSingle();
					break;
				case 5:
					viewData.IsPaused = reader.ReadBoolean();
					break;
				case 6:
					viewData.State = resolver.GetFormatterWithVerify<CCustomerState.State>().Deserialize(ref reader, options);
					break;
				case 7:
					viewData.Speed = reader.ReadSingle();
					break;
				case 8:
					viewData.MoveTarget = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 9:
					viewData.DesiredFacing = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 10:
					viewData.HasLeftoversBag = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
