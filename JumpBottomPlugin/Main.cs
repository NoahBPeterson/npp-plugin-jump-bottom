using System;

namespace JumpBottomPlugin
{
    internal static class Main
    {
        internal const string PluginName = "Jump to Bottom";

        internal static void CommandMenuInit()
        {
            PluginBase.SetCommand(0, "Jump to Bottom", JumpToBottom);
        }

        internal static void PluginCleanUp()
        {
        }

        internal static void JumpToBottom()
        {
            IntPtr scintilla = PluginBase.GetCurrentScintilla();

            // Get the document length (byte offset of end)
            int length = (int)Sci.SendMessage(
                scintilla, (uint)SciMsg.SCI_GETLENGTH, 0, 0);

            // Move cursor to the end of the document
            Sci.SendMessage(
                scintilla, (uint)SciMsg.SCI_GOTOPOS, length, 0);

            // Scroll the view so the caret is visible
            Sci.SendMessage(
                scintilla, (uint)SciMsg.SCI_SCROLLCARET, 0, 0);
        }
    }
}
