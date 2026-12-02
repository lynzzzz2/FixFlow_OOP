using System;
using System.Windows.Forms;

namespace FixFlow
{
    /// <summary>
    /// Owns the application's lifetime and guarantees that exactly ONE module
    /// form exists at any time.
    ///
    /// Navigation:  open the next module, make it the application's main form,
    ///              then Close() (and therefore Dispose) the previous module.
    /// Exit:        close the single active module once; because it is the
    ///              main form, the message loop ends immediately.
    /// </summary>
    internal sealed class AppNavigator : ApplicationContext
    {
        private static AppNavigator? _instance;

        public AppNavigator(Form firstModule) : base(firstModule)
        {
            _instance = this;
        }

        /// <summary>
        /// Replaces <paramref name="current"/> with <paramref name="next"/>.
        /// The previous module is closed and disposed - never hidden.
        /// </summary>
        public static void NavigateTo(Form current, Form next)
        {
            // Ignore stale/duplicate requests (e.g. a double-click on a sidebar
            // button) so a second module is never created for the same step.
            if (_instance == null || !ReferenceEquals(_instance.MainForm, current) || current.IsDisposed)
            {
                next.Dispose();
                return;
            }

            // Open the next module with the current window's size, position and
            // state (e.g. Maximized) instead of its designed default size.
            next.StartPosition = FormStartPosition.Manual;
            next.WindowState = FormWindowState.Normal;
            next.Bounds = current.RestoreBounds;
            next.WindowState = current.WindowState == FormWindowState.Maximized
                ? FormWindowState.Maximized : FormWindowState.Normal;

            // Hand over the "main form" role BEFORE closing the old module so
            // closing it does not end the application.
            _instance.MainForm = next;

            next.Show();
            current.Close();   // modeless form: Close() also disposes it
        }

        /// <summary>
        /// Closes the application in one operation. Only the active module
        /// exists, so there is no chain of forms closing one by one.
        /// </summary>
        public static void Exit()
        {
            Form? active = _instance?.MainForm;

            if (active != null && !active.IsDisposed)
                active.Close();          // main form closed -> message loop ends
            else
                Application.Exit();      // safety net only
        }
    }
}
