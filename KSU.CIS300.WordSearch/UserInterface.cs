using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KSU.CIS300.WordSearch;

namespace KSU.CIS300.WordSearch
{
    /// <summary>
    /// UI for Word Search.
    /// </summary>
    public partial class UserInterface : Form
    {
        public UserInterface()
        {
            InitializeComponent();
        }
        /// <summary>
        /// The root of the trie that will contain all of the dictionary words.
        /// </summary>
        private Trie _root;
        /// <summary>
        /// The text that the user has entered to play the game.
        /// </summary>
        private string _word;
        /// <summary>
        /// All of the words that are possible from the word entered by the user based off of the currently loaded dictionary.
        /// </summary>
        private Dictionary<string, bool> _matches;
        /// <summary>
        /// The number of words the user has found so far in the current text.
        /// </summary>
        private int _found;
        /// <summary>
        /// Loads a dictionary of words into a new trie.
        /// </summary>
        /// <param name="sender">Button Click</param>
        /// <param name="e">Click</param>
        private void LoadClick(object sender, EventArgs e)
        {
            if (uxOpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                _root = new Trie();
                using (StreamReader input = new(uxOpenFileDialog.FileName))
                {
                    while (!input.EndOfStream)
                    {
                        string word = input.ReadLine().Trim().ToLower();
                        if (word.Length < 0 && word != null)
                        {
                            _root.Add(word);
                        }
                    }
                }
                Trie.SetAllLinks(_root); //Ask if you need the Trie.~~~
                uxLetters.Enabled = true;
            }
        }
        /// <summary>
        /// All of labels the user can click to make a word.
        /// </summary>
        /// <param name="sender">Button Click</param>
        /// <param name="e">Click</param>
        private void LetterClick(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label.BackColor == Color.Beige)
            {
                label.BackColor = Color.BurlyWood;
                label.BorderStyle = BorderStyle.Fixed3D;
            }
            else
            {
                label.BackColor = Color.Beige;
                label.BorderStyle = BorderStyle.FixedSingle;
            }
        }
        /// <summary>
        /// Prompting user with new form and entering new letters.
        /// </summary>
        /// <param name="sender">Button Click</param>
        /// <param name="e">Click</param>
        private void NewClick(object sender, EventArgs e)
        {
            L
        }


    }
}
