// Relative Path: UnattendGenerator\modifier\Order.cs
using System;
using System.Linq;
using System.Xml;

namespace Schneegans.Unattend;

class OrderModifier(ModifierContext context) : Modifier(context)
{
    public override void Process()
    {
        var userSetComponents = Configuration.Components.Select(item =>
        {
            return Document.SelectSingleNodeOrThrow($"/u:unattend/u:settings[@pass='{item.Key.Pass}']/u:component[@name='{item.Key.Component}']", NamespaceManager);
        }).ToHashSet();

        foreach (XmlElement container in Document.SelectNodesOrEmpty("//u:RunSynchronous | //u:RunAsynchronous | //u:FirstLogonCommands", NamespaceManager).Cast<XmlElement>())
        {
            if (userSetComponents.Contains(container.ParentNode!))
            {
                continue;
            }

            int pos = 1;
            foreach (XmlElement child in container.SelectNodesOrEmpty("*").Cast<XmlElement>())
            {
                if (child.SelectNodesOrEmpty("u:Order", NamespaceManager).Any())
                {
                    throw new Exception($"'{child.OuterXml}' already contains an <Order> element.");
                }

                var order = Document.CreateElement("Order", NamespaceManager.LookupNamespace("u"));
                order.InnerText = $"{pos++}";

                if (child.LocalName == "SynchronousCommand")
                {
                    var cmdLine = child.SelectSingleNode("u:CommandLine", NamespaceManager);
                    if (cmdLine != null)
                    {
                        child.InsertAfter(order, cmdLine);
                    }
                    else
                    {
                        child.AppendChild(order);
                    }
                }
                else
                {
                    var path = child.SelectSingleNode("u:Path", NamespaceManager);
                    if (path != null)
                    {
                        child.InsertBefore(order, path);
                    }
                    else
                    {
                        child.PrependChild(order);
                    }
                }

                child.SetAttribute("action", NamespaceManager.LookupNamespace("wcm"), "add");
            }
        }
    }
}