public interface HLNetObjectMapInterface
{
	bool serialize(string name, int value, bool optional);

	bool serialize(string name, long value, bool optional);

	bool serialize(string name, float value, bool optional);

	bool serialize(string name, double value, bool optional);

	bool serialize(string name, string value, bool optional);

	bool serialize(string name, bool value, bool optional);

	bool serialize<T>(string name, T value, bool optional) where T : HLNetSerializableObject;

	bool serialize(string name, int[] value, bool optional);

	bool serialize(string name, long[] value, bool optional);

	bool serialize(string name, float[] value, bool optional);

	bool serialize(string name, double[] value, bool optional);

	bool serialize(string name, string[] value, bool optional);

	bool serialize(string name, bool[] value, bool optional);

	bool serialize<T>(string name, T[] value, bool optional) where T : HLNetSerializableObject;

	bool deserialize(string name, out int value, bool optional);

	bool deserialize(string name, out long value, bool optional);

	bool deserialize(string name, out float value, bool optional);

	bool deserialize(string name, out double value, bool optional);

	bool deserialize(string name, out string value, bool optional);

	bool deserialize(string name, out bool value, bool optional);

	bool deserialize<T>(string name, out T value, bool optional) where T : HLNetSerializableObject, new();

	bool deserialize(string name, out int[] value, bool optional);

	bool deserialize(string name, out long[] value, bool optional);

	bool deserialize(string name, out float[] value, bool optional);

	bool deserialize(string name, out double[] value, bool optional);

	bool deserialize(string name, out string[] value, bool optional);

	bool deserialize(string name, out bool[] value, bool optional);

	bool deserialize<T>(string name, out T[] value, bool optional) where T : HLNetSerializableObject, new();
}
