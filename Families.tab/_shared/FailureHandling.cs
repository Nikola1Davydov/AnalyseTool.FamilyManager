using Autodesk.Revit.DB;
using Newtonsoft.Json;

namespace AnalyseTool.FamilyManager.Shared
{
    /// <summary>One Revit warning that a write transaction resolved on its own. Public because it rides
    /// in the public result records of the Families slice.</summary>
    /// <param name="Description">Revit's own description text, as the user would have read it in the dialog.</param>
    /// <param name="ElementIds">The elements Revit blamed; empty when the warning is document-wide.</param>
    public sealed record TransactionWarning(
        [property: JsonProperty("description")] string Description,
        [property: JsonProperty("elementIds")] IReadOnlyList<long> ElementIds);

    /// <summary>
    /// THE failure preprocessor for write transactions — every transaction of this tab attaches this one.
    /// It deletes warnings, so Revit never raises a MODAL dialog: one of those blocks the Revit thread
    /// that every command waits for, so a dialog nobody is watching freezes the whole tool.
    ///
    /// It RECORDS them before deleting. Discarding silently is defensible for a button a human
    /// is watching — they saw what they clicked — but in an unattended batch it throws away the only
    /// evidence that anything went sideways. Callers surface <see cref="Warnings"/> in
    /// their result, so 500 resolved warnings leave 500 traces instead of none.
    ///
    /// Errors are left untouched, so a genuinely invalid edit still rolls the transaction back.
    /// </summary>
    internal sealed class CollectingFailuresPreprocessor : IFailuresPreprocessor
    {
        private readonly List<TransactionWarning> _warnings = new();

        /// <summary>Warnings resolved so far. Revit may call the preprocessor several times for one
        /// transaction, so this accumulates across calls rather than being replaced.</summary>
        public IReadOnlyList<TransactionWarning> Warnings => _warnings;

        public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor)
        {
            IList<FailureMessageAccessor> messages = failuresAccessor.GetFailureMessages();

            foreach (FailureMessageAccessor failure in messages)
            {
                // Errors are deliberately not recorded here: they are not resolved, they roll the
                // transaction back, and the caller learns about them through the thrown exception.
                if (failure.GetSeverity() != FailureSeverity.Warning) continue;

                _warnings.Add(new TransactionWarning(
                    failure.GetDescriptionText(),
                    failure.GetFailingElementIds().Select(id => id.Value).ToList()));
            }

            failuresAccessor.DeleteAllWarnings();
            return FailureProcessingResult.Continue;
        }

        /// <summary>Attaches a collecting handler to a STARTED transaction and returns it, so the caller
        /// can read <see cref="Warnings"/> after the commit.</summary>
        public static CollectingFailuresPreprocessor Apply(Transaction transaction)
        {
            CollectingFailuresPreprocessor preprocessor = new();

            FailureHandlingOptions options = transaction.GetFailureHandlingOptions();
            options.SetFailuresPreprocessor(preprocessor);
            options.SetClearAfterRollback(true);
            transaction.SetFailureHandlingOptions(options);

            return preprocessor;
        }
    }
}
