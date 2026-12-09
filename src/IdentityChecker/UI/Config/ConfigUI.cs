using Emby.Web.GenericEdit;
using Emby.Web.GenericEdit.Elements;
using MediaBrowser.Model.Attributes;
using System.ComponentModel;
using IdentityHelper.Configuration;

namespace IdentityHelper.UI.Config
{
    public class ConfigUI : EditableOptionsBase
    {
        public override string EditorTitle => "Identity Helper";
        public override string EditorDescription => "Rank TVDB and TMDB series matches before Emby's standard metadata providers run.";

        public CaptionItem GeneralHeading { get; set; } = new CaptionItem("Resolver");

        [DisplayName("Enable resolver")]
        [AutoPostBack("updateconfig", nameof(EnablePlugin))]
        public bool EnablePlugin { get; set; } = true;

        public CaptionItem TmdbCastHeading { get; set; } = new CaptionItem("TMDB series cast");

        [DisplayName("Fetch series cast from TMDB seasons")]
        [Description("Fetches each TMDB season's cast and combines the results into the series cast list. Episode cast remains handled by the stock providers.")]
        [AutoPostBack("updateconfig", nameof(EnableTmdbSeriesCast))]
        public bool EnableTmdbSeriesCast { get; set; }

        [DisplayName("Cast Order Prefer Recent")]
        [Description("Process the latest season first so its cast order and cast details take precedence.")]
        [AutoPostBack("updateconfig", nameof(CastOrderPreferRecent))]
        public bool CastOrderPreferRecent { get; set; } = true;

        [DisplayName("TMDB API key")]
        [Description("TMDB API key (v3). Required when season cast fetching is enabled.")]
        [AutoPostBack("updateconfig", nameof(TmdbApiKey))]
        public string TmdbApiKey { get; set; } = string.Empty;

        public CaptionItem ManualHeading { get; set; } = new CaptionItem("Manual Pathway");

        [DisplayName("Search source")]
        [Description("Choose which catalogues the manual Identify search queries. Library provider settings are not available to this pathway.")]
        [AutoPostBack("updateconfig", nameof(ManualSource))]
        public ManualSeriesSearchSource ManualSource { get; set; } = ManualSeriesSearchSource.Both;

        [DisplayName("Prefer on tie")]
        [Description("When candidates score equally, prefer this catalogue.")]
        [VisibleCondition(nameof(ManualSource), ValueCondition.IsEqual, ManualSeriesSearchSource.Both)]
        [AutoPostBack("updateconfig", nameof(ManualPreferOnTie))]
        public SeriesSearchTieBreakPreference ManualPreferOnTie { get; set; } = SeriesSearchTieBreakPreference.TheTVDB;

        public CaptionItem AutomaticHeading { get; set; } = new CaptionItem("Automatic Pathway");

        [DisplayName("Search source")]
        [Description("Inherit uses the provider configuration for the series library when available.")]
        [AutoPostBack("updateconfig", nameof(AutomaticSource))]
        public AutomaticSeriesSearchSource AutomaticSource { get; set; } = AutomaticSeriesSearchSource.Inherit;

        public CaptionItem ScoringHeading { get; set; } = new CaptionItem("Match confidence");
        [DisplayName("Title weight")]
        [AutoPostBack("updateconfig", nameof(TitleWeight))]
        public double TitleWeight { get; set; } = 0.8;

        [DisplayName("Year weight")]
        [AutoPostBack("updateconfig", nameof(YearWeight))]
        public double YearWeight { get; set; } = 0.2;

        [Browsable(false)] public string Guidance => "Place this provider ahead of the selected stock provider to seed IDs during refresh. If placed after it, it is diagnostic only.";
    }
}

