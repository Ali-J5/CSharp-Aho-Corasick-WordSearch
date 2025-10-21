# C# Word Search with Aho-Corasick Algorithm

## Description
A C# Word Search game built with a .NET Windows Forms interface. This project uses an advanced Trie data structure based on the **Aho-Corasick algorithm** to efficiently find all dictionary word matches within a given string in a single pass.

This is a common and powerful algorithm used in applications that need to find multiple patterns (like dictionary words) inside a single text document simultaneously.

## Key Features
* **Trie Implementation:** A custom Trie (prefix tree) built from scratch to store the dictionary.
* **Aho-Corasick Algorithm:** Implements the core logic of the Aho-Corasick algorithm by building and using **Suffix Links** and **Output Links**.
* **Efficient Multi-Pattern Matching:** The `FindMatches` function traverses the text and the trie simultaneously, using the pre-computed links to find all overlapping word matches in linear time.
* **Interactive UI:** A Windows Forms application allows a user to:
    * Load a dictionary file to build the trie.
    * Enter a string of letters to search within.
    * Interactively find and check off words.

## Technologies Used
* **Language:** C#
* **Framework:** .NET (Windows Forms)
* **Key Data Structures:** `Trie`, `Dictionary`, `Queue`, `List`, `Stack`

## How to Run
1.  Clone the repository.
2.  Open the solution file (`.sln`) in Visual Studio.
3.  Build and run the project.
