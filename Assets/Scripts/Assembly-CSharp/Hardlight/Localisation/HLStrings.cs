using System.Collections.Generic;
using System.Xml;
using UnityEngine;

namespace Hardlight.Localisation
{
	public class HLStrings : MonoBehaviour
	{
		public enum Type
		{
			Primary = 0,
			Platform = 1
		}

		public const string LocalisationPathFull = "Assets/Resources/Language Strings/";

		public const string LocalisationSourcePath = "Assets/Dash Assets/Language Strings/";

		public const string LocalisationResourcePath = "Language Strings/";

		public static bool LocalisationDebugEnabled;

		private const string LocalisationNode = "localisation";

		private const string StringNode = "string";

		private const string TextNode = "text";

		private const string EntryNode = "entry";

		private const string IdNode = "id";

		private const string LanguageNode = "language";

		private const string StringCountAttribute = "count";

		private HLLiveStrings m_liveStrings;

		private Dictionary<uint, string> m_strings;

		[SerializeField]
		[HideInInspector]
		private string[] m_identifiers;

		[SerializeField]
		[HideInInspector]
		private string[] m_contents;

		private string m_prevId = string.Empty;

		public uint Identifier { get; private set; }

		public static uint CalculateIdentifier(string stringFile)
		{
			return HLCRC32.Generate(stringFile);
		}

		public string GetString(string id)
		{
			if (m_strings == null)
			{
				return "Localisation file not loaded";
			}
			if (string.IsNullOrEmpty(id))
			{
				return string.Empty;
			}
			string stringID = GetStringID(id);
			uint num = HLCRC32.Generate(stringID);
			if (m_liveStrings != null)
			{
				string text = m_liveStrings.GetString(stringID, num);
				if (text != null)
				{
					return text;
				}
			}
			return GetString(num);
		}

		public string GetString(LanguageStringIdentifier id)
		{
			if (id == LanguageStringIdentifier.None)
			{
				return string.Empty;
			}
			return GetString((uint)id);
		}

		public string GetString(uint crc)
		{
			string value;
			if (m_strings.TryGetValue(crc, out value))
			{
				if (m_liveStrings != null)
				{
					string text = m_liveStrings.GetString(crc);
					if (text != null)
					{
						return text;
					}
				}
				return m_strings[crc];
			}
			return string.Format("CRC: {0} NOT FOUND", crc);
		}

		public bool LoadXMLStringsFile(string stringFile, HLLanguageState.Language languageToLoad, Type loadType)
		{
			TextAsset textAsset = LoadStringFileAsset(stringFile, loadType);
			if (textAsset == null)
			{
				return false;
			}
			int stringCount = 0;
			XmlDocument xmlDocument = LoadXMLDocument(textAsset, loadType, out stringCount);
			if (xmlDocument == null)
			{
				return false;
			}
			Identifier = CalculateIdentifier(stringFile);
			if (loadType == Type.Primary || m_strings == null)
			{
				m_strings = new Dictionary<uint, string>(stringCount);
			}
			string languageToLoad2 = languageToLoad.ToString().ToLower();
			PopulateStringContainer(m_strings, xmlDocument, languageToLoad2, textAsset.name, loadType);
			Resources.UnloadAsset(textAsset);
			return true;
		}

		public void GenerateStringLookUp(bool force)
		{
			if (m_identifiers != null && (m_strings == null || force))
			{
				m_strings = new Dictionary<uint, string>(m_identifiers.Length);
				for (int i = 0; i < m_identifiers.Length; i++)
				{
					uint key = HLCRC32.Generate(GetStringID(m_identifiers[i]));
					m_strings[key] = m_contents[i];
				}
			}
		}

		private void Awake()
		{
			GenerateStringLookUp(false);
		}

		private XmlDocument LoadXMLDocument(TextAsset xmlText, Type fileType, out int stringCount)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			xmlDocument.LoadXml(xmlText.text);
			stringCount = GetStringCount(xmlDocument, xmlText.name, fileType);
			if (stringCount == 0)
			{
				return null;
			}
			return xmlDocument;
		}

		private int GetStringCount(XmlDocument xmlDocument, string fileToLoad, Type loadType)
		{
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//localisation");
			XmlAttribute xmlAttribute = xmlNode.Attributes["count"];
			int num = int.Parse(xmlAttribute.Value);
			if (loadType != Type.Primary || num == 0)
			{
			}
			return num;
		}

		private void PopulateStringContainer(Dictionary<uint, string> m_strings, XmlDocument xmlDocument, string languageToLoad, string fileToLoad, Type loadType)
		{
			XmlNode rootNode = GetRootNode(xmlDocument, fileToLoad);
			if (rootNode == null)
			{
				return;
			}
			foreach (XmlNode childNode in rootNode.ChildNodes)
			{
				if (!(childNode.Name != "string"))
				{
					string identifierName = GetIdentifierName(childNode, fileToLoad);
					string stringEntry = GetStringEntry(childNode, languageToLoad, fileToLoad);
					if (stringEntry != null && stringEntry.Length > 0)
					{
						uint key = HLCRC32.Generate(GetStringID(identifierName));
						m_strings[key] = stringEntry;
					}
				}
			}
		}

		private string GetIdentifierName(XmlNode stringNode, string fileToLoad)
		{
			XmlAttribute xmlAttribute = stringNode.Attributes["id"];
			return m_prevId = xmlAttribute.Value;
		}

		private string GetStringEntry(XmlNode stringNode, string languageToLoad, string fileToLoad)
		{
			XmlNode textContainer = stringNode.SelectSingleNode("text");
			XmlNode languageEntry = GetLanguageEntry(textContainer, languageToLoad, fileToLoad);
			return languageEntry.InnerText;
		}

		private XmlNode GetLanguageEntry(XmlNode textContainer, string languageToLoad, string fileToLoad)
		{
			XmlNodeList xmlNodeList = textContainer.SelectNodes("entry");
			for (int i = 0; i < xmlNodeList.Count; i++)
			{
				XmlAttribute xmlAttribute = xmlNodeList[i].Attributes["language"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					if (value == languageToLoad)
					{
						return xmlNodeList[i];
					}
				}
			}
			return null;
		}

		private XmlNode GetRootNode(XmlDocument xmlDocument, string fileToLoad)
		{
			return xmlDocument.SelectSingleNode("//localisation");
		}

		private TextAsset LoadStringFileAsset(string stringFile, Type loadType)
		{
			return null;
		}

		private string GetStringID(string currentID)
		{
			return currentID.TrimEnd('\r', '\n', ' ').TrimStart(' ');
		}

		public void SetLiveStrings(HLLiveStrings liveStrings)
		{
			m_liveStrings = liveStrings;
		}
	}
}
