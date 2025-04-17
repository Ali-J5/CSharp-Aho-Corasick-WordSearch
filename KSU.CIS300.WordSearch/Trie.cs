using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace KSU.CIS300.WordSearch
{
    /// <summary>
    /// Logic for creating a trie according to the Aho-Corasick algorithm.
    /// </summary>
    public class Trie
    {
        /// <summary>
        /// This indicates whether or not that this node is the end of a word.
        /// </summary>
        public bool IsWord { get; private set; }
        /// <summary>
        /// This field stores the length of the string leading to this node.
        /// </summary>
        public int Length { get; private set; }
        /// <summary>
        /// Stores the transitions to the child tries at this node.
        /// </summary>
        public Dictionary<char, Trie> Children { get; private set; }
        /// <summary>
        /// The suffix link in the Aho-Corasick Algorithm.
        /// </summary>
        public Trie SuffixLink { get; private set; }
        /// <summary>
        /// The output link in the Aho-Corasick Algorithm.
        /// </summary>
        public Trie OutputLink { get; private set; }
        /// <summary>
        ///  Adds the given text into the current trie;
        /// </summary>
        /// <param name="text">Text to add.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public void Add(string text)
        {
            Trie current = this;
            if (text == null)
            {
                throw new ArgumentNullException();
            }
            if (text.Length == 0)
            {
                current.IsWord = true;
                return;
            }

            foreach (char c in text)
            {
                if (!current.Children.ContainsKey(c))
                {
                    Trie toAdd = new();
                    toAdd.Length = current.Length + 1;
                    current.Children[c] = toAdd;
                }
                current = current.Children[c];
            }
            current.IsWord = true;
        }
        /// <summary>
        ///  Follows the given label from the given node and returns the node that is reached.
        /// </summary>
        /// <param name="currentNode">Given node to traverse.</param>
        /// <param name="label">Label to follow through.</param>
        /// <returns>Node that is reached.</returns>
        private static Trie FollowCharacter(Trie currentNode, char label)
        {
            if (currentNode.Children.ContainsKey(label))
            {
                return currentNode.Children[label];
            }
            if (currentNode.SuffixLink == null)
            {
                return currentNode;
            }
            return FollowCharacter(currentNode.SuffixLink, label);
        }
        /// <summary>
        ///  Constructs all of the suffix and output links for a trie.
        /// </summary>
        /// <param name="root">Root of trie.</param>
        public static void SetAllLinks(Trie root)
        {
            Queue<Trie> nodes = new();
            foreach(Trie t in root.Children.Values)
            {
                t.SuffixLink = root;
                nodes.Enqueue(t);
            }

            while (nodes.Count > 0)
            {
                Trie z = nodes.Dequeue();
                foreach (KeyValuePair<char, Trie> ch in z.Children)
                {
                    Trie child = ch.Value;
                    char label = ch.Key;
                    child.SuffixLink = FollowCharacter(z.SuffixLink, label);
                    nodes.Enqueue(child);
                }
                Trie suffix = z.SuffixLink;
                if (suffix.IsWord)
                {
                    z.OutputLink = suffix;
                }
                else
                {
                    z.OutputLink = suffix.OutputLink;
                }
            }
        }
        /// <summary>
        /// Contains the logic to traverse a trie and returns list of all words found through suffix and output links.
        /// </summary>
        /// <param name="root">Root of the node.</param>
        /// <param name="text">Given text to find words in.</param>
        /// <returns>List of words found in text.</returns>
        public static List<string> FindMatches(Trie root, string text)
        {
            List<string> matches = new();
            Trie current = root;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                current = FollowCharacter(current, c);

                if (current.IsWord)
                {
                    int start = i - current.Length + 1;
                    string toAdd = text.Substring(start, current.Length);
                    matches.Add(toAdd);
                }

                Trie output = current.OutputLink;
                while (output != null)
                {
                    int start = i - output.Length + 1;
                    string toAdd = text.Substring(start, output.Length);
                    matches.Add(toAdd);
                    output = output.OutputLink;
                }
            }
            return matches;
        }
    }
}
