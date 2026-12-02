using System;
using System.IO;
using System.Linq;
using ICSharpCode.SharpDevelop;
using ICSharpCode.SharpDevelop.Gui;

namespace ClarionMarkdownEditor
{
    /// <summary>
    /// Registers the Markdown Editor as the handler for .md files.
    /// When a user opens a .md file in the IDE, this binding routes it into
    /// the existing Markdown Editor instance (as a new tab) rather than
    /// creating a separate editor per file.
    /// </summary>
    public class MarkdownDisplayBinding : IDisplayBinding
    {
        public bool CanCreateContentForFile(string fileName)
        {
            return fileName.EndsWith(".md", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".markdown", StringComparison.OrdinalIgnoreCase);
        }

        public IViewContent CreateContentForFile(string fileName)
        {
            // Reuse the existing Markdown Editor instance if one is already open
            // (a closed, disposed instance is skipped: see FindOpenInstance)
            var existing = MarkdownEditorViewContent.FindOpenInstance();

            if (existing != null)
            {
                // Return null, not the instance: the IDE calls ShowView on what we return, and ShowView
                // adds it to ViewContentCollection again on every open (three .md opens = three entries
                // for one tab). Closing the tab removes only one; the rest keep a disposed control, are
                // listed as open files, and the next .md open reuses one and fails with "Cannot load file".
                // FileService.OpenFile then finds the editor by its FileName, which Load has just set.
                existing.Load(fileName);
                existing.WorkbenchWindow.SelectWindow();
                return null;
            }

            // No existing instance — create a new one
            var content = new MarkdownEditorViewContent();
            content.Load(fileName);
            return content;
        }

        public bool CanCreateContentForLanguage(string languageName)
        {
            return false;
        }

        public IViewContent CreateContentForLanguage(string languageName, string content)
        {
            return null;
        }
    }
}
