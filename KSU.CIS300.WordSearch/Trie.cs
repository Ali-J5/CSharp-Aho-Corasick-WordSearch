using System;
using System.Collections.Generic;
using System.Linq;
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

        private static Trie FollowCharacter(Trie currentNode, char label)
        {

        }
    }
}
