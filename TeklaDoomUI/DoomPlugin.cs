using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Tekla.Structures.Plugins;

namespace TeklaDoomUI
{
    [Plugin("DOOM")]
    [PluginUserInterface("TeklaDoomUI.MainWindow")]
    [InputObjectDependency(InputObjectDependency.NOT_DEPENDENT)]
    public class DoomPlugin : PluginBase
    {
        private readonly PluginData pluginData;
        
        public DoomPlugin(PluginData data)
        {
            pluginData = data;
        }

        public override List<InputDefinition> DefineInput()
        {
            return new List<InputDefinition>();
        }

        public override bool Run(List<InputDefinition> Input)
        {
            return true;
        }
    }
}
