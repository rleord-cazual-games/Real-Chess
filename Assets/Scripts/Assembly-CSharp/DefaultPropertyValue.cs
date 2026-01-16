using System;

public class DefaultPropertyValue : Attribute
{
	public readonly object DefaultValue;

	public DefaultPropertyValue(object defaultValue)
	{
		DefaultValue = defaultValue;
	}
}
