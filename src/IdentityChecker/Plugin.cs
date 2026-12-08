using MediaBrowser.Common;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Model.Drawing;
using MediaBrowser.Model.Logging;
using MediaBrowser.Model.Plugins.UI;
using MediaBrowser.Model.Serialization;
using IdentityHelper.Configuration;
using IdentityHelper.UI;
using System;
using System.Collections.Generic;
using System.IO; 

namespace IdentityHelper
{
    public class Plugin : BasePlugin<PluginConfiguration>, IHasThumbImage, IHasUIPages
    {
        private readonly IServerApplicationHost applicationHost;
        private readonly ILogger logger;

        private List<IPluginUIPageController> pages;


        public Plugin(
            IServerApplicationHost applicationHost,
            ILogManager logManager)
            : base(
                applicationHost.Resolve<IApplicationPaths>(),
                applicationHost.Resolve<IXmlSerializer>())
        {
            this.applicationHost = applicationHost;

            // Create the plugin logger once.
            this.logger = logManager.GetLogger(this.Name);

            Instance = this;
        }


        /// <summary>
        /// Gets the running instance of this plugin. Configuration is
        /// accessed via Instance.Configuration / SaveConfiguration() /
        /// UpdateConfiguration() - inherited from BasePlugin&lt;T&gt;, no
        /// custom store needed.
        /// </summary>
        public static Plugin Instance { get; private set; }


        public override string Description =>
            "Ranks TVDB and TMDB series matches, seeds selected provider IDs, and can aggregate series cast from TMDB seasons.";


        public override Guid Id =>
            new Guid("84f6656a-f2fb-4c2b-be23-87fe11640d6d");


        public override string Name =>
            "Identity Helper";


        public ImageFormat ThumbImageFormat =>
            ImageFormat.Png;


        public Stream GetThumbImage()
            => this.GetType()
                .Assembly
                .GetManifestResourceStream(
                    this.GetType().Namespace + ".thumb.png");


        public IReadOnlyCollection<IPluginUIPageController> UIPageControllers
        {
            get
            {
                if (this.pages == null)
                {
                    this.pages = new List<IPluginUIPageController>();

                    this.pages.Add(
                        new MainPageController(
                            this.GetPluginInfo(),
                            this.applicationHost,
                            this.logger));
                }

                return this.pages.AsReadOnly();
            }
        }
    }
}

