using System;

namespace VeritasMortis.Core
{
    /// <summary>Authoritative archival lifecycle status of a case dossier.</summary>
    public enum CaseStatus
    {
        Locked = 0,
        Available = 1,
        InProgress = 2,
        Completed = 3
    }

    /// <summary>Archive index sort options for browsing dossiers.</summary>
    public enum CaseSortMode
    {
        CaseNumber = 0,
        Status = 1,
        Classification = 2
    }

    /// <summary>Archive index status filters.</summary>
    public enum CaseFilterMode
    {
        All = 0,
        Available = 1,
        InProgress = 2,
        Locked = 3,
        Completed = 4
    }

    /// <summary>Typed document page contained inside a physical case dossier.</summary>
    [Serializable]
    public sealed class CaseDocumentPage
    {
        public string pageId;
        public string pageNumberLabel;
        public string documentTitle;
        public string documentDate;
        public string classificationStamp;
        public string bodyText;
        public string marginNote;
        public bool isRedacted;
        public string textureResourceKey;

        public CaseDocumentPage()
        {
        }

        public CaseDocumentPage(
            string pageId,
            string pageNumberLabel,
            string documentTitle,
            string documentDate,
            string classificationStamp,
            string bodyText,
            string marginNote = "",
            bool isRedacted = false,
            string textureResourceKey = "")
        {
            this.pageId = pageId ?? string.Empty;
            this.pageNumberLabel = pageNumberLabel ?? string.Empty;
            this.documentTitle = documentTitle ?? string.Empty;
            this.documentDate = documentDate ?? string.Empty;
            this.classificationStamp = classificationStamp ?? string.Empty;
            this.bodyText = bodyText ?? string.Empty;
            this.marginNote = marginNote ?? string.Empty;
            this.isRedacted = isRedacted;
            this.textureResourceKey = textureResourceKey ?? string.Empty;
        }
    }

    /// <summary>Crime-scene or archival silver-gelatin photograph clipped inside a dossier.</summary>
    [Serializable]
    public sealed class CaseEvidencePhoto
    {
        public string photoId;
        public string exhibitCode;
        public string caption;
        public string dateTaken;
        public string photographerNote;
        public string textureResourceKey;
        public bool isRedacted;

        public CaseEvidencePhoto()
        {
        }

        public CaseEvidencePhoto(
            string photoId,
            string exhibitCode,
            string caption,
            string dateTaken,
            string photographerNote,
            string textureResourceKey = "",
            bool isRedacted = false)
        {
            this.photoId = photoId ?? string.Empty;
            this.exhibitCode = exhibitCode ?? string.Empty;
            this.caption = caption ?? string.Empty;
            this.dateTaken = dateTaken ?? string.Empty;
            this.photographerNote = photographerNote ?? string.Empty;
            this.textureResourceKey = textureResourceKey ?? string.Empty;
            this.isRedacted = isRedacted;
        }
    }

    /// <summary>Summary entry for a physical exhibit catalogued in the case folder.</summary>
    [Serializable]
    public sealed class CaseEvidencePreview
    {
        public string evidenceId;
        public string exhibitCode;
        public string label;
        public string category;
        public string shortObservation;

        public CaseEvidencePreview()
        {
        }

        public CaseEvidencePreview(
            string evidenceId,
            string exhibitCode,
            string label,
            string category,
            string shortObservation)
        {
            this.evidenceId = evidenceId ?? string.Empty;
            this.exhibitCode = exhibitCode ?? string.Empty;
            this.label = label ?? string.Empty;
            this.category = category ?? string.Empty;
            this.shortObservation = shortObservation ?? string.Empty;
        }
    }

    /// <summary>Shared display labels and rule helpers for archival CaseStatus values.</summary>
    public static class CaseStatusUtility
    {
        /// <summary>Returns the physical archival rubber-stamp label for a case status.</summary>
        public static string GetStampLabel(CaseStatus status)
        {
            switch (status)
            {
                case CaseStatus.Available: return "OPEN INVESTIGATION";
                case CaseStatus.InProgress: return "ACTIVE — IN PROGRESS";
                case CaseStatus.Completed: return "CASE CLOSED — ARCHIVED";
                default: return "SEALED — LOCKED";
            }
        }

        /// <summary>Returns a compact index tag for drawer tabs and list rows.</summary>
        public static string GetShortTag(CaseStatus status)
        {
            switch (status)
            {
                case CaseStatus.Available: return "AVAILABLE";
                case CaseStatus.InProgress: return "IN PROGRESS";
                case CaseStatus.Completed: return "COMPLETED";
                default: return "LOCKED";
            }
        }

        /// <summary>Returns true when a filter mode matches the provided status.</summary>
        public static bool MatchesFilter(CaseFilterMode filter, CaseStatus status)
        {
            switch (filter)
            {
                case CaseFilterMode.All: return true;
                case CaseFilterMode.Available: return status == CaseStatus.Available;
                case CaseFilterMode.InProgress: return status == CaseStatus.InProgress;
                case CaseFilterMode.Locked: return status == CaseStatus.Locked;
                case CaseFilterMode.Completed: return status == CaseStatus.Completed;
                default: return true;
            }
        }

        /// <summary>Returns true if a case with the given status and destination scene can be launched.</summary>
        public static bool CanLaunchCase(CaseStatus status, string targetSceneName, bool isAvailableFlag)
        {
            if (status == CaseStatus.Locked || !isAvailableFlag)
            {
                return false;
            }

            return !string.IsNullOrWhiteSpace(targetSceneName);
        }
    }
}
