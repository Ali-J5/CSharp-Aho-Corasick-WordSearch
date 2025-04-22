/* TextPrompt.cs
 * Author: Ali Jebril
 * Homework 4
 * CIS300
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSU.CIS300.WordSearch
{
    /// <summary>
    /// Pop-up window for accepting user text input.
    /// </summary>
    public partial class TextPrompt : Form
    {
        public TextPrompt()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Returns the Text property of the TextBox.
        /// </summary>
        public string Word
        {
            get { return uxTextBox_UserText.Text; }
        }
    }
}
