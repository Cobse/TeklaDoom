using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekla.Structures.Plugins;

namespace TeklaDoomUI
{
    [Plugin("DOOM")]
    [PluginUserInterface("TeklaDoomUI.MainWindow")]
    [InputObjectDependency(InputObjectDependency.NOT_DEPENDENT)]
    public class DoomPlugin : PluginBase
    {
        private readonly PluginData pluginData;
        public DoomPlugin(PluginData PluginData)
        {
            pluginData = PluginData;
        }



        public override List<InputDefinition> DefineInput()
        {
            return new List<InputDefinition>();
        }

        public override bool Run(List<InputDefinition> Input)
        {
            // No specific logic needed for this plugin

            return true;

        }
    }
}
