using System.Collections.Generic;

namespace Compiler_project
{
    public class ParseNode
    {
        public string Label { get; set; }
        public List<ParseNode> Children { get; set; }

        public ParseNode(string label)
        {
            Label = label;
            Children = new List<ParseNode>();
        }

        public void AddChild(ParseNode child)
        {
            if (child != null)
            {
                Children.Add(child);
            }
        }
    }
}
