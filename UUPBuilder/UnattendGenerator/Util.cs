// Relative Path: UnattendGenerator\Util.cs
using System;
using System.IO;
using System.Text;
using System.Xml.Schema;
using System.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Schneegans.Unattend;

internal static class Util
{
    internal static MemoryStream LoadFromResource(string name)
    {
        var assembly = typeof(Util).Assembly;

        // Dynamically search all embedded resources in the UUPBuilder project 
        // for a file ending with the requested name (e.g., ".Bloatware.json").
        // This makes it immune to whatever folder or namespace you placed it in!
        var resourceName = assembly.GetManifestResourceNames()
                                   .FirstOrDefault(r => r.EndsWith("." + name, StringComparison.OrdinalIgnoreCase)
                                                     || r.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (resourceName == null)
        {
            // Prints a helpful error with the actual found resources if it still fails
            string found = string.Join("\n", assembly.GetManifestResourceNames());
            throw new ArgumentException($"Resource '{name}' not found.\n\nAvailable embedded resources:\n{found}");
        }

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        var mstr = new MemoryStream();
        stream.CopyTo(mstr);
        mstr.Seek(0, SeekOrigin.Begin);
        return mstr;
    }

    internal static string StringFromResource(string name)
    {
        using var mstr = LoadFromResource(name);
        return new StreamReader(mstr, Encoding.UTF8).ReadToEnd();
    }

    internal static XmlReader XmlReaderFromResource(string name)
    {
        return XmlReader.Create(LoadFromResource(name));
    }

    internal static XmlDocument XmlDocumentFromResource(string name)
    {
        var doc = new XmlDocument();
        doc.Load(XmlReaderFromResource(name));
        return doc;
    }

    internal static XmlSchema XmlSchemaFromResource(string name)
    {
        return XmlSchema.Read(XmlReaderFromResource(name), null) ?? throw new NullReferenceException();
    }

    internal static XmlSchemaSet ToSchemaSet(XmlSchema schema)
    {
        var schemas = new XmlSchemaSet();
        schemas.Add(schema);
        return schemas;
    }

    internal static void ValidateAgainstSchema(XmlDocument doc, string schemaName)
    {
        var schema = XmlSchemaFromResource(schemaName);
        {
            string expected = schema.TargetNamespace ?? string.Empty;
            string actual = doc.DocumentElement!.NamespaceURI;
            if (expected != actual)
            {
                throw new XmlSchemaValidationException($"Namespace URI of root element must be '{expected}', but was '{actual}'.");
            }
        }
        var settings = new XmlReaderSettings()
        {
            ValidationType = ValidationType.Schema,
            Schemas = ToSchemaSet(schema),
        };
        using var reader = XmlReader.Create(new XmlNodeReader(doc), settings);
        while (reader.Read())
        {
        }
    }

    internal static List<string> SplitLines(string s)
    {
        return SplitLines(new StringReader(s));
    }

    internal static List<string> SplitLines(TextReader reader)
    {
        IEnumerable<string> Enumerate()
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                yield return line;
            }
        }
        return Enumerate().ToList();
    }

    public static XmlElement GetOrCreateElement(Pass pass, string component, XmlDocument doc, XmlNamespaceManager ns)
    {
        var setting = doc.SelectSingleNodeOrThrow($"/u:unattend/u:settings[@pass='{pass}']", ns);
        XmlElement? elem = (XmlElement?)setting.SelectSingleNode($"u:component[@name='{component}']", ns);
        if (elem == null)
        {
            elem = doc.CreateElement("component", ns.LookupNamespace("u"));
            elem.SetAttribute("name", component);
            elem.SetAttribute("processorArchitecture", "x86");
            elem.SetAttribute("publicKeyToken", "31bf3856ad364e35");
            elem.SetAttribute("language", "neutral");
            elem.SetAttribute("versionScope", "nonSxS");
            setting.AppendChild(elem);
        }
        return elem;
    }

    public static XmlElement GetOrCreateElement(Pass pass, string component, string element, XmlDocument doc, XmlNamespaceManager ns)
    {
        XmlElement comp = GetOrCreateElement(pass, component, doc, ns);
        XmlElement? elem = (XmlElement?)comp.SelectSingleNode($"u:{element}", ns);
        if (elem == null)
        {
            elem = doc.CreateElement(element, ns.LookupNamespace("u"));

            XmlNode? insertBeforeNode = null;
            if (component == "Microsoft-Windows-Setup" && element == "RunSynchronous")
            {
                insertBeforeNode = comp.SelectSingleNode("u:UserData | u:UseConfigurationSet", ns);
            }
            else if (component == "Microsoft-Windows-Shell-Setup" && element == "FirstLogonCommands")
            {
                insertBeforeNode = comp.SelectSingleNode("u:FolderLocations | u:LogonCommands | u:OOBE | u:OfflineUserAccounts | u:OEMInformation | u:OEMName | u:ProductKey | u:RegisteredOrganization | u:RegisteredOwner | u:ShowWindowsLive | u:SignInMode | u:StartPanelLinks | u:StartPanelOff | u:TaskbarLinks | u:Themes | u:TimeZone | u:UserAccounts | u:WindowsFeatures", ns);
            }
            else if (component == "Microsoft-Windows-Shell-Setup" && element == "ProductKey")
            {
                insertBeforeNode = comp.SelectSingleNode("u:RegisteredOrganization | u:RegisteredOwner | u:ShowWindowsLive | u:SignInMode | u:StartPanelLinks | u:StartPanelOff | u:TaskbarLinks | u:Themes | u:TimeZone | u:UserAccounts | u:WindowsFeatures", ns);
            }

            if (insertBeforeNode != null)
            {
                comp.InsertBefore(elem, insertBeforeNode);
            }
            else
            {
                comp.AppendChild(elem);
            }
        }
        return elem;
    }

    public static XmlElement NewSimpleElement(string name, XmlElement parent, string innerText, XmlDocument doc, XmlNamespaceManager ns)
    {
        XmlElement element = doc.CreateElement(name, ns.LookupNamespace("u"));
        element.InnerText = innerText;
        parent.AppendChild(element);
        return element;
    }

    public static XmlElement NewElement(string name, XmlElement parent, XmlDocument doc, XmlNamespaceManager ns)
    {
        XmlElement element = doc.CreateElement(name, ns.LookupNamespace("u"));
        parent.AppendChild(element);
        return element;
    }

    public static string Indent(string value)
    {
        return $"\r\n{value.Trim()}\r\n\t\t";
    }
}