using System;
using Newtonsoft.Json;
using OneSpanSign.API;

namespace OneSpanSign.Sdk
{
    public class AccountPackageSettings
    {

        private Nullable<bool> ada;
        private Nullable<bool> declineButton;
        private Nullable<bool> defaultTimeBasedExpiry;
        private Nullable<bool> disableDeclineOther;
        private Nullable<bool> disableDownloadForUncompletedPackage;
        private Nullable<bool> disableFirstInPersonAffidavit;
        private Nullable<bool> disableInPersonAffidavit;
        private Nullable<bool> disableSecondInPersonAffidavit;
        private Nullable<bool> enforceCaptureSignature;
        private Nullable<bool> extractAcroFields;
        private Nullable<bool> extractTextTags;
        private Nullable<bool> globalActionsDownload;
        private Nullable<bool> globalActionsHideEvidenceSummary;
        private Nullable<bool> hideCaptureText;
        private Nullable<bool> hideLanguageDropdown;
        private Nullable<bool> hidePackageOwnerInPerson;
        private Nullable<bool> hideWatermark;
        private Nullable<bool> inPerson;
        private Nullable<bool> leftMenuExpand;
        private Nullable<bool> optionalNavigation;
        private Nullable<bool> showNseHelp;
        private Nullable<bool> showNseLogoInIframe;
        private Nullable<bool> allowSpecifierDownload;
        private Nullable<bool> showNseOverview;
        private Nullable<bool> title;
        private Nullable<bool> progressBar;
        private Nullable<bool> navigator;
        private Nullable<int> maxAttachmentFiles;
        private Nullable<int> fontSize;
        private Nullable<AttachmentFlow> attachmentFlow;
        
        public Nullable<bool> Ada
        {
            get
            {
                return ada;
            }
            set
            {
                ada = value;
            }
        }
        
        public Nullable<bool> DeclineButton
        {
            get
            {
                return declineButton;
            }
            set
            {
                declineButton = value;
            }
        }
        
        public Nullable<bool> DefaultTimeBasedExpiry
        {
            get
            {
                return defaultTimeBasedExpiry;
            }
            set
            {
                defaultTimeBasedExpiry = value;
            }
        }
        
        public Nullable<bool> DisableDeclineOther
        {
            get
            {
                return disableDeclineOther;
            }
            set
            {
                disableDeclineOther = value;
            }
        }

        public Nullable<bool> DisableDownloadForUncompletedPackage
        {
            get
            {
                return disableDownloadForUncompletedPackage;
            }
            set
            {
                disableDownloadForUncompletedPackage = value;
            }
        }

        public Nullable<bool> DisableFirstInPersonAffidavit
        {
            get
            {
                return disableFirstInPersonAffidavit;
            }
            set
            {
                disableFirstInPersonAffidavit = value;
            }
        }
        
        public Nullable<bool> DisableInPersonAffidavit
        {
            get
            {
                return disableInPersonAffidavit;
            }
            set
            {
                disableInPersonAffidavit = value;
            }
        }
        
        public Nullable<bool> DisableSecondInPersonAffidavit
        {
            get
            {
                return disableSecondInPersonAffidavit;
            }
            set
            {
                disableSecondInPersonAffidavit = value;
            }
        }
        
        public Nullable<bool> EnforceCaptureSignature
        {
            get
            {
                return enforceCaptureSignature;
            }
            set
            {
                enforceCaptureSignature = value;
            }
        }

        public Nullable<bool> ExtractAcroFields
        {
            get
            {
                return extractAcroFields;
            }
            set
            {
                extractAcroFields = value;
            }
        }
        
        public Nullable<bool> ExtractTextTags
        {
            get
            {
                return extractTextTags;
            }
            set
            {
                extractTextTags = value;
            }
        }
        
        public Nullable<bool> GlobalActionsDownload
        {
            get
            {
                return globalActionsDownload;
            }
            set
            {
                globalActionsDownload = value;
            }
        }
        
        public Nullable<bool> GlobalActionsHideEvidenceSummary
        {
            get
            {
                return globalActionsHideEvidenceSummary;
            }
            set
            {
                globalActionsHideEvidenceSummary = value;
            }
        }

        public Nullable<bool> HideCaptureText
        {
            get
            {
                return hideCaptureText;
            }
            set
            {
                hideCaptureText = value;
            }
        }
        
        public Nullable<bool> HideLanguageDropdown
        {
            get
            {
                return hideLanguageDropdown;
            }
            set
            {
                hideLanguageDropdown = value;
            }
        }
        
        public Nullable<bool> HidePackageOwnerInPerson
        {
            get
            {
                return hidePackageOwnerInPerson;
            }
            set
            {
                hidePackageOwnerInPerson = value;
            }
        }

        public Nullable<bool> HideWatermark
        {
            get
            {
                return hideWatermark;
            }
            set
            {
                hideWatermark = value;
            }
        }
        
        public Nullable<bool> InPerson
        {
            get
            {
                return inPerson;
            }
            set
            {
                inPerson = value;
            }
        }
        
        public Nullable<bool> LeftMenuExpand
        {
            get
            {
                return leftMenuExpand;
            }
            set
            {
                leftMenuExpand = value;
            }
        }
        
        public Nullable<bool> OptionalNavigation
        {
            get
            {
                return optionalNavigation;
            }
            set
            {
                optionalNavigation = value;
            }
        }

        public Nullable<bool> ShowNseHelp
        {
            get
            {
                return showNseHelp;
            }
            set
            {
                showNseHelp = value;
            }
        }
        
        public Nullable<bool> ShowNseLogoInIframe
        {
            get
            {
                return showNseLogoInIframe;
            }
            set
            {
                showNseLogoInIframe = value;
            }
        }

        /// <summary>
        /// The account default of AllowSpecifierDownload for new transactions: it shows or hides the download
        /// controls on the Specify Recipients page. It is not an access control.
        /// </summary>
        public Nullable<bool> AllowSpecifierDownload
        {
            get
            {
                return allowSpecifierDownload;
            }
            set
            {
                allowSpecifierDownload = value;
            }
        }
        
        public Nullable<bool> ShowNseOverview
        {
            get
            {
                return showNseOverview;
            }
            set
            {
                showNseOverview = value;
            }
        }
        
        public Nullable<bool> Title
        {
            get
            {
                return title;
            }
            set
            {
                title = value;
            }
        }
        
        public Nullable<bool> ProgressBar
        {
            get
            {
                return progressBar;
            }
            set
            {
                progressBar = value;
            }
        }
        
        public Nullable<bool> Navigator
        {
            get
            {
                return navigator;
            }
            set
            {
                navigator = value;
            }
        }
        
        public Nullable<int> MaxAttachmentFiles
        {
            get
            {
                return maxAttachmentFiles;
            }
            set
            {
                maxAttachmentFiles = value;
            }
        }
        
        public Nullable<int> FontSize
        {
            get
            {
                return fontSize;
            }
            set
            {
                fontSize = value;
            }
        }

        /// <summary>
        /// The default Task Order of new packages and templates of the account. It is used only while the Flexible
        /// Attachment Flow is on for the account.
        /// </summary>
        [JsonConverter(typeof(UnknownEnumValuesAsNullConverter))]
        public Nullable<AttachmentFlow> AttachmentFlow
        {
            get
            {
                return attachmentFlow;
            }
            set
            {
                attachmentFlow = value;
            }
        }
    }
}