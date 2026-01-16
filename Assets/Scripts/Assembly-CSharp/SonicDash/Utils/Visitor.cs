using System;
using System.Collections.Generic;

namespace SonicDash.Utils
{
	public class Visitor
	{
		public delegate void VisitDelegate(Visitable element, Visitor visitor);

		private Dictionary<Type, VisitDelegate> m_functionLookup = new Dictionary<Type, VisitDelegate>();

		public void Visit<T>(T element) where T : Visitable
		{
			VisitDelegate value;
			if (m_functionLookup.TryGetValue(typeof(T), out value))
			{
				value(element, this);
			}
		}

		public void AddVisitor(Type theType, VisitDelegate functionPointer)
		{
			m_functionLookup.Add(theType, functionPointer);
		}
	}
}
