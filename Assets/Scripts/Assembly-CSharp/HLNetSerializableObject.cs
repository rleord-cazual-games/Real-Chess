public interface HLNetSerializableObject
{
	bool serialize(HLNetObjectMapInterface serializedObject);

	bool deserialize(HLNetObjectMapInterface serializedObject);
}
