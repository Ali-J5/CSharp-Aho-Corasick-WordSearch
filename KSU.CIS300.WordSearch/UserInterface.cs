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
            using (TextPrompt textPrompt = new())
            {
                if (textPrompt.ShowDialog(this) == DialogResult.OK)
                {
                    if (textPrompt.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    string text = textPrompt.Word.Trim().ToLower();
                    if (text == null || text.Length < 24)
                    {
                        return;
                    }
                    uxLetters.Enabled = true;//needs checking
                    _word = text;
                    _found = 0;
                    _matches = new Dictionary<string, bool>();
                    uxNew.Controls.Clear();
                    uxMatchesList.Items.Clear();
                    List<string> matches = Trie.FindMatches(_root, _word);
                    foreach (string s in matches)
                    {
                        if (!_matches.ContainsKey(s))
                        {
                            _matches[s] = false;
                        }
                    }
                    uxMatchesLabel.Text = $"{_found} of {_matches.Count} Matches Found";
                }
                // lots of questions, fix layoutpanel sizing/figure out.
                foreach (char c in _word)
                {
                    Label letter = new Label();
                    letter.Margin = new Padding(0);
                    letter.BackColor = Color.Beige;
                    letter.TextAlign = ContentAlignment.MiddleCenter;
                    letter.Font = new Font(FontFamily.GenericMonospace.ToString(), 16);
                    letter.BorderStyle = BorderStyle.FixedSingle;
                    letter.Click += LetterClick;
                    uxNew.Controls.Add(letter);

                }
            }
        }
        /// <summary>
        /// Finishs out the current game for the user.
        /// </summary>
        /// <param name="sender">Button Click</param>
        /// <param name="e">Click</param>
        private void GiveUpClick(object sender, EventArgs e)
        {
            foreach (KeyValuePair<string, bool> p in _matches)
            {
                if (!p.Value)
                {
                    uxMatchesList.Items.Add(p.Key);
                }
            }
            foreach (Control c in uxNew.Controls)
            {
                if (c is Label l)
                {
                    l.BackColor = Color.Beige;
                    l.BorderStyle = BorderStyle.FixedSingle;
                }
            }
            uxNew.Enabled = false;
            uxCheck.Enabled = false;
            uxGiveUp.Enabled = false;
        }
        /// <summary>
        /// Contructs the word and checks if it is a match.
        /// </summary>
        /// <param name="sender">Button Click</param>
        /// <param name="e">Click</param>
        private void CheckClick(object sender, EventArgs e)
        {
            int pastSelect = -1;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < uxNew.Controls.Count; i++)
            {
                if (uxNew.Controls[i] is Label l && l.BackColor == Color.BurlyWood)
                {
                    if (pastSelect == -1)
                    {
                        pastSelect = i;
                    }
                    else
                    {
                        if (i - pastSelect != 1)
                        {
                            MessageBox.Show("Selected letters must be next to eachother");
                            return;
                        }

                    }
                    sb.Append(l.Text);
                }
            }
            if (!_matches.ContainsKey(sb.ToString()))
            {
                MessageBox.Show("This is not a word.");
            }
            else if (_matches[sb.ToString()])
            {
                MessageBox.Show("This word is already found.");
            }
            else
            {
                _matches[sb.ToString()] = true;
                _found++;
                uxMatchesList.Items.Add(sb.ToString());
                uxMatchesLabel.Text = $"{_found} of {_matches.Count} Matches Found";
                if (_matches.Count == _found)
                {
                    MessageBox.Show("You have won!");
                    foreach (Control c in uxNew.Controls)
                    {
                        if (c is Label l)
                        {
                            l.BackColor = Color.Beige;
                            l.BorderStyle = BorderStyle.FixedSingle;
                        }
                    }
                }
            }

        }
    }
}
