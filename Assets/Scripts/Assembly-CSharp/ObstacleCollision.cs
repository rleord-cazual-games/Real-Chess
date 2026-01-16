using SonicDash.Utils;
using UnityEngine;

public class ObstacleCollision : MonoBehaviour, Visitable
{
	public enum Density
	{
		Soft = 0,
		Hard = 1
	}

	[SerializeField]
	private Density m_collisionType;

	public Density Type
	{
		get
		{
			return m_collisionType;
		}
	}

	public void Accept(Visitor vistior)
	{
		vistior.Visit(this);
	}
}
