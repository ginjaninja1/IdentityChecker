# Identity Helper - Series

An Emby series metadata provider that searches the configured TVDB and/or TMDB stock providers, ranks their results by title and year evidence, and optionally seeds the highest-ranked available provider ID before Emby's normal metadata providers run. Stock providers remain responsible for series metadata; an optional TMDB season-cast feature supplies the series cast list.

## Setup

Install the plugin and configure it from the plugin settings page. When enabled, the resolver applies the highest-ranked available IDs automatically. The default search source is **Inherit**: the resolver reads the library's enabled series metadata fetchers and their order, searches those sources, and uses their order to break equal-score ties. Set **TVDB**, **TMDB**, or **Both** to override the library selection for development or diagnostics. These explicit modes include disabled providers. Keep this provider ahead of the selected stock provider in each series library's metadata downloader order; a provider placed later cannot prevent an earlier provider from selecting its first search result.

Existing TVDB or TMDB IDs are preserved. In Both mode, candidate records are never joined by fuzzy title similarity; only IDs reported together by a stock result are carried together.

## TMDB series cast

Enable **Fetch series cast from TMDB seasons** and enter a TMDB v3 API key to have the provider fetch the cast credits for every season, then deduplicate people by TMDB person ID into the series cast. **Cast Order Prefer Recent** is enabled by default: seasons are processed newest to oldest, so a person's latest-season entry and position take precedence. Disable it to process oldest to newest. Per-season cast and IDs are logged at Debug level; the final deduplicated series cast is logged at Info level. The stock TMDB provider continues to supply the rest of the series metadata and can enrich matching people. Episode cast remains handled by the stock episode providers. This feature runs during automatic refresh and also works when the series already has a TMDB ID or only a TVDB ID (the latter is resolved through TMDB's find endpoint).

## Search behavior

The resolver calls Emby's registered `TheTVDB` and `TheMovieDb` search providers separately, preserving each complete candidate list. When library context is available, it is passed through the search query's `ItemId`, allowing Emby to apply the relevant library options. During automatic refresh, Emby passes the library options directly to the options-aware custom provider callback. The resolver logs detected enabled fetchers, configured order, sources queried, and tie-break order; if library context cannot be resolved, Inherit falls back to searching both stock providers with TVDB-first tie-breaking. The optional cast feature makes direct TMDB API requests using the configured key.

## Build

Build `src/IdentityChecker/IdentityChecker.csproj` with the .NET SDK. No post-build deployment occurs; install the generated plugin files using your normal Emby deployment process.

