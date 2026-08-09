using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

// Token: 0x02000003 RID: 3
public static class SerialisationHelpers
{
	// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
	public static byte[] SerializeBinary(object objectToSerialize)
	{
		MemoryStream memoryStream = SerialisationHelpers.SerializeToStream<object>(objectToSerialize);
		try
		{
			byte[] array = new byte[16384];
			using (MemoryStream memoryStream2 = new MemoryStream())
			{
				memoryStream.Position = 0L;
				int num;
				while ((num = memoryStream.Read(array, 0, array.Length)) > 0)
				{
					memoryStream2.Write(array, 0, num);
				}
				return memoryStream2.ToArray();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
		return new byte[0];
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000020D8 File Offset: 0x000002D8
	public static MemoryStream SerializeToStream<T>(T objectToSerialize)
	{
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			new BinaryFormatter().Serialize(memoryStream, objectToSerialize);
			return memoryStream;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
		return null;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0000211C File Offset: 0x0000031C
	public static bool DeserializeFromStream<T>(MemoryStream stream, out T deserializedObject)
	{
		deserializedObject = default(T);
		if (stream.Length > 0L)
		{
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				stream.Seek(0L, SeekOrigin.Begin);
				deserializedObject = (T)((object)binaryFormatter.Deserialize(stream));
				return true;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0000217C File Offset: 0x0000037C
	public static bool DeserializeBinary<T>(byte[] data, out T deserialzedObject)
	{
		deserialzedObject = default(T);
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(data, 0, data.Length);
			SerialisationHelpers.DeserializeFromStream<T>(memoryStream, out deserialzedObject);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
		return false;
	}
}
